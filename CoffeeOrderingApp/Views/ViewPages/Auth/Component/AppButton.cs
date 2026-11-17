using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Component;

public enum AppButtonType
{
    Primary,
    Secondary,
    Danger
}

public class AppButton : Button
{
    public AppButton(String text, AppButtonType type = AppButtonType.Primary)
    {
        this.Text = text;

        Size = new Size(
            AppTheme.Sizes.ContentWidth,
            AppTheme.Sizes.ButtonHeight
        );
        Font = AppTheme.Typography.SemiBold(
            AppTheme.Typography.Medium
        );
        
        Cursor = Cursors.Hand;
        
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;

        ApplyStyle(type);
    }

    private void ApplyStyle(AppButtonType type)
    {
        switch (type)
        {
            case AppButtonType.Primary:
                BackColor = AppTheme.Colors.Primary;
                ForeColor = AppTheme.Colors.Surface;
                break;
            
            case AppButtonType.Secondary:
                BackColor = AppTheme.Colors.PrimaryLight;
                ForeColor = AppTheme.Colors.Primary;
                break;
            
            case AppButtonType.Danger:
                BackColor = AppTheme.Colors.Danger;
                ForeColor = AppTheme.Colors.Surface;
                break;
        }
    }
}