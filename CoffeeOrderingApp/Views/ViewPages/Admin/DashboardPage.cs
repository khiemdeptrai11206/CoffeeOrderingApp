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
        subtitleLabel.Text = $"Cập nhật ngày {data.Today:dd/MM/yyyy}";
        revenueValue.Text = data.TodayRevenue.ToString("N0", Vietnamese) + "đ";
        ordersValue.Text = data.TodayOrders.ToString("N0", Vietnamese);
        alertsValue.Text = data.TodayProfit.ToString("N0", Vietnamese) + "đ";
        alertsValue.ForeColor = data.TodayProfit >= 0 ? AppTheme.Colors.Success : AppTheme.Colors.Danger;

        BindSevenDaysRevenue(data.LastSevenDaysRevenue, data.Today);

        topProductsGrid.Rows.Clear();
        foreach (var p in data.TopProducts)
        {
            topProductsGrid.Rows.Add(p.Name, p.Quantity.ToString("N0", Vietnamese), p.Revenue);
        }
        topProductsGrid.ClearSelection();
    }

    private void BindSevenDaysRevenue(IReadOnlyList<DailyRevenueItemDto> days, DateTime today)
    {
        decimal totalWeekRevenue = days.Sum(d => d.Revenue);
        decimal maxRevenue = days.Count == 0 ? 0m : days.Max(d => d.Revenue);
        dailySummaryLabel.Text = $"Tổng 7 ngày: {totalWeekRevenue.ToString("N0", Vietnamese)}đ";

        for (int i = 0; i < SevenDayCount; i++)
        {
            if (i >= days.Count)
            {
                _dayDateLabels[i].Text = "—";
                _dayProgressBars[i].Value = 0;
                _dayValueLabels[i].Text = "0đ (0 đơn)";
                continue;
            }

            var item = days[i];
            bool isToday = item.Date.Date == today.Date;

            _dayDateLabels[i].Text = isToday
                ? $"{item.Date:dd/MM} (Hôm nay)"
                : item.Date.ToString("ddd, dd/MM", Vietnamese);
            _dayDateLabels[i].Font = isToday
                ? AppTheme.Typography.SemiBoldFace(9.5F)
                : AppTheme.Typography.Regular(9.5F);
            _dayDateLabels[i].ForeColor = isToday
                ? AppTheme.Colors.TealPrimary
                : AppTheme.Colors.TextPrimary;

            int percent = maxRevenue <= 0m
                ? 0
                : Math.Clamp((int)Math.Round(item.Revenue / maxRevenue * 100m), 0, 100);
            _dayProgressBars[i].Value = percent;

            _dayValueLabels[i].Text = $"{item.Revenue.ToString("N0", Vietnamese)}đ ({item.OrderCount} đơn)";
            _dayValueLabels[i].Font = item.Revenue > 0m
                ? AppTheme.Typography.SemiBoldFace(9.5F)
                : AppTheme.Typography.Regular(9.5F);
            _dayValueLabels[i].ForeColor = item.Revenue > 0m
                ? AppTheme.Colors.TealPrimary
                : AppTheme.Colors.TextMuted;
        }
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
