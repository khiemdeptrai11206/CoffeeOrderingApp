using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Component;

public class AppRoleSelector : UserControl
{
    private readonly string[] _roles =
    {
        "Khách hàng",
        "Nhân viên",
        "Quản lý"
    };

    private readonly TableLayoutPanel _table;
    private readonly List<Button> _buttons = new();

    public string SelectedRole { get; private set; } = "Khách hàng";

    public void SelectRole(string role)
    {
        if (SelectedRole != role && _roles.Contains(role))
        {
            SelectedRole = role;
            UpdateStyle();
            RoleChanged?.Invoke(role);
        }
    }

    public event Action<string>? RoleChanged;

    public AppRoleSelector()
    {
        Size = new Size(
            AppTheme.Sizes.ContentWidth,
            AppTheme.Sizes.RoleSelectorHeight
        );
        BackColor = AppTheme.Colors.Background;

        _table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(4),
            Margin = Padding.Empty,
            BackColor = AppTheme.Colors.Background
        };

        // Chia đều chính xác 3 cột
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334f));
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));

        Controls.Add(_table);

        for (int i = 0; i < _roles.Length; i++)
        {
            string role = _roles[i];
            Button button = new Button
            {
                Text = role,
                Dock = DockStyle.Fill,
                Font = AppTheme.Typography.SemiBold(AppTheme.Typography.Small),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(1, 0, 1, 0)
            };
            button.FlatAppearance.BorderSize = 0;

            button.Click += (s, e) =>
            {
                if (SelectedRole != role)
                {
                    SelectedRole = role;
                    UpdateStyle();
                    RoleChanged?.Invoke(role);
                }
            };

            button.MouseEnter += (s, e) =>
            {
                if (button.Text != SelectedRole)
                {
                    button.BackColor = AppTheme.Colors.PrimaryLight;
                    button.ForeColor = AppTheme.Colors.PrimaryDark;
                }
            };

            button.MouseLeave += (s, e) =>
            {
                if (button.Text != SelectedRole)
                {
                    button.BackColor = AppTheme.Colors.Background;
                    button.ForeColor = AppTheme.Colors.TextSecondary;
                }
            };

            _buttons.Add(button);
            _table.Controls.Add(button, i, 0);
        }

        // Viền tinh tế cho khối chọn vai trò
        Paint += (s, e) =>
        {
            using var pen = new Pen(AppTheme.Colors.Border, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        };

        UpdateStyle();
    }

    private void UpdateStyle()
    {
        foreach (Button button in _buttons)
        {
            bool selected = button.Text == SelectedRole;
            if (selected)
            {
                // Tab được chọn nổi bật rõ ràng với màu Primary và chữ trắng đậm
                button.BackColor = AppTheme.Colors.Primary;
                button.ForeColor = Color.White;
                button.Font = AppTheme.Typography.SemiBold(9.5f);
            }
            else
            {
                button.BackColor = AppTheme.Colors.Background;
                button.ForeColor = AppTheme.Colors.TextSecondary;
                button.Font = AppTheme.Typography.Regular(9.5f);
            }
        }
    }
}
