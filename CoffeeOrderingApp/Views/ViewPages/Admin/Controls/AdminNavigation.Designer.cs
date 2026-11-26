#nullable enable
using System.ComponentModel;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin.Controls;

partial class AdminNavigation
{
    private IContainer? components;
    private TableLayoutPanel brandLayout = null!, navigationLayout = null!;
    private Label coffeeMark = null!, appName = null!, caption = null!;
    private Button overviewButton = null!, categoriesButton = null!, inventoryButton = null!, invoicesButton = null!, reportsButton = null!, usersButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        brandLayout = new TableLayoutPanel(); navigationLayout = new TableLayoutPanel();
        coffeeMark = new Label(); appName = new Label(); caption = new Label();
        invoicesButton = new Button(); reportsButton = new Button(); usersButton = new Button();
        overviewButton = new Button(); categoriesButton = new Button(); inventoryButton = new Button();
        SuspendLayout(); brandLayout.SuspendLayout(); navigationLayout.SuspendLayout();

        brandLayout.Dock = DockStyle.Top; brandLayout.Height = 126;
        brandLayout.ColumnCount = 1; brandLayout.RowCount = 3;
        brandLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        brandLayout.Controls.Add(coffeeMark, 0, 0); brandLayout.Controls.Add(appName, 0, 1);
        brandLayout.Controls.Add(caption, 0, 2);
        coffeeMark.Text = "☕"; coffeeMark.Dock = DockStyle.Fill; coffeeMark.Margin = Padding.Empty;
        coffeeMark.Font = new Font("Segoe UI Symbol", 21F); coffeeMark.ForeColor = Color.White;
        coffeeMark.Padding = new Padding(12, 0, 0, 0);
        appName.Text = "CoffeeOrderingApp"; appName.Dock = DockStyle.Fill; appName.Margin = Padding.Empty;
        appName.Font = AppTheme.Typography.SemiBoldFace(12F); appName.ForeColor = Color.White;
        appName.Padding = new Padding(12, 0, 0, 0); appName.TextAlign = ContentAlignment.MiddleLeft;
        caption.Text = "CAFE POS"; caption.Dock = DockStyle.Fill; caption.Margin = Padding.Empty;
        caption.Padding = new Padding(12, 2, 0, 0); caption.ForeColor = Color.FromArgb(170, 201, 191);
        caption.Font = AppTheme.Typography.Regular(8.5F);

        navigationLayout.Dock = DockStyle.Top; navigationLayout.Height = 324;
        navigationLayout.ColumnCount = 1; navigationLayout.RowCount = 6;
        navigationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        navigationLayout.Controls.Add(overviewButton, 0, 0);
        navigationLayout.Controls.Add(categoriesButton, 0, 1);
        navigationLayout.Controls.Add(inventoryButton, 0, 2);
        navigationLayout.Controls.Add(invoicesButton, 0, 3);
        navigationLayout.Controls.Add(reportsButton, 0, 4);
        navigationLayout.Controls.Add(usersButton, 0, 5);

        overviewButton.Name = "overviewButton"; overviewButton.Text = "Tổng quan";
        overviewButton.Dock = DockStyle.Fill; overviewButton.Margin = new Padding(0, 4, 0, 4);
        overviewButton.Padding = new Padding(12, 0, 0, 0); overviewButton.TextAlign = ContentAlignment.MiddleLeft;
        overviewButton.FlatStyle = FlatStyle.Flat; overviewButton.FlatAppearance.BorderSize = 0;
        overviewButton.BackColor = Color.White; overviewButton.ForeColor = Color.FromArgb(22, 76, 74);
        overviewButton.UseVisualStyleBackColor = false; overviewButton.Cursor = Cursors.Hand;
        overviewButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealLightBg;
        overviewButton.Font = AppTheme.Typography.SemiBoldFace(10F);
        overviewButton.Click += OverviewButton_Click;

