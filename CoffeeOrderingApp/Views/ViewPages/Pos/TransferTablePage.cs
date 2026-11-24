using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

// Trang chuyển bàn: chọn bàn đang phục vụ của người dùng hiện tại và chọn bàn trống mới muốn chuyển sang.
public partial class TransferTablePage : UserControl, ITransferTableView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private readonly List<(ServingTableDto Table, RadioButton Choice, Panel Card)> _sourceChoices = new();
    private readonly List<(FreeTableDto Table, RadioButton Choice, Panel Card)> _destChoices = new();
    private int _currentFloorId = -1;
    private bool _bindingSelections;
    private bool _loading;
    private bool _canConfirm;

    public event EventHandler? BackRequested;
    public event EventHandler? LoadRequested;
    public event EventHandler? RefreshRequested;
    public event EventHandler? SelectionChanged;
    public event EventHandler? ConfirmRequested;
    public event EventHandler? ViewClosed;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SelectedTable => destinationCodeLabel.Text;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int? SelectedSourceTableId => _sourceChoices
        .Where(c => c.Choice.Checked)
        .Select(c => (int?)c.Table.TableId)
        .FirstOrDefault();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int? SelectedDestinationTableId => _destChoices
        .Where(c => c.Choice.Checked)
        .Select(c => (int?)c.Table.TableId)
        .FirstOrDefault();

    public TransferTablePage()
    {
        InitializeComponent();
        ShowSummary(null, null);
        ShowStatus("Đang tải danh sách bàn…");
        Disposed += (_, _) => ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    private static string Money(decimal amount) => amount.ToString("N0", Vietnamese) + "đ";

    public void ShowTables(
        IReadOnlyList<ServingTableDto> sourceTables,
        int? selectedSourceId,
        IReadOnlyList<FreeTableDto> destinationTables,
        int? selectedDestinationId)
    {
        _bindingSelections = true;
        sourceTablesFlow.SuspendLayout();
        tableChoices.SuspendLayout();
        try
        {
            while (sourceTablesFlow.Controls.Count > 0) sourceTablesFlow.Controls[0].Dispose();
            _sourceChoices.Clear();
            foreach (var src in sourceTables)
            {
                bool isSelected = selectedSourceId == src.TableId;
                sourceTablesFlow.Controls.Add(CreateSourceCard(src, isSelected));
            }
            if (sourceTables.Count == 0)
            {
                sourceTablesFlow.Controls.Add(new Label
                {
                    Text = "Bạn hiện không có bàn nào đang được phục vụ.",
                    AutoSize = true,
                    ForeColor = AppTheme.Colors.InkMuted,
                    Margin = new Padding(4, 8, 0, 0)
                });
            }
            sourceCountBadge.Text = $"{sourceTables.Count} bàn";

            while (tableChoices.Controls.Count > 0) tableChoices.Controls[0].Dispose();
            _destChoices.Clear();
            foreach (var dst in destinationTables)
            {
                bool isSelected = selectedDestinationId == dst.TableId;
                tableChoices.Controls.Add(CreateDestinationCard(dst, isSelected));
            }
            if (destinationTables.Count == 0)
            {
                tableChoices.Controls.Add(new Label
                {
                    Text = "Hiện không có bàn trống nào để chuyển sang.",
                    AutoSize = true,
                    ForeColor = AppTheme.Colors.InkMuted,
                    Margin = new Padding(4, 8, 0, 0)
                });
            }

            BuildFloorTabs(destinationTables, selectedDestinationId);
            ApplyFloorFilter(selectFirstInFloor: false);
        }
        finally
        {
            tableChoices.ResumeLayout(true);
            sourceTablesFlow.ResumeLayout(true);
            _bindingSelections = false;
        }
    }

    // Tạo thẻ bàn đang phục vụ của người dùng (Tông đỏ RedAccent).
    private Panel CreateSourceCard(ServingTableDto table, bool selected)
    {
        float scale = DeviceDpi / 96f;
        int gap = (int)(AppTheme.Spacing.Medium * scale);
        var outer = new Panel
        {
            Name = "srcCard" + table.TableId,
            Size = new Size((int)(192 * scale), (int)(118 * scale)),
            Margin = new Padding(0, 0, (int)(12 * scale), (int)(12 * scale)),
            BackColor = AppTheme.Colors.InkBorder,
            Cursor = Cursors.Hand
        };
        var inner = new Panel { Dock = DockStyle.Fill, Padding = new Padding(gap), Cursor = Cursors.Hand };
        outer.Controls.Add(inner);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            Margin = Padding.Empty, BackColor = Color.Transparent, Cursor = Cursors.Hand
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36 * scale));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26 * scale));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var code = new Label
        {
            Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = AppTheme.Typography.Display(16F), TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true, Cursor = Cursors.Hand
        };
        var info = new Label
        {
            Text = $"{table.Guests} khách · {table.Items} món · {table.FloorName}",
            Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = AppTheme.Typography.Regular(9.5F), TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true, Cursor = Cursors.Hand
        };
        var amount = new Label
        {
            Text = Money(table.Amount),
            Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = AppTheme.Typography.SemiBold(11F), TextAlign = ContentAlignment.BottomLeft,
            AutoEllipsis = true, Cursor = Cursors.Hand
        };

        var choice = new RadioButton
        {
            Name = "srcChoice" + table.TableId,
            Tag = table.TableId,
            Checked = selected,
            Visible = false
        };
        _sourceChoices.Add((table, choice, outer));

        bool hover = false;
        void ApplyLook()
        {
            bool on = choice.Checked;
            inner.BackColor = on ? AppTheme.Colors.RedAccent
                : hover ? AppTheme.Colors.ChoiceHoverBg : AppTheme.Colors.PageCream;
            outer.Padding = new Padding((int)((on ? 4 : 2) * scale));
            code.Text = table.Code + (on ? "  ✓" : "");
            code.ForeColor = on ? Color.White : AppTheme.Colors.RedAccent;
            info.ForeColor = on ? Color.White : AppTheme.Colors.InkMuted;
            amount.ForeColor = on ? Color.White : AppTheme.Colors.InkBorder;
        }
        void SelectThis()
        {
            if (choice.Checked) return;
            foreach (var item in _sourceChoices)
            {
                if (item.Choice != choice && item.Choice.Checked)
                    item.Choice.Checked = false;
            }
            choice.Checked = true;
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
            if (!_bindingSelections && choice.Checked)
                SelectionChanged?.Invoke(this, EventArgs.Empty);
        };

        layout.Controls.Add(code, 0, 0);
        layout.Controls.Add(info, 0, 1);
        layout.Controls.Add(amount, 0, 2);
        inner.Controls.Add(layout);

        foreach (Control c in new Control[] { outer, inner, layout, code, info, amount })
        {
            c.Click += (_, _) => SelectThis();
            c.MouseEnter += (_, _) => Hover();
            c.MouseLeave += (_, _) => Hover();
        }
        ApplyLook();
        return outer;
    }

    // Tạo thẻ bàn trống muốn chuyển đến (Tông TealPrimary).
    private Panel CreateDestinationCard(FreeTableDto table, bool selected)
    {
        float scale = DeviceDpi / 96f;
        int gap = (int)(AppTheme.Spacing.Medium * scale);
        var outer = new Panel
        {
            Name = "dstCard" + table.TableId,
            Size = new Size((int)(152 * scale), (int)(98 * scale)),
            Margin = new Padding(0, 0, (int)(12 * scale), (int)(12 * scale)),
            BackColor = AppTheme.Colors.InkBorder,
            Cursor = Cursors.Hand
        };
        var inner = new Panel { Dock = DockStyle.Fill, Padding = new Padding(gap), Cursor = Cursors.Hand };
        outer.Controls.Add(inner);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            Margin = Padding.Empty, BackColor = Color.Transparent, Cursor = Cursors.Hand
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42 * scale));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var code = new Label
        {
            Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = AppTheme.Typography.Display(16F), TextAlign = ContentAlignment.MiddleCenter,
            AutoEllipsis = true, Cursor = Cursors.Hand
        };
        var info = new Label
        {
            Text = $"{table.Capacity} chỗ · {table.FloorName}",
            Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = AppTheme.Typography.Regular(9.5F), TextAlign = ContentAlignment.TopCenter,
            AutoEllipsis = true, Cursor = Cursors.Hand
        };

        var choice = new RadioButton
        {
            Name = "dstChoice" + table.TableId,
            Tag = table.TableId,
            Checked = selected,
            Visible = false
        };
        _destChoices.Add((table, choice, outer));

        bool hover = false;
        void ApplyLook()
        {
            bool on = choice.Checked;
            inner.BackColor = on ? AppTheme.Colors.TealPrimary
                : hover ? AppTheme.Colors.ChoiceHoverBg : AppTheme.Colors.PageCream;
            outer.Padding = new Padding((int)((on ? 4 : 2) * scale));
            code.Text = table.Code + (on ? "  ✓" : "");
            code.ForeColor = on ? Color.White : AppTheme.Colors.TealPrimary;
            info.ForeColor = on ? Color.White : AppTheme.Colors.InkMuted;
        }
        void SelectThis()
        {
            if (choice.Checked) return;
            foreach (var item in _destChoices)
            {
                if (item.Choice != choice && item.Choice.Checked)
                    item.Choice.Checked = false;
            }
            choice.Checked = true;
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
            if (!_bindingSelections && choice.Checked)
                SelectionChanged?.Invoke(this, EventArgs.Empty);
        };

        layout.Controls.Add(code, 0, 0);
        layout.Controls.Add(info, 0, 1);
        inner.Controls.Add(layout);

        foreach (Control c in new Control[] { outer, inner, layout, code, info })
        {
            c.Click += (_, _) => SelectThis();
            c.MouseEnter += (_, _) => Hover();
            c.MouseLeave += (_, _) => Hover();
        }
        ApplyLook();
        return outer;
    }

    private void BuildFloorTabs(IReadOnlyList<FreeTableDto> tables, int? selectedDestId)
    {
        floorTabs.SuspendLayout();
        while (floorTabs.Controls.Count > 0) floorTabs.Controls[0].Dispose();

        var floors = tables
            .GroupBy(t => t.FloorId)
            .Select(g => (Id: g.Key, Name: g.First().FloorName, Count: g.Count()))
            .ToList();

        int selectedFloor = tables.FirstOrDefault(t => t.TableId == selectedDestId)?.FloorId ?? -1;
        if (!floors.Any(f => f.Id == _currentFloorId))
            _currentFloorId = selectedFloor != -1 ? selectedFloor : floors.FirstOrDefault().Id;
        if (floors.Count == 0) _currentFloorId = -1;

        for (int i = 0; i < floors.Count; i++)
        {
            var tab = new RadioButton
            {
                Name = "floorTab" + floors[i].Id,
                Tag = floors[i].Id,
                Text = $"{floors[i].Name} · {floors[i].Count} trống",
                Appearance = Appearance.Button,
                Size = new Size(156, 34),
                Margin = new Padding(0, 0, i == floors.Count - 1 ? 0 : 6, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                Font = AppTheme.Typography.Regular(9.5F),
                BackColor = AppTheme.Colors.TabTrack,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false
            };
            tab.FlatAppearance.BorderSize = 0;
            tab.FlatAppearance.CheckedBackColor = AppTheme.Colors.TealPrimary;
            tab.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TabTrack;
            tab.FlatAppearance.MouseDownBackColor = AppTheme.Colors.TabTrack;
            tab.Checked = floors[i].Id == _currentFloorId;
            tab.ForeColor = tab.Checked ? Color.White : AppTheme.Colors.InkBorder;
            tab.CheckedChanged += FloorTab_CheckedChanged;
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
        ApplyFloorFilter(selectFirstInFloor: true);
    }

    private void ApplyFloorFilter(bool selectFirstInFloor)
    {
        tableChoices.SuspendLayout();
        foreach (var (table, _, card) in _destChoices)
            card.Visible = table.FloorId == _currentFloorId;
        tableChoices.ResumeLayout(true);

        freeCountLabel.Text = _destChoices.Count(c => c.Table.FloorId == _currentFloorId).ToString();

        if (!selectFirstInFloor) return;
        var current = _destChoices.FirstOrDefault(c => c.Choice.Checked);
        if (current.Choice != null && current.Table.FloorId == _currentFloorId) return;

        var firstInFloor = _destChoices.FirstOrDefault(c => c.Table.FloorId == _currentFloorId);
        if (firstInFloor.Choice != null)
        {
            foreach (var item in _destChoices)
            {
                if (item.Choice != firstInFloor.Choice && item.Choice.Checked)
                    item.Choice.Checked = false;
            }
            firstInFloor.Choice.Checked = true;
        }
    }

    public void ShowSummary(ServingTableDto? source, FreeTableDto? destination)
    {
        if (source != null)
        {
            sourceCodeLabel.Text = source.Code;
            sourceInfoLabel.Text = $"Đang phục vụ · {source.Guests} khách · {source.Items} món · {source.FloorName}";
        }
        else
        {
            sourceCodeLabel.Text = "—";
            sourceInfoLabel.Text = "Chưa chọn bàn đang phục vụ";
        }

        if (destination != null)
        {
            destinationCodeLabel.Text = destination.Code;
            destinationInfoLabel.Text = $"Bàn trống · {destination.Capacity} chỗ · {destination.FloorName}";
            pickCodeLabel.Text = destination.Code;
        }
        else
        {
            destinationCodeLabel.Text = "—";
            destinationInfoLabel.Text = "Chưa chọn bàn trống";
            pickCodeLabel.Text = "—";
        }

        _canConfirm = source != null && destination != null;
        if (_canConfirm)
        {
            confirmButton.Text = $"Xác nhận chuyển {source!.Code} → {destination!.Code}";
            hintLabel.Text = $"Đơn đang phục vụ tại bàn {source.Code} ({source.Guests} khách · {source.Items} món) sẽ được chuyển sang bàn {destination.Code}.";
        }
        else
        {
            confirmButton.Text = "Chọn bàn để chuyển";
            hintLabel.Text = "Hãy chọn 1 bàn đang phục vụ của bạn ở cột trái và 1 bàn trống ở cột phải.";
        }

        UpdateConfirmButton();
    }

    private void UpdateConfirmButton()
    {
        bool enabled = !_loading && _canConfirm;
        confirmButton.Enabled = enabled;
        confirmButton.BackColor = enabled ? AppTheme.Colors.TealPrimary : AppTheme.Colors.TabTrack;
        confirmButton.ForeColor = enabled ? Color.White : AppTheme.Colors.TextMuted;
    }

    public void SetLoading(bool loading)
    {
        _loading = loading;
        sourceTablesFlow.Enabled = tableChoices.Enabled = floorTabs.Enabled = refreshButton.Enabled = !loading;
        UpdateConfirmButton();
        refreshButton.Text = loading ? "Đang tải…" : "Làm mới";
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
        MessageBox.Show(this, message, "Chuyển bàn", MessageBoxButtons.OK,
            isError ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

    private void ConfirmButton_Click(object? sender, EventArgs e) => ConfirmRequested?.Invoke(this, EventArgs.Empty);

    private void RefreshButton_Click(object? sender, EventArgs e) => RefreshRequested?.Invoke(this, EventArgs.Empty);

    private void BackButton_Click(object? sender, EventArgs e)
    {
        if (BackRequested != null)
            BackRequested.Invoke(this, EventArgs.Empty);
        else if (FindForm() is Form { Modal: true } dialog)
            dialog.Close();
    }
}
