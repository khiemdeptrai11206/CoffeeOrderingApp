using System.Globalization;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage : UserControl, IDashboardView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private bool _activated, _viewClosed;

    public event EventHandler? LoadRequested;
    public event EventHandler? ViewClosed;

    public DashboardPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        refreshButton.Click += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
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

    public void ShowOverview(DashboardOverviewDto data)
    {
        subtitleLabel.Text = $"Tình hình kinh doanh ngày {data.Today:dd/MM/yyyy}";
        revenueValue.Text = data.TodayRevenue.ToString("N0", Vietnamese) + "đ";
        ordersValue.Text = data.TodayOrders.ToString("N0", Vietnamese);
        alertsValue.Text = data.LowStockCount.ToString("N0", Vietnamese);
        alertsValue.ForeColor = data.LowStockCount > 0 ? AppTheme.Colors.RedAccent : AppTheme.Colors.Success;

        revenueChart.SetRevenue(data.HourlyRevenue);

        topProductsGrid.Rows.Clear();
        foreach (var p in data.TopProducts)
        {
            topProductsGrid.Rows.Add(p.Name, p.Quantity.ToString("N0", Vietnamese), p.Revenue);
        }
        topProductsGrid.ClearSelection();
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
