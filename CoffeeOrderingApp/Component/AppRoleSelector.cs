using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Component;

public class AppRoleSelector : UserControl
{
    private String[] roles =
    {
        "Khách hàng",
        "Nhân viên",
        "Quản lý"
    };

    private FlowLayoutPanel _container;

    public string SelectedRole { get; private set; } = "Khách hàng";

    public event Action<String> RoleChanged;

    public AppRoleSelector()
    {
        Size = new Size(
            AppTheme.Sizes.ContentWidth, 
            44);

        BackColor = AppTheme.Colors.Background;

        _container = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            Padding = new Padding(3),
            BackColor = AppTheme.Colors.Background,
        };
        
        Controls.Add(_container);

        int buttonWidth =
            (Width - _container.Padding.Horizontal) / roles.Length;

        foreach (string role in roles)
        {
            Button button = new Button
            {
                Text = role,
                Size = new Size(buttonWidth, 36),
                Font = AppTheme.Typography.SemiBold(
                    AppTheme.Typography.Small),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0)
            };
            button.FlatAppearance.BorderSize = 0;

            button.Click += (s, e) =>
            {
                SelectedRole = role;
                UpdateStyle();
                RoleChanged?.Invoke(role);
            };
            
            _container.Controls.Add(button);
        }
        
        UpdateStyle();
    }
    private void UpdateStyle()
    {
        foreach (Control control in _container.Controls)
        {
            if (control is Button button)
            {
                bool selected = button.Text == SelectedRole;

                button.BackColor = selected ? AppTheme.Colors.Surface : AppTheme.Colors.Background;

                button.ForeColor = selected ? AppTheme.Colors.Primary : AppTheme.Colors.TextSecondary;
            }
        }
    }
}
