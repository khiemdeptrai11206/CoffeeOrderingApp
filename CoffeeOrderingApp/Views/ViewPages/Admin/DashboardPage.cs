using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage : Form
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private decimal[] _hourlyRevenue = new decimal[24];
    private string _avatarInitials = "?";
    private bool _isLoggingOut;

    public event EventHandler? LoggedOut;

    public DashboardPage()
    {
        InitializeComponent();
        ApplyUserProfile();
        ResetDashboard();
        Shown += DashboardPage_Shown;
        FormClosed += (_, _) =>
        {
            if (!_isLoggingOut)
                Application.Exit();
        };
    }

    private void LogoutButton_Paint(object? sender, PaintEventArgs e)
    {
        // Dùng lại đúng biểu tượng Logout của TopNavBar trong màn hình OpenTable.
        float scale = logoutButton.DeviceDpi / 96f;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        CoffeeOrderingApp.Views.POS.Icons.Draw(e.Graphics,
            CoffeeOrderingApp.Views.POS.IconKind.Logout,
            RectangleF.Inflate(logoutButton.ClientRectangle, -9 * scale, -9 * scale),
            Color.FromArgb(70, 64, 60), 1.8f);
    }

    private void LogoutButton_Click(object? sender, EventArgs e)
    {
        if (_isLoggingOut) return;
        var (success, message) = new AuthService().logout();
        if (!success)
        {
            MessageBox.Show(this, message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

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

    private void ApplyUserProfile()
    {
        var user = UserSession.CurrentUser;
        accountName.Text = user?.Name ?? "Chưa đăng nhập";
        accountName.AutoEllipsis = true;
        roleBadge.Text = user?.Role switch
        {
            CoffeeOrderingApp.Utils.Enum.UserRole.Manager => "Quản lý",
            CoffeeOrderingApp.Utils.Enum.UserRole.Staff => "Nhân viên",
            CoffeeOrderingApp.Utils.Enum.UserRole.Customer => "Khách hàng",
            _ => "—"
        };
        _avatarInitials = Initials(accountName.Text);
        avatar.Invalidate();
    }

    private void ResetDashboard()
    {
        subtitleLabel.Text = $"Tình hình kinh doanh và tồn kho hôm nay, {DateTime.Now:dd/MM/yyyy}";
        revenueValue.Text = ordersValue.Text = "—";
        revenueHint.Text = ordersHint.Text = "Đang tải dữ liệu…";
        stockValue.Text = "—";
        stockHint.Text = "Chưa có dữ liệu tồn kho";
        stockHint.Font = new Font("Segoe UI", 8.5F);
        chartSubtitle.Text = "Đang tải dữ liệu…";
        bestSubtitle.Text = "Đang tải dữ liệu…";
        product1.Visible = product2.Visible = product3.Visible = product4.Visible = false;
    }

    private async void DashboardPage_Shown(object? sender, EventArgs e)
    {
        try
        {
            DashboardDto data = await new DashboardService().LoadAsync(DateTime.Now);
            if (IsDisposed || Disposing) return;
            ApplyDashboard(data);
        }
        catch (Exception)
        {
            if (IsDisposed || Disposing) return;
            revenueHint.Text = ordersHint.Text = "Không tải được dữ liệu";
            chartSubtitle.Text = bestSubtitle.Text = "Không tải được dữ liệu";
            MessageBox.Show(this, "Không thể tải tổng quan bán hàng. Vui lòng kiểm tra kết nối database và mở lại trang.",
                "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ApplyDashboard(DashboardDto data)
    {
        subtitleLabel.Text = $"Tình hình kinh doanh và tồn kho hôm nay, {data.UpdatedAt:dd/MM/yyyy}";
        revenueValue.Text = Money(data.Revenue);
        ordersValue.Text = $"{data.OrderCount:N0} đơn";
        ordersHint.Text = "Trung bình " + Money(data.OrderCount == 0 ? 0 : data.Revenue / data.OrderCount) + " / đơn";
        revenueHint.Font = new Font("Segoe UI", 8F);
        if (data.YesterdayRevenue == 0)
        {
            revenueHint.Text = "Chưa có mốc so sánh hôm qua";
            revenueHint.ForeColor = Color.FromArgb(96, 113, 117);
        }
        else
        {
            decimal growth = (data.Revenue - data.YesterdayRevenue) / data.YesterdayRevenue * 100;
            revenueHint.Text = $"{(growth >= 0 ? "↗" : "↘")} {Math.Abs(growth).ToString("N1", Vietnamese)}% so với cùng giờ hôm qua";
            revenueHint.ForeColor = growth >= 0 ? Color.FromArgb(42, 133, 83) : Color.FromArgb(190, 65, 65);
        }
        _hourlyRevenue = data.HourlyRevenue;
        chartSubtitle.Text = $"Cập nhật đến {data.UpdatedAt:HH:mm}";
        chartPanel.Invalidate();
        bestSubtitle.Text = data.BestSellers.Count == 0 ? "Chưa có món bán hôm nay" : "Top 4 hôm nay · Trước giảm giá";
        bestSubtitle.Font = new Font("Segoe UI", 8F);
        Panel[] rows = { product1, product2, product3, product4 };
        Label[] names = { name1, name2, name3, name4 };
        Label[] quantities = { sold1, sold2, sold3, sold4 };
        Label[] amounts = { amount1, amount2, amount3, amount4 };
        Label[] initials = { initials1, initials2, initials3, initials4 };
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i].Visible = i < data.BestSellers.Count;
            if (i >= data.BestSellers.Count) continue;
            var product = data.BestSellers[i];
            names[i].Text = product.Name;
            names[i].AutoEllipsis = true;
            quantities[i].Text = $"{product.Quantity:N0} đã bán";
            amounts[i].Text = Money(product.Revenue);
            initials[i].Text = Initials(product.Name);
        }
    }

    // Doanh thu thực tế theo giờ, toàn bộ 24 giờ trong ngày.
    private void ChartPanel_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float scale = chartPanel.DeviceDpi / 96f;
        RectangleF plot = new RectangleF(78 * scale, 16 * scale,
            chartPanel.ClientSize.Width - 94 * scale,
            chartPanel.ClientSize.Height - 54 * scale);
        if (plot.Width <= 0 || plot.Height <= 0) return;

        using Pen grid = new Pen(Color.FromArgb(230, 236, 232));
        using Brush muted = new SolidBrush(Color.FromArgb(96, 113, 117));
        using Brush bar = new SolidBrush(Color.FromArgb(47, 151, 141));
        using Font font = new Font("Segoe UI", 9F);
        using StringFormat right = new StringFormat { Alignment = StringAlignment.Far };
        using StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
        decimal maximum = Math.Max(1000m, _hourlyRevenue.Max());
        for (int i = 0; i < 5; i++)
        {
            float y = plot.Top + plot.Height * i / 4;
            g.DrawLine(grid, plot.Left, y, plot.Right, y);
            g.DrawString(Money(maximum * (4 - i) / 4), font, muted,
                new RectangleF(0, y - 8 * scale, plot.Left - 10 * scale, 22 * scale), right);
        }

        float slot = plot.Width / _hourlyRevenue.Length;
        float width = Math.Min(36 * scale, slot * 0.58f);
        for (int i = 0; i < _hourlyRevenue.Length; i++)
        {
            float height = plot.Height * (float)(_hourlyRevenue[i] / maximum);
            float x = plot.Left + slot * (i + 0.5f);
            g.FillRectangle(bar, x - width / 2, plot.Bottom - height, width, height);
            if (i % 3 == 0)
                g.DrawString(i + ":00", font, muted,
                    new RectangleF(x - 24 * scale, plot.Bottom + 12 * scale, 48 * scale, 24 * scale), center);
        }
        if (_hourlyRevenue.All(value => value == 0))
            g.DrawString("Chưa có doanh thu hôm nay", font, muted, plot, center);
    }

    private void ChartPanel_Resize(object? sender, EventArgs e) => chartPanel.Invalidate();

    private static GraphicsPath RoundedRectangle(RectangleF bounds, float radius)
    {
        float diameter = radius * 2;
        GraphicsPath path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    // Panel chuẩn: vẽ nền và viền bo nhẹ, không cần thư viện hoặc ảnh ngoài.
    private void Card_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel || panel.Width < 24 || panel.Height < 24) return;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(panel.Parent?.BackColor ?? BackColor);
        float scale = panel.DeviceDpi / 96f;
        using GraphicsPath path = RoundedRectangle(
            new RectangleF(0.5f, 0.5f, panel.Width - 1, panel.Height - 1), 9 * scale);
        using Brush fill = new SolidBrush(panel.BackColor);
        using Pen border = new Pen(Color.FromArgb(214, 222, 218));
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(border, path);
    }

    private void Avatar_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using Brush fill = new SolidBrush(Color.FromArgb(224, 238, 232));
        e.Graphics.FillEllipse(fill, 1, 1, panel.Width - 2, panel.Height - 2);
        TextRenderer.DrawText(e.Graphics, _avatarInitials, panel.Font, panel.ClientRectangle,
            Color.FromArgb(22, 76, 74), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void CoffeeLogo_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = panel.Width / 44f;
        using GraphicsPath tile = RoundedRectangle(new RectangleF(1, 1, panel.Width - 2, panel.Height - 2), 8 * s);
        using Brush fill = new SolidBrush(Color.FromArgb(48, 104, 99));
        using Pen pen = new Pen(Color.White, 1.8f * s);
        g.FillPath(fill, tile);
        g.DrawArc(pen, 27 * s, 17 * s, 9 * s, 10 * s, -90, 180);
        g.DrawLine(pen, 12 * s, 17 * s, 28 * s, 17 * s);
        g.DrawLine(pen, 12 * s, 17 * s, 14 * s, 29 * s);
        g.DrawLine(pen, 28 * s, 17 * s, 26 * s, 29 * s);
        g.DrawLine(pen, 14 * s, 29 * s, 26 * s, 29 * s);
        g.DrawLine(pen, 10 * s, 33 * s, 31 * s, 33 * s);
        g.DrawArc(pen, 18 * s, 6 * s, 5 * s, 8 * s, 80, 180);
    }
}
