#nullable enable
using System.ComponentModel;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin.Controls;

partial class AdminAccountBar
{
    private IContainer? components;
    private TableLayoutPanel accountLayout = null!;
    private Label avatar = null!, accountName = null!, roleBadge = null!;
    private Button logoutButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container(); accountLayout = new TableLayoutPanel();
        avatar = new Label(); accountName = new Label(); roleBadge = new Label(); logoutButton = new Button();
        SuspendLayout(); accountLayout.SuspendLayout();
        accountLayout.Dock = DockStyle.Right; accountLayout.Width = 390;
        accountLayout.ColumnCount = 3; accountLayout.RowCount = 2;
        accountLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
        accountLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        accountLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
        accountLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        accountLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        accountLayout.Controls.Add(avatar, 0, 0); accountLayout.SetRowSpan(avatar, 2);
        accountLayout.Controls.Add(accountName, 1, 0); accountLayout.Controls.Add(roleBadge, 1, 1);
        accountLayout.Controls.Add(logoutButton, 2, 0); accountLayout.SetRowSpan(logoutButton, 2);
        avatar.Name = "avatarLabel"; avatar.Text = "MA"; avatar.Dock = DockStyle.Fill;
        avatar.Margin = new Padding(0, 2, 12, 2); avatar.BackColor = AppTheme.Colors.TealLightBg;
        avatar.ForeColor = AppTheme.Colors.TealPrimary; avatar.Font = AppTheme.Typography.SemiBoldFace(13F);
        avatar.TextAlign = ContentAlignment.MiddleCenter;
        accountName.Name = "accountName"; accountName.Text = "Nguyễn Minh Anh"; accountName.Dock = DockStyle.Fill;
        accountName.Margin = Padding.Empty; accountName.Font = AppTheme.Typography.SemiBoldFace(10F);
        accountName.AutoEllipsis = true; accountName.TextAlign = ContentAlignment.MiddleLeft;
        roleBadge.Name = "roleBadge"; roleBadge.Text = "Quản lý"; roleBadge.AutoSize = true;
        roleBadge.Anchor = AnchorStyles.Left; roleBadge.Padding = new Padding(8, 2, 8, 2); roleBadge.Margin = Padding.Empty;
        roleBadge.BackColor = Color.FromArgb(251, 239, 204); roleBadge.ForeColor = Color.FromArgb(122, 94, 33);
        roleBadge.Font = AppTheme.Typography.Regular(8F);
        // Kho tài nguyên hiện chưa có icon đăng xuất riêng; dùng nút chữ có nhãn rõ ràng.
        logoutButton.Name = "logoutButton"; logoutButton.Text = "Đăng xuất"; logoutButton.Dock = DockStyle.Fill;
        logoutButton.Margin = new Padding(12, 3, 0, 3); logoutButton.FlatStyle = FlatStyle.Flat;
        logoutButton.FlatAppearance.BorderSize = 0; logoutButton.BackColor = Color.White;
        logoutButton.ForeColor = AppTheme.Colors.RedAccent; logoutButton.UseVisualStyleBackColor = false;
        logoutButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.RedAccentSoft;
        logoutButton.FlatAppearance.MouseDownBackColor = AppTheme.Colors.RedAccentSoftPressed;
        logoutButton.Cursor = Cursors.Hand; logoutButton.Font = AppTheme.Typography.SemiBoldFace(9F);
        logoutButton.Click += LogoutButton_Click;
        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White; ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F); Padding = new Padding(24, 12, 32, 12);
        Size = new Size(1180, 78); Controls.Add(accountLayout); Name = "AdminAccountBar";
        accountLayout.ResumeLayout(false); accountLayout.PerformLayout(); ResumeLayout(false);
    }
}
