using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

// View chỉ hiển thị dữ liệu; Presenter tải database và tính bản xem trước.
public partial class MergeTablesPage : UserControl, IMergeTablesView
{
    private readonly List<(MergeTableDto Table, CheckBox Choice)> _tableChoices = new();
    private readonly Font _tableCodeFont = AppTheme.Typography.SemiBold(18F);
    private readonly Font _tableAmountFont = AppTheme.Typography.SemiBold(13F);
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    public event EventHandler? BackRequested;
    public event EventHandler? LoadRequested;
    public event EventHandler? RefreshRequested;
    public event EventHandler? SelectionChanged;
    public event EventHandler? ViewClosed;
    private bool _bindingSelections;
    private bool _loading;
    private bool _canMerge;
    private string _status = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<string> SelectedTables => _tableChoices
        .Where(c => c.Choice.Checked).Select(c => c.Table.Code).ToList();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<int> SelectedTableIds => _tableChoices
        .Where(c => c.Choice.Checked).Select(c => c.Table.TableId).ToList();

    public MergeTablesPage()
    {
        InitializeComponent();
        ShowPreview(new MergePreviewDto(Array.Empty<string>(), "—", 0, 0, 0m, false));
        ShowStatus("Mở trang để tải danh sách bàn đang phục vụ.");
        Disposed += (_, _) => ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    private static string Money(decimal amount) => amount.ToString("N0", Vietnamese) + "đ";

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
            if (tables.Count == 0)
                tablesFlow.Controls.Add(new Label { Text = "Chưa có bàn đang phục vụ.", AutoSize = true });
        }
        finally
        {
            tablesFlow.ResumeLayout(true);
            _bindingSelections = false;
        }
    }

    private Panel CreateTableCard(MergeTableDto table, bool selected)
    {
        float scale = DeviceDpi / 96f;
        int gap = (int)(AppTheme.Spacing.Medium * scale);
        var card = new Panel
        {
            Name = "card" + table.TableId,
            Size = new Size((int)(216 * scale), (int)(164 * scale)),
            Margin = new Padding(0, 0, gap, gap),
            Padding = new Padding(gap),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = selected ? AppTheme.Colors.TealLightBg : AppTheme.Colors.SurfacePaper
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3,
            Margin = Padding.Empty, BackColor = Color.Transparent
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32 * scale));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44 * scale));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32 * scale));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        var code = new Label
        {
            Text = table.Code, Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = _tableCodeFont, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true
        };
        var guests = new Label
        {
            Text = $"{table.Guests} khách · {table.FloorName}", Dock = DockStyle.Fill, Margin = Padding.Empty,
            ForeColor = AppTheme.Colors.TextMuted, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true
        };
        var amount = new Label
        {
            Text = Money(table.Amount), Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = _tableAmountFont, ForeColor = AppTheme.Colors.RedAccent,
            TextAlign = ContentAlignment.BottomLeft
        };
        var choice = new CheckBox
        {
            Name = "select" + table.TableId, Tag = table.TableId,
            AccessibleName = "Chọn bàn " + table.Code,
            AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Margin = new Padding(0, (int)(8 * scale), 0, 0),
            Checked = selected, FlatStyle = FlatStyle.Standard
        };
        _tableChoices.Add((table, choice));
        choice.CheckedChanged += (_, _) =>
        {
            card.BackColor = choice.Checked ? AppTheme.Colors.TealLightBg : AppTheme.Colors.SurfacePaper;
            if (!_bindingSelections) SelectionChanged?.Invoke(this, EventArgs.Empty);
        };
        layout.Controls.Add(code, 0, 0);
        layout.Controls.Add(choice, 1, 0);
        layout.Controls.Add(guests, 0, 1);
        layout.SetColumnSpan(guests, 2);
        layout.Controls.Add(amount, 0, 2);
        layout.SetColumnSpan(amount, 2);
        card.Controls.Add(layout);
        return card;
    }

    public void ShowPreview(MergePreviewDto preview)
    {
        selectedCountLabel.Text = $"{preview.TableCodes.Count} đã chọn";
        mainTableValue.Text = preview.MainTable;
        guestCountValue.Text = $"{preview.Guests} khách";
        itemCountValue.Text = $"{preview.Items} món";
        subtotalValue.Text = Money(preview.Amount);
        mergeButton.Text = $"Gộp {preview.TableCodes.Count} bàn";
        _canMerge = preview.TableCodes.Count >= 2;
        mergeButton.Enabled = !_loading && _canMerge;
        dataStatusLabel.Text = _status + (preview.HasSharedOrders ? " · Các bàn cùng đơn chỉ tính tiền/khách/món một lần." : "");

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
                        Text = "+", Size = new Size((int)(20 * scale), (int)(32 * scale)),
                        Margin = Padding.Empty, TextAlign = ContentAlignment.MiddleCenter
                    });
                selectedCodesFlow.Controls.Add(new Label
                {
                    Text = code, Tag = code, AutoSize = true,
                    MinimumSize = new Size((int)(60 * scale), (int)(32 * scale)),
                    Padding = new Padding((int)(8 * scale), (int)(4 * scale), (int)(8 * scale), (int)(4 * scale)),
                    Margin = new Padding(0, 0, 0, (int)(4 * scale)),
                    BackColor = AppTheme.Colors.SurfacePaper, BorderStyle = BorderStyle.FixedSingle,
                    TextAlign = ContentAlignment.MiddleCenter
                });
            }
            if (preview.TableCodes.Count == 0)
                selectedCodesFlow.Controls.Add(new Label { Text = "Chưa chọn bàn", AutoSize = true });
        }
        finally { selectedCodesFlow.ResumeLayout(true); }
    }

    public void SetLoading(bool loading)
    {
        _loading = loading;
        tablesFlow.Enabled = refreshButton.Enabled = !loading;
        mergeButton.Enabled = !loading && _canMerge;
        refreshButton.Text = loading ? "Đang tải…" : "Làm mới";
        if (loading) ShowStatus("Đang tải danh sách bàn từ database…");
    }

    public void ShowStatus(string message)
    {
        _status = message;
        dataStatusLabel.Text = message;
        dataStatusLabel.ForeColor = AppTheme.Colors.TextMuted;
    }

    public void ShowLoadError(string message)
    {
        _status = message;
        dataStatusLabel.Text = message;
        dataStatusLabel.ForeColor = AppTheme.Colors.Danger;
    }

    private void RefreshButton_Click(object? sender, EventArgs e) => RefreshRequested?.Invoke(this, EventArgs.Empty);

    private void BackButton_Click(object? sender, EventArgs e)
    {
        if (BackRequested != null) BackRequested.Invoke(this, EventArgs.Empty);
        else if (FindForm() is Form { Modal: true } dialog) dialog.Close();
    }

    private void ContentPanel_Layout(object? sender, LayoutEventArgs e)
    {
        var minimum = new Size(pageLayout.MinimumSize.Width + contentPanel.Padding.Horizontal,
            pageLayout.Height + contentPanel.Padding.Vertical);
        if (contentPanel.AutoScrollMinSize != minimum) contentPanel.AutoScrollMinSize = minimum;
    }

    private void TablesFlow_Layout(object? sender, LayoutEventArgs e)
    {
        // Chiều cao bám theo các hàng thẻ thực tế, không để lại vùng trống sau khi resize.
        int height = tablesFlow.GetPreferredSize(new Size(tablesFlow.ClientSize.Width, 0)).Height;
        if (tablesFlow.Height != height) tablesFlow.Height = height;
    }
}
