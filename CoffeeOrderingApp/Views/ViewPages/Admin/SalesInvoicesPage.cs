using CoffeeOrderingApp.Utils;
using System.ComponentModel;
using System.Globalization;
using CoffeeOrderingApp.Models.DTO;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Views.Admin;

public partial class SalesInvoicesPage : UserControl, ISalesInvoicesView
{
    private bool _updatingLayout;
    private bool _activated, _loading, _viewClosed;
    private int _page = 1, _pageCount = 1;
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    public event EventHandler? LoadRequested;
    public event EventHandler? FilterChanged;
    public event EventHandler<int>? PageRequested;
    public event EventHandler<int>? DetailRequested;
    public event EventHandler? ExportRequested;
    public event EventHandler? ViewClosed;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public SalesInvoicesFilter Filter => new(searchBox.Text,
        paymentFilter.SelectedIndex > 0 ? (AppEnum.PaymentMethod)(paymentFilter.SelectedIndex - 1) : null,
        statusFilter.SelectedIndex switch { 1 => AppEnum.OrderStatus.Paid, 2 => AppEnum.OrderStatus.Cancelled, _ => null },
        (SalesInvoicePeriod)Math.Max(0, periodFilter.SelectedIndex));

    public SalesInvoicesPage()
    {
        InitializeComponent();
        DoubleBuffered = true;
        paymentFilter.Items.AddRange(new object[] { "Tất cả phương thức", "Tiền mặt", "Chuyển khoản", "Thẻ" });
        statusFilter.Items.AddRange(new object[] { "Tất cả trạng thái", "Đã thanh toán", "Đã hủy" });
        periodFilter.Items.AddRange(new object[] { "Hôm nay", "Hôm qua", "7 ngày qua", "Tháng này" });
        paymentFilter.SelectedIndex = statusFilter.SelectedIndex = periodFilter.SelectedIndex = 0;
        searchBox.TextChanged += OnFilterChanged;
        paymentFilter.SelectedIndexChanged += OnFilterChanged;
        statusFilter.SelectedIndexChanged += OnFilterChanged;
        periodFilter.SelectedIndexChanged += OnFilterChanged;
        refreshButton.Click += (_, _) => { if (!_loading) LoadRequested?.Invoke(this, EventArgs.Empty); };
        exportButton.Click += (_, _) => { if (!_loading) ExportRequested?.Invoke(this, EventArgs.Empty); };
        previousButton.Click += (_, _) => RequestPage(_page - 1);
        nextButton.Click += (_, _) => RequestPage(_page + 1);
        firstButton.Click += NumberedPage_Click;
        secondButton.Click += NumberedPage_Click;
        thirdButton.Click += NumberedPage_Click;
        invoicesGrid.CellContentClick += (_, e) =>
        {
            if (!_loading && e.RowIndex >= 0 && e.ColumnIndex == viewColumn.Index
                && invoicesGrid.Rows[e.RowIndex].Tag is int id) DetailRequested?.Invoke(this, id);
        };
        Disposed += (_, _) =>
        {
            if (_viewClosed) return;
            _viewClosed = true;
            ViewClosed?.Invoke(this, EventArgs.Empty);
        };
        ShowLoadError("Chọn mục Hóa đơn bán hàng để tải dữ liệu từ database.");
    }