        categoriesButton.Name = "categoriesButton"; categoriesButton.Text = "Quản lý danh mục";
        categoriesButton.UseMnemonic = false;
        categoriesButton.Dock = DockStyle.Fill; categoriesButton.Margin = new Padding(0, 4, 0, 4);
        categoriesButton.Padding = new Padding(12, 0, 0, 0); categoriesButton.TextAlign = ContentAlignment.MiddleLeft;
        categoriesButton.FlatStyle = FlatStyle.Flat; categoriesButton.FlatAppearance.BorderSize = 0;
        categoriesButton.BackColor = Color.FromArgb(22, 76, 74); categoriesButton.ForeColor = Color.White;
        categoriesButton.UseVisualStyleBackColor = false; categoriesButton.Cursor = Cursors.Hand;
        categoriesButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealLightBg;
        categoriesButton.Font = AppTheme.Typography.SemiBoldFace(10F);
        categoriesButton.Click += CategoriesButton_Click;

        inventoryButton.Name = "inventoryButton"; inventoryButton.Text = "Quản lý hàng hóa";
        inventoryButton.UseMnemonic = false;
        inventoryButton.Dock = DockStyle.Fill; inventoryButton.Margin = new Padding(0, 4, 0, 4);
        inventoryButton.Padding = new Padding(12, 0, 0, 0); inventoryButton.TextAlign = ContentAlignment.MiddleLeft;
        inventoryButton.FlatStyle = FlatStyle.Flat; inventoryButton.FlatAppearance.BorderSize = 0;
        inventoryButton.BackColor = Color.FromArgb(22, 76, 74); inventoryButton.ForeColor = Color.White;
        inventoryButton.UseVisualStyleBackColor = false; inventoryButton.Cursor = Cursors.Hand;
        inventoryButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealLightBg;
        inventoryButton.Font = AppTheme.Typography.SemiBoldFace(10F);
        inventoryButton.Click += InventoryButton_Click;

        invoicesButton.Name = "invoicesButton"; invoicesButton.Text = "Hóa đơn bán hàng"; invoicesButton.Dock = DockStyle.Fill;
        invoicesButton.UseMnemonic = false;
        invoicesButton.Padding = new Padding(12, 0, 0, 0); invoicesButton.Margin = new Padding(0, 4, 0, 4);
        invoicesButton.TextAlign = ContentAlignment.MiddleLeft; invoicesButton.FlatStyle = FlatStyle.Flat;
        invoicesButton.FlatAppearance.BorderSize = 0; invoicesButton.UseVisualStyleBackColor = false;
        invoicesButton.Font = AppTheme.Typography.SemiBoldFace(10F); invoicesButton.Cursor = Cursors.Hand;
        invoicesButton.Click += InvoicesButton_Click;

        reportsButton.Name = "reportsButton"; reportsButton.Text = "Báo cáo & thống kê"; reportsButton.Dock = DockStyle.Fill;
        reportsButton.UseMnemonic = false;
        reportsButton.Padding = new Padding(12, 0, 0, 0); reportsButton.Margin = new Padding(0, 4, 0, 4);
        reportsButton.TextAlign = ContentAlignment.MiddleLeft; reportsButton.FlatStyle = FlatStyle.Flat;
        reportsButton.FlatAppearance.BorderSize = 0; reportsButton.UseVisualStyleBackColor = false;
        reportsButton.Font = AppTheme.Typography.SemiBoldFace(10F); reportsButton.Cursor = Cursors.Hand;
        reportsButton.Click += ReportsButton_Click;

        usersButton.Name = "usersButton"; usersButton.Text = "Thống kê người dùng"; usersButton.Dock = DockStyle.Fill;
        usersButton.UseMnemonic = false;
        usersButton.Padding = new Padding(12, 0, 0, 0); usersButton.Margin = new Padding(0, 4, 0, 4);
        usersButton.TextAlign = ContentAlignment.MiddleLeft; usersButton.FlatStyle = FlatStyle.Flat;
        usersButton.FlatAppearance.BorderSize = 0; usersButton.UseVisualStyleBackColor = false;
        usersButton.Font = AppTheme.Typography.SemiBoldFace(10F); usersButton.Cursor = Cursors.Hand;
        usersButton.Click += UsersButton_Click;

        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(22, 76, 74); Font = AppTheme.Typography.Regular(10F);
        Padding = new Padding(20, 20, 20, 20); Size = new Size(270, 970); AutoScroll = true;
        Controls.Add(navigationLayout); Controls.Add(brandLayout);
        Name = "AdminNavigation";
        navigationLayout.ResumeLayout(false); brandLayout.ResumeLayout(false); ResumeLayout(false);
    }
}
