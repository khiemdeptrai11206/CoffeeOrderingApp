using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.POS;

public class TopNavBar : UserControl
{
    public event EventHandler? LogoutClicked;
    public event EventHandler? TablesClicked;
    public event EventHandler? HistoryClicked;

    private readonly List<Font> _ownedFonts = new();

    private readonly Label _brandLabel;
    private readonly Label _tablesLabel;
    private readonly Label _historyLabel;
    private readonly Label _nameLabel;
    private readonly Label _roleLabel;
    private readonly Label _avatarLabel;
    private readonly Button _logoutButton;

    private bool _historySelected;

    private string _brand = "CoffeeOrderingApp";
    private string _userName = "Anh Nam";
    private string _userRole = "Thu ngân";
    private string _initials = "AN";

    public TopNavBar()
    {
        Height = 76;
        BackColor = AppTheme.Colors.SurfacePaper;
        DoubleBuffered = true;

        var logoLabel = new Label
        {
            Text = "☕",
            Size = new Size(44, 44),
            BackColor = AppTheme.Colors.TealPrimary,
            ForeColor = AppTheme.Colors.SurfacePaper,
            Font = AppTheme.Typography.Emoji(16F),
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 0, 14, 0)
        };

        _brandLabel = new Label
        {
            Text = _brand,
            AutoSize = true,
            Font = AppTheme.Typography.SemiBold(14F),
            ForeColor = AppTheme.Colors.TealPrimary,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Anchor = AnchorStyles.Left,
            Margin = Padding.Empty
        };

