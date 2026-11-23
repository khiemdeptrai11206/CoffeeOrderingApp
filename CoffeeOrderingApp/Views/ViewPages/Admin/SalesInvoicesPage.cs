using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class SalesInvoicesPage : UserControl
{
    private bool _updatingLayout;

    public SalesInvoicesPage()
    {
        InitializeComponent();
        DoubleBuffered = true;
        LoadSampleData();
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

    private void LoadSampleData()
    {
        revenueValue.Text = "625.000đ";
        completedValue.Text = "48 đơn";
        averageValue.Text = "89.292đ";
        refundedValue.Text = "1 đơn";

        paymentFilter.Items.AddRange(new object[] { "Tất cả phương thức", "Tiền mặt", "Chuyển khoản", "Thẻ" });
        statusFilter.Items.AddRange(new object[] { "Tất cả trạng thái", "Đã thanh toán", "Đã hoàn tiền" });
        periodFilter.Items.AddRange(new object[] { "Hôm nay", "Hôm qua", "7 ngày qua", "Tháng này" });
        paymentFilter.SelectedIndex = statusFilter.SelectedIndex = periodFilter.SelectedIndex = 0;

        invoicesGrid.Rows.Add("HD-20250520-049", new DateTime(2025, 5, 20, 15, 24, 0), "Khách lẻ", "Tại quầy", "Trần Thu Hà", "Tiền mặt", 115000m, "Đã thanh toán");
        invoicesGrid.Rows.Add("HD-20250520-048", new DateTime(2025, 5, 20, 14, 50, 0), "Nguyễn Ngọc Mai", "Bàn B01", "Lê Hoàng Nam", "Tiền mặt", 71000m, "Đã thanh toán");
        invoicesGrid.Rows.Add("HD-20250520-047", new DateTime(2025, 5, 20, 14, 35, 0), "Trần Minh Khang", "Bàn B07", "Trần Thu Hà", "Chuyển khoản", 128000m, "Đã thanh toán");
        invoicesGrid.Rows.Add("HD-20250520-046", new DateTime(2025, 5, 20, 13, 58, 0), "Khách lẻ", "Tại quầy", "Trần Thu Hà", "Thẻ", 96000m, "Đã thanh toán");
        invoicesGrid.Rows.Add("HD-20250520-045", new DateTime(2025, 5, 20, 13, 42, 0), "Phạm Thanh Thảo", "Bàn B02", "Lê Hoàng Nam", "Tiền mặt", 54000m, "Đã hoàn tiền");
        invoicesGrid.Rows.Add("HD-20250520-044", new DateTime(2025, 5, 20, 12, 20, 0), "Khách lẻ", "Bàn B11", "Trần Thu Hà", "Chuyển khoản", 215000m, "Đã thanh toán");

        foreach (DataGridViewRow row in invoicesGrid.Rows)
        {
            bool refunded = Equals(row.Cells[statusColumn.Index].Value, "Đã hoàn tiền");
            var style = row.Cells[statusColumn.Index].Style;
            style.BackColor = refunded ? Color.FromArgb(237, 240, 242) : AppTheme.Colors.TealLightBg;
            style.ForeColor = refunded ? Color.FromArgb(78, 88, 96) : AppTheme.Colors.TealPrimary;
            style.SelectionBackColor = style.BackColor;
            style.SelectionForeColor = style.ForeColor;
        }
        invoicesGrid.ClearSelection();
        scrollContent.PerformLayout();
    }
}
