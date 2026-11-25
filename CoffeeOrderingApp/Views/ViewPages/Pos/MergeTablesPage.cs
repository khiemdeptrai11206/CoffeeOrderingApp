using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

// View chỉ hiển thị dữ liệu; Presenter tải database và xử lý gộp bàn.
public partial class MergeTablesPage : UserControl, IMergeTablesView
{
    private readonly List<(MergeTableDto Table, CheckBox Choice, Panel Card)> _tableChoices = new();
    private readonly List<RadioButton> _floorButtons = new();
    private int _currentFloorId = -1;
    private int _capacity;
    private int _selectedCount;

    public event EventHandler? BackRequested;
    public event EventHandler? LoadRequested;
    public event EventHandler? RefreshRequested;
    public event EventHandler? SelectionChanged;
    public event EventHandler? MergeRequested;
    public event EventHandler? ViewClosed;
    private bool _bindingSelections;
    private bool _loading;
    private bool _canMerge;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<int> SelectedTableIds => _tableChoices
        .Where(c => c.Choice.Checked).Select(c => c.Table.TableId).ToList();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int GuestCount => (int)guestsInput.Value;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Note => string.IsNullOrWhiteSpace(noteBox.Text) ? null : noteBox.Text.Trim();

    public MergeTablesPage()
    {
        InitializeComponent();
        ShowPreview(new MergePreviewDto(Array.Empty<string>(), "—", 0));
        ShowStatus("Mở trang để tải danh sách bàn trống.");
        Disposed += (_, _) => ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    public void ShowTables(IReadOnlyList<MergeTableDto> tables, IReadOnlyList<int> selectedIds)
    {
        _bindingSelections = true;
        tablesFlow.SuspendLayout();
        try
        {
            while (tablesFlow.Controls.Count > 0) tablesFlow.Controls[0].Dispose();
            _tableChoices.Clear();
            foreach (var table in tables)
                tablesFlow.Controls.Add(CreateTableCard(table, selectedIds.Contains(table.TableId)));
            BuildFloorTabs(tables, selectedIds);
            ApplyFloorFilter(clearSelection: false);
            if (tables.Count == 0)
                tablesFlow.Controls.Add(new Label
                {
                    Text = "Chưa có bàn trống.", AutoSize = true,
                    ForeColor = AppTheme.Colors.InkMuted, Margin = new Padding(0, 8, 0, 0)
                });
        }
        finally
        {
            tablesFlow.ResumeLayout(true);
            _bindingSelections = false;
        }
        UpdateCounters();
    }

    // Tab tầng theo các tầng đang có bàn trống (giống floorTabs của TablesPage).
    private void BuildFloorTabs(IReadOnlyList<MergeTableDto> tables, IReadOnlyList<int> selectedIds)
    {
        floorTabs.SuspendLayout();
        while (floorTabs.Controls.Count > 0) floorTabs.Controls[0].Dispose();
        _floorButtons.Clear();
        var floors = tables.GroupBy(t => t.FloorId)
            .Select(g => (Id: g.Key, Name: g.First().FloorName, Count: g.Count())).ToList();
        int selectedFloor = tables.FirstOrDefault(t => selectedIds.Contains(t.TableId))?.FloorId ?? -1;
        if (!floors.Any(f => f.Id == _currentFloorId))
            _currentFloorId = selectedFloor != -1 ? selectedFloor : floors.FirstOrDefault().Id;
        if (floors.Count == 0) _currentFloorId = -1;
        for (int i = 0; i < floors.Count; i++)
        {
            var tab = new RadioButton
            {
                Name = "floorTab" + floors[i].Id, Tag = floors[i].Id,
                Text = $"{floors[i].Name} · {floors[i].Count} bàn trống",
                Appearance = Appearance.Button, Size = new Size(190, 38),
                Margin = new Padding(0, 0, i == floors.Count - 1 ? 0 : 6, 0),
                TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand,
                Font = AppTheme.Typography.Regular(10F),
                BackColor = AppTheme.Colors.TabTrack, FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false
            };
            tab.FlatAppearance.BorderSize = 0;
            tab.FlatAppearance.CheckedBackColor = AppTheme.Colors.TealPrimary;
            tab.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TabTrack;
            tab.FlatAppearance.MouseDownBackColor = AppTheme.Colors.TabTrack;
            tab.Checked = floors[i].Id == _currentFloorId;
            tab.ForeColor = tab.Checked ? Color.White : AppTheme.Colors.InkBorder;
            tab.CheckedChanged += FloorTab_CheckedChanged;
            _floorButtons.Add(tab);
            floorTabs.Controls.Add(tab);
        }
        floorTabs.Visible = floors.Count > 0;
        floorTabs.ResumeLayout(true);
    }

    private void FloorTab_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is not RadioButton tab) return;
        tab.ForeColor = tab.Checked ? Color.White : AppTheme.Colors.InkBorder;
        if (!tab.Checked || _bindingSelections) return;
        _currentFloorId = (int)tab.Tag!;
        // Chỉ ghép bàn cùng tầng: đổi tầng thì bỏ chọn.
        _bindingSelections = true;
        try { ApplyFloorFilter(clearSelection: true); }
        finally { _bindingSelections = false; }
        UpdateCounters();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ApplyFloorFilter(bool clearSelection)
    {
        tablesFlow.SuspendLayout();
        foreach (var (table, choice, card) in _tableChoices)
        {
            if (clearSelection && choice.Checked) choice.Checked = false;
            card.Visible = table.FloorId == _currentFloorId;
        }
        tablesFlow.ResumeLayout(true);
        freeCountLabel.Text = _tableChoices.Count(c => c.Table.FloorId == _currentFloorId).ToString();
    }