        var brand = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            Anchor = AnchorStyles.Left,
            Margin = Padding.Empty,
            BackColor = Color.Transparent
        };
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        brand.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        brand.Controls.Add(logoLabel, 0, 0);
        brand.Controls.Add(_brandLabel, 1, 0);

        _tablesLabel = CreateTabLabel("▦  Sơ đồ bàn");
        _historyLabel = CreateTabLabel("▤  Lịch sử đơn");

        _tablesLabel.Click += (_, _) => TablesClicked?.Invoke(this, EventArgs.Empty);
        _historyLabel.Click += (_, _) => HistoryClicked?.Invoke(this, EventArgs.Empty);

        _tablesLabel.MouseEnter += (_, _) => SetNavHover(tables: true);
        _tablesLabel.MouseLeave += (_, _) => ApplyNavStyle();
        _historyLabel.MouseEnter += (_, _) => SetNavHover(tables: false);
        _historyLabel.MouseLeave += (_, _) => ApplyNavStyle();

        var nav = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(48, 0, 0, 0),
            Padding = Padding.Empty,
            BackColor = Color.Transparent
        };
        nav.Controls.Add(_tablesLabel);
        nav.Controls.Add(_historyLabel);

        _avatarLabel = new Label
        {
            Text = _initials,
            Size = new Size(42, 42),
            BackColor = AppTheme.Colors.TealLightBg,
            ForeColor = AppTheme.Colors.TealPrimary,
            Font = AppTheme.Typography.SemiBold(10F),
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 12, 0)
        };

        _nameLabel = new Label
        {
            Text = _userName,
            AutoSize = true,
            Font = AppTheme.Typography.SemiBold(10.5F),
            ForeColor = AppTheme.Colors.TextPrimary,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Anchor = AnchorStyles.Left
        };

        _roleLabel = new Label
        {
            Text = _userRole,
            AutoSize = true,
            Font = AppTheme.Typography.Regular(8F),
            ForeColor = AppTheme.Colors.TealPrimary,
            BackColor = AppTheme.Colors.RoleBadgeBackground,
            Padding = new Padding(8, 2, 8, 2),
            Margin = new Padding(0, 2, 0, 0),
            Anchor = AnchorStyles.Left
        };

        var userText = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 2,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 0, 16, 0),
            BackColor = Color.Transparent
        };
        userText.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        userText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        userText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        userText.Controls.Add(_nameLabel, 0, 0);
        userText.Controls.Add(_roleLabel, 0, 1);

        _logoutButton = new Button
        {
            Text = "Đăng xuất",
            Size = new Size(92, 36),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppTheme.Colors.SurfacePaper,
            ForeColor = AppTheme.Colors.RedAccent,
            Font = AppTheme.Typography.SemiBold(9.5F),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.None,
            Margin = Padding.Empty,
            TabStop = false,
            UseVisualStyleBackColor = false
        };
        _logoutButton.FlatAppearance.BorderSize = 1;
        _logoutButton.FlatAppearance.BorderColor = AppTheme.Colors.RedAccent;
        _logoutButton.Click += (_, _) => LogoutClicked?.Invoke(this, EventArgs.Empty);

        var userArea = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 3,
            RowCount = 1,
            Anchor = AnchorStyles.Right,
            Margin = Padding.Empty,
            BackColor = Color.Transparent
        };
        userArea.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        userArea.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        userArea.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        userArea.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        userArea.Controls.Add(_avatarLabel, 0, 0);
        userArea.Controls.Add(userText, 1, 0);
        userArea.Controls.Add(_logoutButton, 2, 0);

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = new Padding(28, 0, 16, 0),
            BackColor = Color.Transparent
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        content.Controls.Add(brand, 0, 0);
        content.Controls.Add(nav, 1, 0);
        content.Controls.Add(userArea, 2, 0);

        var bottomLine = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            BackColor = AppTheme.Colors.Border
        };

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Color.Transparent
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
        root.Controls.Add(content, 0, 0);
        root.Controls.Add(bottomLine, 0, 1);

        Controls.Add(root);

        ApplyNavStyle();
    }

    [DefaultValue("CoffeeOrderingApp")]
    public string BrandText
    {
        get => _brand;
        set { _brand = value; _brandLabel.Text = value; }
    }

    [DefaultValue("Anh Nam")]
    public string UserName
    {
        get => _userName;
        set { _userName = value; _nameLabel.Text = value; }
    }

    [DefaultValue("Thu ngân")]
    public string UserRole
    {
        get => _userRole;
        set { _userRole = value; _roleLabel.Text = value; }
    }

    [DefaultValue("AN")]
    public string UserInitials
    {
        get => _initials;
        set { _initials = value; _avatarLabel.Text = value; }
    }

    [DefaultValue(false)]
    public bool HistorySelected
    {
        get => _historySelected;
        set { _historySelected = value; ApplyNavStyle(); }
    }

    private Label CreateTabLabel(string text)
    {
        return new Label
        {
            Text = text,
            Size = new Size(144, 42),
            AutoSize = false,
            BackColor = AppTheme.Colors.SurfacePaper,
            ForeColor = AppTheme.Colors.TextMuted,
            Font = AppTheme.Typography.SemiBold(10.5F),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,
            UseMnemonic = false,
            Margin = new Padding(0, 0, 8, 0)
        };
    }

    private void SetNavHover(bool tables)
    {
        if (tables && _historySelected)
        {
            _tablesLabel.BackColor = AppTheme.Colors.CreamBg;
            _tablesLabel.ForeColor = AppTheme.Colors.TextPrimary;
        }
        else if (!tables && !_historySelected)
        {
            _historyLabel.BackColor = AppTheme.Colors.CreamBg;
            _historyLabel.ForeColor = AppTheme.Colors.TextPrimary;
        }
    }

    private void ApplyNavStyle()
    {
        _tablesLabel.BackColor = _historySelected
            ? AppTheme.Colors.SurfacePaper
            : AppTheme.Colors.TealLightBg;
        _tablesLabel.ForeColor = _historySelected
            ? AppTheme.Colors.TextMuted
            : AppTheme.Colors.TealPrimary;
        _historyLabel.BackColor = _historySelected
            ? AppTheme.Colors.TealLightBg
            : AppTheme.Colors.SurfacePaper;
        _historyLabel.ForeColor = _historySelected
            ? AppTheme.Colors.TealPrimary
            : AppTheme.Colors.TextMuted;
    }
   
}
