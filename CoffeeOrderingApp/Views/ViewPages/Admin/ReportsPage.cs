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
    public event EventHandler? ExportRequested;
    public event EventHandler? ViewClosed;

    public DateTime ReportDate => reportDatePicker.Value.Date;

    public DashboardPeriod ReportPeriod => periodComboBox.SelectedIndex switch
    {
        0 => DashboardPeriod.Day,
        2 => DashboardPeriod.Year,
        _ => DashboardPeriod.Month
    };

    public ReportsPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        refreshButton.Click += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
        exportButton.Click += (_, _) => ExportRequested?.Invoke(this, EventArgs.Empty);
        periodComboBox.SelectedIndexChanged += (_, _) =>
        {
            if (_activated && !_viewClosed) LoadRequested?.Invoke(this, EventArgs.Empty);
        };
        reportDatePicker.ValueChanged += (_, _) =>
        {
            if (_activated && !_viewClosed) LoadRequested?.Invoke(this, EventArgs.Empty);
        };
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

    public string? SelectExportPath(string fileName)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Xuất báo cáo doanh thu",
            FileName = fileName,
            Filter = "Tệp CSV (*.csv)|*.csv",
            DefaultExt = "csv"
        };
        return dialog.ShowDialog(FindForm() ?? (IWin32Window)this) == DialogResult.OK ? dialog.FileName : null;
    }

    public void ShowReport(SalesReportDto data)
    {
        subtitleLabel.Text = ReportPeriod switch
        {
            DashboardPeriod.Day => $"Kỳ báo cáo: Ngày {data.StartDate:dd/MM/yyyy}",
            DashboardPeriod.Year => $"Kỳ báo cáo: Năm {data.StartDate:yyyy}",
            _ => $"Kỳ báo cáo: Tháng {data.StartDate:MM/yyyy}"
        };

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

    public void ShowInfoMessage(string message) => MessageBox.Show(
        FindForm() ?? (IWin32Window)this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }
}