    private void UpdateCounters()
    {
        _selectedCount = _tableChoices.Count(c => c.Choice.Checked);
        pickCountLabel.Text = _selectedCount.ToString();
    }

    // Thẻ bàn trống: chưa chọn = nền kem, chữ teal; đã chọn = nền teal, chữ trắng, viền dày.
    private Panel CreateTableCard(MergeTableDto table, bool selected)
    {
        float scale = DeviceDpi / 96f;
        int gap = (int)(AppTheme.Spacing.Medium * scale);
        var outer = new Panel
        {
            Name = "card" + table.TableId,
            Size = new Size((int)(160 * scale), (int)(104 * scale)),
            Margin = new Padding(0, 0, (int)(14 * scale), (int)(14 * scale)),
            BackColor = AppTheme.Colors.InkBorder,
            Cursor = Cursors.Hand
        };
        var inner = new Panel { Dock = DockStyle.Fill, Padding = new Padding(gap), Cursor = Cursors.Hand };
        outer.Controls.Add(inner);
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2,
            Margin = Padding.Empty, BackColor = Color.Transparent, Cursor = Cursors.Hand
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28 * scale));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44 * scale));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        var code = new Label
        {
            Text = table.Code, Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = AppTheme.Typography.Display(16F), TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true, Cursor = Cursors.Hand
        };
        var info = new Label
        {
            Text = $"{table.Capacity} chỗ · {table.FloorName}", Dock = DockStyle.Fill, Margin = Padding.Empty,
            TextAlign = ContentAlignment.TopLeft, AutoEllipsis = true, Cursor = Cursors.Hand
        };
        var choice = new CheckBox
        {
            Name = "select" + table.TableId, Tag = table.TableId,
            AccessibleName = "Chọn bàn " + table.Code,
            AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Margin = new Padding(0, (int)(8 * scale), 0, 0),
            Checked = selected, FlatStyle = FlatStyle.Standard, BackColor = Color.Transparent
        };
        _tableChoices.Add((table, choice, outer));

        bool hover = false;
        void ApplyLook()
        {
            bool on = choice.Checked;
            inner.BackColor = on ? AppTheme.Colors.TealPrimary
                : hover ? AppTheme.Colors.ChoiceHoverBg : AppTheme.Colors.PaperCream;
            outer.Padding = new Padding((int)((on ? 4 : 2) * scale));
            code.Text = table.Code + (on ? "  ✓" : "");
            code.ForeColor = on ? Color.White : AppTheme.Colors.TealPrimary;
            info.ForeColor = on ? Color.White : AppTheme.Colors.InkMuted;
        }
        void Hover()
        {
            bool inside = outer.ClientRectangle.Contains(outer.PointToClient(Cursor.Position));
            if (inside == hover) return;
            hover = inside;
            ApplyLook();
        }
        choice.CheckedChanged += (_, _) =>
        {
            ApplyLook();
            if (_bindingSelections) return;
            UpdateCounters();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        };
        layout.Controls.Add(code, 0, 0);
        layout.Controls.Add(choice, 1, 0);
        layout.Controls.Add(info, 0, 1);
        layout.SetColumnSpan(info, 2);
        inner.Controls.Add(layout);

        // Bấm vào bất kỳ chỗ nào của thẻ đều chọn / bỏ chọn bàn.
        foreach (Control c in new Control[] { outer, inner, layout, code, info })
        {
            c.Click += (_, _) => choice.Checked = !choice.Checked;
            c.MouseEnter += (_, _) => Hover();
            c.MouseLeave += (_, _) => Hover();
        }
        ApplyLook();
        return outer;
    }

    public void ShowPreview(MergePreviewDto preview)
    {
        _capacity = preview.Capacity;
        selectedCountLabel.Text = $"{preview.TableCodes.Count} đã chọn";
        mainTableValue.Text = preview.MainTable;
        tableCountValue.Text = $"{preview.TableCodes.Count} bàn";
        capacityValue.Text = $"{preview.Capacity} chỗ";
        mergeButton.Text = preview.TableCodes.Count >= 2 ? $"Gộp {preview.TableCodes.Count} bàn & mở bàn" : "Chọn từ 2 bàn để gộp";
        _canMerge = preview.TableCodes.Count >= 2;
        UpdateMergeButton();
        UpdateWarning();

        selectedCodesFlow.SuspendLayout();
        try
        {
            while (selectedCodesFlow.Controls.Count > 0) selectedCodesFlow.Controls[0].Dispose();
            float scale = DeviceDpi / 96f;
            foreach (string code in preview.TableCodes)
            {
                if (selectedCodesFlow.Controls.Count > 0)
                    selectedCodesFlow.Controls.Add(new Label
                    {
                        Text = "+", Size = new Size((int)(24 * scale), (int)(34 * scale)),
                        Margin = Padding.Empty, TextAlign = ContentAlignment.MiddleCenter,
                        Font = AppTheme.Typography.Display(14F), ForeColor = AppTheme.Colors.InkBorder
                    });
                selectedCodesFlow.Controls.Add(new Label
                {
                    Text = code, Tag = code, AutoSize = true,
                    MinimumSize = new Size((int)(64 * scale), (int)(34 * scale)),
                    Padding = new Padding((int)(10 * scale), (int)(4 * scale), (int)(10 * scale), (int)(4 * scale)),
                    Margin = new Padding(0, 0, 0, (int)(4 * scale)),
                    Font = AppTheme.Typography.SemiBold(11F),
                    BackColor = AppTheme.Colors.TealPrimary, ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle, TextAlign = ContentAlignment.MiddleCenter
                });
            }
            if (preview.TableCodes.Count == 0)
                selectedCodesFlow.Controls.Add(new Label
                {
                    Text = "Chưa chọn bàn", AutoSize = true,
                    ForeColor = AppTheme.Colors.InkMuted, Margin = new Padding(4, 8, 0, 0)
                });
        }
        finally { selectedCodesFlow.ResumeLayout(true); }
    }

    // Cảnh báo (không chặn) khi số khách vượt tổng chỗ ngồi của các bàn đã chọn.
    private void UpdateWarning()
    {
        warningLabel.Text = _canMerge && GuestCount > _capacity
            ? $"Số khách ({GuestCount}) vượt tổng chỗ ngồi ({_capacity})."
            : "";
    }

    private void GuestsInput_ValueChanged(object? sender, EventArgs e) => UpdateWarning();

    // Nút chính: teal khi dùng được, nền TabTrack khi bị khóa.
    private void UpdateMergeButton()
    {
        bool enabled = !_loading && _canMerge;
        mergeButton.Enabled = enabled;
        mergeButton.BackColor = enabled ? AppTheme.Colors.TealPrimary : AppTheme.Colors.TabTrack;
        mergeButton.ForeColor = enabled ? Color.White : AppTheme.Colors.TextMuted;
    }

    public void SetLoading(bool loading)
    {
        _loading = loading;
        tablesFlow.Enabled = refreshButton.Enabled = !loading;
        UpdateMergeButton();
        refreshButton.Text = loading ? "Đang tải…" : "Làm mới";
        if (loading) ShowStatus("Đang tải danh sách bàn từ database…");
    }

    public void ShowStatus(string message)
    {
        dataStatusLabel.Text = message;
        dataStatusLabel.ForeColor = AppTheme.Colors.InkMuted;
    }

    public void ShowLoadError(string message)
    {
        dataStatusLabel.Text = message;
        dataStatusLabel.ForeColor = AppTheme.Colors.Danger;
    }

    public void ShowMessage(string message, bool isError) =>
        MessageBox.Show(this, message, "Gộp bàn", MessageBoxButtons.OK,
            isError ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

    private void MergeButton_Click(object? sender, EventArgs e) => MergeRequested?.Invoke(this, EventArgs.Empty);

    private void RefreshButton_Click(object? sender, EventArgs e) => RefreshRequested?.Invoke(this, EventArgs.Empty);

    private void BackButton_Click(object? sender, EventArgs e)
    {
        if (BackRequested != null) BackRequested.Invoke(this, EventArgs.Empty);
        else if (FindForm() is Form { Modal: true } dialog) dialog.Close();
    }
}