    public void EnsureLoaded()
    {
        if (_activated || IsDisposed || DesignMode) return;
        _activated = true;
        LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnFilterChanged(object? sender, EventArgs e)
    {
        if (!_loading) FilterChanged?.Invoke(this, EventArgs.Empty);
    }

    private void RequestPage(int page)
    {
        if (!_loading && page >= 1 && page <= _pageCount) PageRequested?.Invoke(this, page);
    }

    private void NumberedPage_Click(object? sender, EventArgs e)
    {
        if (sender is Button { Tag: int page }) RequestPage(page);
    }

    private void ScrollContent_Layout(object? sender, LayoutEventArgs e)
    {
        if (_updatingLayout || IsDisposed || Disposing) return;
        _updatingLayout = true;
        pageLayout.SuspendLayout();
        try
        {
            float scale = DeviceDpi / 96f;
            int availableWidth = scrollContent.ClientSize.Width - (int)(56 * scale)
                - SystemInformation.VerticalScrollBarWidth;
            bool compact = availableWidth < 1000 * scale || scrollContent.ClientSize.Height < 740 * scale;
            scrollContent.Padding = compact
                ? new Padding((int)(18 * scale), (int)(12 * scale), (int)(18 * scale), (int)(12 * scale))
                : new Padding((int)(28 * scale), (int)(20 * scale), (int)(28 * scale), (int)(20 * scale));
            var cardPadding = compact
                ? new Padding((int)(12 * scale), (int)(10 * scale), (int)(12 * scale), (int)(10 * scale))
                : new Padding((int)(22 * scale), (int)(14 * scale), (int)(22 * scale), (int)(14 * scale));
            revenueCard.Padding = completedCard.Padding = averageCard.Padding = refundedCard.Padding = cardPadding;
            revenueValue.Font = completedValue.Font = averageValue.Font = refundedValue.Font =
                AppTheme.Typography.SemiBoldFace(compact ? 18F : 24F);
            revenueHint.Visible = completedHint.Visible = averageHint.Visible = refundedHint.Visible = !compact;
            statisticsLayout.Margin = new Padding(0, 0, 0, (int)((compact ? 12 : 16) * scale));
            invoiceBorder.Padding = compact
                ? new Padding((int)(16 * scale), (int)(14 * scale), (int)(16 * scale), (int)(14 * scale))
                : new Padding((int)(24 * scale), (int)(18 * scale), (int)(24 * scale), (int)(18 * scale));
            pageLayout.RowStyles[0].Height = (compact ? 84 : 108) * scale;
            pageLayout.RowStyles[1].Height = (compact ? 104 : 144) * scale;
            headingLayout.RowStyles[0].Height = (compact ? 52 : 60) * scale;
            invoiceLayout.RowStyles[0].Height = (compact ? 52 : 60) * scale;
            invoiceLayout.RowStyles[1].Height = (compact ? 68 : 76) * scale;
            // Cùng cơ chế InventoryPage: chiều cao theo viewport, không ép theo số dòng bảng.
            pageLayout.MinimumSize = new Size((int)(900 * scale), (int)((compact ? 680 : 880) * scale));
            pageLayout.Height = Math.Max(pageLayout.MinimumSize.Height,
                scrollContent.ClientSize.Height - scrollContent.Padding.Vertical);
            var minimum = new Size(pageLayout.MinimumSize.Width + scrollContent.Padding.Horizontal,
                pageLayout.MinimumSize.Height + scrollContent.Padding.Vertical);
            if (scrollContent.AutoScrollMinSize != minimum) scrollContent.AutoScrollMinSize = minimum;
        }
        finally
        {
            pageLayout.ResumeLayout(true);
            _updatingLayout = false;
        }
    }

    private static string Money(decimal value) => value.ToString("N0", Vietnamese) + "đ";

    private void SetLoading(bool loading)
    {
        _loading = loading;
        searchBox.Enabled = paymentFilter.Enabled = statusFilter.Enabled = periodFilter.Enabled = !loading;
        refreshButton.Enabled = !loading;
        refreshButton.Text = loading ? "Đang tải…" : "Làm mới";
        exportButton.Enabled = false;
        previousButton.Enabled = nextButton.Enabled = firstButton.Enabled = secondButton.Enabled = thirdButton.Enabled = false;
    }

    public void ShowLoading()
    {
        SetLoading(true);
        invoicesGrid.Rows.Clear();
        revenueValue.Text = completedValue.Text = averageValue.Text = refundedValue.Text = "—";
        catalogSubtitle.Text = "Đang tải hóa đơn…";
        paginationLabel.Text = "Đang tải…";
        sampleNote.ForeColor = AppTheme.Colors.TextMuted;
        sampleNote.Text = "Đang đọc dữ liệu từ database…";
    }

    public void ShowInvoices(SalesInvoicesPageDto data)
    {
        SetLoading(false);
        _page = data.Page; _pageCount = data.PageCount;
        revenueValue.Text = Money(data.Revenue);
        completedValue.Text = data.PaidCount.ToString("N0", Vietnamese) + " đơn";
        averageValue.Text = Money(data.Average);
        refundedValue.Text = data.CancelledCount.ToString("N0", Vietnamese) + " đơn";
        invoicesGrid.Rows.Clear();
        foreach (var item in data.Items)
        {
            int index = invoicesGrid.Rows.Add(item.Code, item.CreatedAt, item.Customer, item.Channel, item.Cashier,
                item.PaymentText, item.Total, item.StatusText);
            var row = invoicesGrid.Rows[index];
            row.Tag = item.OrderId;
            bool cancelled = item.Status == AppEnum.OrderStatus.Cancelled;
            var style = row.Cells[statusColumn.Index].Style;
            style.BackColor = cancelled ? AppTheme.Colors.RedAccentSoft : AppTheme.Colors.TealLightBg;
            style.ForeColor = cancelled ? AppTheme.Colors.RedAccent : AppTheme.Colors.TealPrimary;
            style.SelectionBackColor = style.BackColor;
            style.SelectionForeColor = style.ForeColor;
        }
        invoicesGrid.ClearSelection();
        catalogSubtitle.Text = data.TotalCount == 0 ? "Không có hóa đơn phù hợp bộ lọc"
            : $"{data.TotalCount:N0} kết quả · Cập nhật {data.UpdatedAt:dd/MM/yyyy HH:mm}";
        int start = data.TotalCount == 0 ? 0 : (data.Page - 1) * data.PageSize + 1;
        int end = data.TotalCount == 0 ? 0 : start + data.Items.Count - 1;
        paginationLabel.Text = $"{start}–{end} / {data.TotalCount:N0} · Trang {data.Page}/{data.PageCount}";
        int firstPage = Math.Max(1, Math.Min(data.Page - 1, data.PageCount - 2));
        Button[] buttons = { firstButton, secondButton, thirdButton };
        for (int i = 0; i < buttons.Length; i++)
        {
            int page = firstPage + i;
            buttons[i].Text = page.ToString(); buttons[i].Tag = page;
            buttons[i].Visible = page <= data.PageCount;
            buttons[i].Enabled = data.TotalCount > 0;
            buttons[i].BackColor = page == data.Page ? AppTheme.Colors.TealPrimary : Color.White;
            buttons[i].ForeColor = page == data.Page ? Color.White : AppTheme.Colors.TealPrimary;
        }
        previousButton.Enabled = data.Page > 1;
        nextButton.Enabled = data.Page < data.PageCount;
        exportButton.Enabled = data.TotalCount > 0;
        sampleNote.ForeColor = AppTheme.Colors.TextMuted;
        sampleNote.Text = "Thống kê theo bộ lọc, chỉ đơn đã thanh toán cộng doanh thu. Thời gian là ngày tạo; mã HD theo ID đơn.\r\n"
            + "Đơn hủy không phải hoàn tiền. Chưa có dữ liệu hoàn tiền/ngày thanh toán riêng; đây không phải hóa đơn thuế.";
        scrollContent.PerformLayout();
    }

    public void ShowLoadError(string message)
    {
        SetLoading(false);
        invoicesGrid.Rows.Clear();
        revenueValue.Text = completedValue.Text = averageValue.Text = refundedValue.Text = "—";
        catalogSubtitle.Text = "Chưa có dữ liệu · Nhấn Làm mới để tải lại";
        paginationLabel.Text = "0 hóa đơn";
        sampleNote.ForeColor = AppTheme.Colors.RedAccent;
        sampleNote.Text = message;
    }

    public void ShowErrorMessage(string message) => MessageBox.Show(this, message,
        "Hóa đơn bán hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public string? SelectExportPath(string fileName)
    {
        using var dialog = new SaveFileDialog { FileName = fileName, Filter = "CSV (*.csv)|*.csv", DefaultExt = "csv", AddExtension = true };
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }

    public void ShowInvoiceDetail(string title, string text)
    {
        using var dialog = new SalesInvoiceDetailForm(title, text);
        dialog.ShowDialog(this);
    }
}
