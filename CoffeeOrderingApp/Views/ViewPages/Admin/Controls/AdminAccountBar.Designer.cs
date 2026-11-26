#nullable enable
using System.ComponentModel;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin.Controls;

partial class AdminAccountBar
{
    private IContainer? components;
    private TableLayoutPanel rootLayout = null!, contentLayout = null!;
    private TableLayoutPanel userArea = null!, userText = null!;
    private Panel bottomLine = null!;
    private Label avatar = null!, accountName = null!, roleBadge = null!;
    private Button logoutButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        rootLayout = new TableLayoutPanel();
        contentLayout = new TableLayoutPanel();
        userArea = new TableLayoutPanel();
        userText = new TableLayoutPanel();
        bottomLine = new Panel();
        avatar = new Label();
        accountName = new Label();
        roleBadge = new Label();
        logoutButton = new Button();

        SuspendLayout();
        rootLayout.SuspendLayout();
        contentLayout.SuspendLayout();
        userArea.SuspendLayout();
        userText.SuspendLayout();

        // Avatar 42x42 giống hệt TopNavBar
        avatar.Name = "avatarLabel";
        avatar.Text = "QL";
        avatar.Size = new Size(42, 42);
        avatar.BackColor = AppTheme.Colors.TealLightBg;
        avatar.ForeColor = AppTheme.Colors.TealPrimary;
        avatar.Font = AppTheme.Typography.SemiBold(10F);
        avatar.TextAlign = ContentAlignment.MiddleCenter;
        avatar.Anchor = AnchorStyles.None;
        avatar.Margin = new Padding(0, 0, 12, 0);

        // Tên người dùng + Badge vai trò giống hệt TopNavBar
        accountName.Name = "accountName";
        accountName.Text = "Quản lý";
        accountName.AutoSize = true;
        accountName.Font = AppTheme.Typography.SemiBold(10.5F);
        accountName.ForeColor = AppTheme.Colors.TextPrimary;
        accountName.BackColor = Color.Transparent;
        accountName.Margin = Padding.Empty;
        accountName.Anchor = AnchorStyles.Left;

        roleBadge.Name = "roleBadge";
        roleBadge.Text = "Quản lý";
        roleBadge.AutoSize = true;
        roleBadge.Font = AppTheme.Typography.Regular(8F);
        roleBadge.ForeColor = AppTheme.Colors.TealPrimary;
        roleBadge.BackColor = AppTheme.Colors.RoleBadgeBackground;
        roleBadge.Padding = new Padding(8, 2, 8, 2);
        roleBadge.Margin = new Padding(0, 2, 0, 0);
        roleBadge.Anchor = AnchorStyles.Left;

        userText.AutoSize = true;
        userText.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        userText.ColumnCount = 1;
        userText.RowCount = 2;
        userText.Anchor = AnchorStyles.Left;
        userText.Margin = new Padding(0, 0, 16, 0);
        userText.BackColor = Color.Transparent;
        userText.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        userText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        userText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        userText.Controls.Add(accountName, 0, 0);
        userText.Controls.Add(roleBadge, 0, 1);

        // Nút Đăng xuất 92x36 viền đỏ giống hệt TopNavBar
        logoutButton.Name = "logoutButton";
        logoutButton.Text = "Đăng xuất";
        logoutButton.Size = new Size(92, 36);
        logoutButton.FlatStyle = FlatStyle.Flat;
        logoutButton.BackColor = AppTheme.Colors.SurfacePaper;
        logoutButton.ForeColor = AppTheme.Colors.RedAccent;
        logoutButton.Font = AppTheme.Typography.SemiBold(9.5F);
        logoutButton.Cursor = Cursors.Hand;
        logoutButton.TextAlign = ContentAlignment.MiddleCenter;
        logoutButton.Anchor = AnchorStyles.None;
        logoutButton.Margin = Padding.Empty;
        logoutButton.TabStop = false;
        logoutButton.UseVisualStyleBackColor = false;
        logoutButton.FlatAppearance.BorderSize = 1;
        logoutButton.FlatAppearance.BorderColor = AppTheme.Colors.RedAccent;
        logoutButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.RedAccentSoft;
        logoutButton.FlatAppearance.MouseDownBackColor = AppTheme.Colors.RedAccentSoftPressed;
        logoutButton.Click += LogoutButton_Click;

        // Cụm tài khoản bên phải (3 cột AutoSize sát nhau như TopNavBar)
        userArea.AutoSize = true;
        userArea.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        userArea.ColumnCount = 3;
        userArea.RowCount = 1;
        userArea.Anchor = AnchorStyles.Right;
        userArea.Margin = Padding.Empty;
        userArea.BackColor = Color.Transparent;
        userArea.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        userArea.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        userArea.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        userArea.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        userArea.Controls.Add(avatar, 0, 0);
        userArea.Controls.Add(userText, 1, 0);
        userArea.Controls.Add(logoutButton, 2, 0);

        // Khung nội dung: Padding phải 28 = Padding phải của các trang (AdminLayoutStyle.PagePadding)
        // để nút Đăng xuất thẳng mép phải với các card bên dưới
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.ColumnCount = 2;
        contentLayout.RowCount = 1;
        contentLayout.Margin = Padding.Empty;
        contentLayout.Padding = new Padding(28, 0, 28, 0);
        contentLayout.BackColor = Color.Transparent;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Controls.Add(userArea, 1, 0);

        // Đường viền đáy 1px giống hệt TopNavBar
        bottomLine.Dock = DockStyle.Fill;
        bottomLine.Margin = Padding.Empty;
        bottomLine.BackColor = AppTheme.Colors.Border;

        rootLayout.Dock = DockStyle.Fill;
        rootLayout.ColumnCount = 1;
        rootLayout.RowCount = 2;
        rootLayout.Margin = Padding.Empty;
        rootLayout.Padding = Padding.Empty;
        rootLayout.BackColor = Color.Transparent;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
        rootLayout.Controls.Add(contentLayout, 0, 0);
        rootLayout.Controls.Add(bottomLine, 0, 1);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = AppTheme.Colors.SurfacePaper;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);
        Size = new Size(1180, 76);
        Controls.Add(rootLayout);
        Name = "AdminAccountBar";

        userText.ResumeLayout(false);
        userText.PerformLayout();
        userArea.ResumeLayout(false);
        userArea.PerformLayout();
        contentLayout.ResumeLayout(false);
        contentLayout.PerformLayout();
        rootLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
