using System.Globalization;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class ReportsPage : UserControl, IReportsView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private bool _activated, _viewClosed;

    public event EventHandler? LoadRequested;
    public event EventHandler? ViewClosed;

    public ReportsPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        Disposed += NotifyViewClosed;
    }

    public void EnsureLoaded()
    {
        if (IsDisposed || DesignMode) return;
        if (!_activated)
        {
            _activated = true;
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Reload()
    {
        if (IsDisposed || DesignMode) return;
        _activated = true;
        LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    public void ShowReport(SalesReportDto data)
    {
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Text = "Tổng hợp toàn bộ hóa đơn đã thanh toán";

        revenueValue.Text = data.TotalRevenue.ToString("N0", Vietnamese) + "đ";
        ordersValue.Text = data.OrderCount.ToString("N0", Vietnamese);
        profitValue.Text = data.EstimatedProfit.ToString("N0", Vietnamese) + "đ";
        profitValue.ForeColor = data.EstimatedProfit >= 0 ? AppTheme.Colors.Success : AppTheme.Colors.Danger;

        reportGrid.Rows.Clear();
        foreach (var item in data.Items)
        {
            reportGrid.Rows.Add(
                item.Name,
                item.CategoryName,
                item.SoldQuantity.ToString("N0", Vietnamese),
                item.Revenue,
                item.Profit);
        }
        reportGrid.ClearSelection();
    }

    public void ShowErrorMessage(string message) => MessageBox.Show(
        FindForm() ?? (IWin32Window)this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }
}
