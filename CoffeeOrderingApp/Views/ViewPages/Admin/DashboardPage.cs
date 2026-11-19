using System.Globalization;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage : Form, IDashboardView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private bool _isLoggingOut, _viewClosed, _loading;

    public event EventHandler? LoggedOut;
    public event EventHandler? LoadRequested;
    public event EventHandler? LogoutRequested;
    public event EventHandler? ViewClosed;

    public DashboardPage()
    {
        InitializeComponent();
        ShowUserProfile("…", "—");
        ResetDashboard();
        refreshButton.Click += (_, _) =>
        {
            if (!_loading && !_isLoggingOut) LoadRequested?.Invoke(this, EventArgs.Empty);
        };
        Shown += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
        Disposed += NotifyViewClosed;
        FormClosed += (_, _) =>
        {
            NotifyViewClosed(this, EventArgs.Empty);
            if (!_isLoggingOut) Application.Exit();
        };
    }

    private void LogoutButton_Click(object? sender, EventArgs e)
    {
        if (!_isLoggingOut) LogoutRequested?.Invoke(this, EventArgs.Empty);
    }

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    public void CompleteLogout()
    {
        _isLoggingOut = true;
        LoggedOut?.Invoke(this, EventArgs.Empty);
        Close();
    }

    private static string Money(decimal value) => value.ToString("N0", Vietnamese) + "đ";

    private static string Initials(string name)
    {
        string[] words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return "?";
        return words.Length == 1
            ? words[0][..Math.Min(2, words[0].Length)].ToUpper(Vietnamese)
            : $"{words[0][0]}{words[^1][0]}".ToUpper(Vietnamese);
    }

    public void ShowUserProfile(string name, string role)
    {
        accountName.Text = name;
        roleBadge.Text = role;
        avatar.Text = Initials(name);
    }

    private void ResetDashboard()
    {
        subtitleLabel.Text = $"Tình hình kinh doanh hôm nay, {DateTime.Now:dd/MM/yyyy}";
        revenueValue.Text = ordersValue.Text = "—";
        revenueHint.Text = ordersHint.Text = "Đang tải dữ liệu…";
        revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        stockValue.Text = "Chưa hỗ trợ";
        stockHint.Text = "Chưa kết nối dữ liệu tồn kho";
        chartSubtitle.Text = bestSubtitle.Text = "Đang tải dữ liệu…";
        productsGrid.Rows.Clear();
        revenueChart.SetMessage("Đang tải dữ liệu…");
    }

    public void ShowLoading()
    {
        _loading = true;
        refreshButton.Enabled = false;
        refreshButton.Text = "Đang tải…";
        ResetDashboard();
    }

    private void FinishLoading()
    {
        _loading = false;
        refreshButton.Enabled = !_isLoggingOut;
        refreshButton.Text = "Làm mới";
    }

    public void ShowLoadError(string message)
    {
        revenueValue.Text = ordersValue.Text = "—";
        revenueHint.Text = ordersHint.Text = "Không tải được dữ liệu";
        chartSubtitle.Text = bestSubtitle.Text = "Không tải được dữ liệu · Nhấn Làm mới để thử lại";
        productsGrid.Rows.Clear();
        revenueChart.SetMessage("Không tải được dữ liệu");
        FinishLoading();
        ShowErrorMessage(message);
    }

    public void ShowErrorMessage(string message) => MessageBox.Show(this, message,
        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public void ShowDashboard(DashboardDto data, decimal averageOrderValue, decimal? revenueGrowthPercent)
    {
        subtitleLabel.Text = $"Tình hình kinh doanh hôm nay, {data.UpdatedAt:dd/MM/yyyy}";
        revenueValue.Text = Money(data.Revenue);
        ordersValue.Text = data.OrderCount.ToString("N0", Vietnamese) + " đơn";
        ordersHint.Text = "Trung bình " + Money(averageOrderValue) + " / đơn";
        if (!revenueGrowthPercent.HasValue)
        {
            revenueHint.Text = "Chưa có mốc so sánh hôm qua";
            revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        }
        else
        {
            decimal growth = revenueGrowthPercent.Value;
            revenueHint.Text = $"{(growth >= 0 ? "Tăng" : "Giảm")} {Math.Abs(growth).ToString("N1", Vietnamese)}% so với cùng giờ hôm qua";
            revenueHint.ForeColor = growth >= 0 ? AppTheme.Colors.Success : AppTheme.Colors.Danger;
        }
        revenueChart.SetRevenue(data.HourlyRevenue);
        chartSubtitle.Text = $"Hôm nay · Cập nhật đến {data.UpdatedAt:HH:mm}";
        bestSubtitle.Text = data.BestSellers.Count == 0 ? "Chưa có món bán hôm nay" : "Top 4 hôm nay";
        productsGrid.Rows.Clear();
        int rank = 1;
        foreach (var product in data.BestSellers.Take(4))
            productsGrid.Rows.Add(rank++, product.Name, product.Quantity, product.Revenue);
        productsGrid.ClearSelection();
        FinishLoading();
    }

    private void ScrollContent_Layout(object? sender, LayoutEventArgs e)
    {
        var minimum = new Size(contentLayout.MinimumSize.Width + scrollContent.Padding.Horizontal,
            contentLayout.MinimumSize.Height + scrollContent.Padding.Vertical);
        if (scrollContent.AutoScrollMinSize != minimum) scrollContent.AutoScrollMinSize = minimum;
    }
}
