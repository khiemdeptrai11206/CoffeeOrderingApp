using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Component;

public class AppBrandPanel : UserControl
{
    private const int ContentLeft = 45;
    private const int CoffeeGap = 24;

    public AppBrandPanel()
    {
        Dock = DockStyle.Fill;

        BackColor = AppTheme.Colors.Background;

        // Thứ tự thêm control quyết định cách Dock chia chỗ:
        // Fill trước, Bottom sau, Top sau cùng.
        CreateBrandContent();
        CreateBrandFooter();
        CreateBrandHeader();
    }

    private void CreateBrandHeader()
    {
        int textLeft =
            ContentLeft + AppTheme.Sizes.LogoSize + 16;

        Panel header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 110
        };
        Controls.Add(header);

        Label logo = new Label
        {
            Text = "☕",
            Font = new Font("Segoe UI Emoji", 25),
            ForeColor = AppTheme.Colors.Surface,
            BackColor = AppTheme.Colors.Primary,
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(
                AppTheme.Sizes.LogoSize,
                AppTheme.Sizes.LogoSize),
            Location = new Point(ContentLeft, 28)
        };
        Label name = new Label
        {
            Text = "CoffeeOrderingApp",
            Font = AppTheme.Typography.SemiBold(15),
            ForeColor = AppTheme.Colors.Primary,
            AutoSize = true,
            Location = new Point(textLeft, 28)
        };
        Label subtitle = new Label
        {
            Text = "CAFE MANAGEMENT",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true
        };

        header.Controls.Add(logo);
        header.Controls.Add(name);

        subtitle.Location = new Point(textLeft, name.Bottom + 2);

        header.Controls.Add(subtitle);
    }

    private void CreateBrandContent()
    {
        Panel content = new Panel
        {
            Dock = DockStyle.Fill
        };

        Controls.Add(content);

        Label eyebrow = new Label
        {
            Text = "PHẦN MỀM QUẢN LÝ QUÁN",
            Font = AppTheme.Typography.SemiBold(9),
            ForeColor = AppTheme.Colors.Primary,
            AutoSize = true,
            Location = new Point(ContentLeft, 44)
        };

        Label slogan = new Label
        {
            Text = "Mỗi đơn hàng,\nmột trải nghiệm trọn vẹn.",
            Font = AppTheme.Typography.SemiBold(18),
            ForeColor = AppTheme.Colors.PrimaryDark,
            Size = new Size(400, 90)
        };

        Label description = new Label
        {
            Text = "Nhanh hơn tại quầy. Dễ dàng cho nhân viên.\n" +
                   "Chính xác trong từng đơn hàng.",
            Font = AppTheme.Typography.Regular(10),
            ForeColor = AppTheme.Colors.TextSecondary,
            Size = new Size(400, 55)
        };

        Label coffee = new Label
        {
            Text = "☕",
            Font = new Font("Segoe UI Emoji", 68),
            ForeColor = AppTheme.Colors.Primary,
            AutoSize = true
        };

        content.Controls.Add(eyebrow);
        content.Controls.Add(slogan);
        content.Controls.Add(description);
        content.Controls.Add(coffee);

        void LayoutBrandContent(object? sender, System.EventArgs e)
        {
            int groupHeight =
                eyebrow.Height + 12 +
                slogan.Height + 16 +
                description.Height + CoffeeGap +
                coffee.Height;

            int groupTop = Math.Max(
                24,
                (content.ClientSize.Height - groupHeight) / 2
            );

            eyebrow.Location = new Point(ContentLeft, groupTop);

            slogan.Location = new Point(
                ContentLeft,
                eyebrow.Bottom + 12
            );

            description.Location = new Point(
                ContentLeft,
                slogan.Bottom + 16
            );

            coffee.Location = new Point(
                ContentLeft + slogan.Width - coffee.Width,
                description.Bottom + CoffeeGap
            );
        }

        content.Resize += LayoutBrandContent;
        LayoutBrandContent(null, System.EventArgs.Empty);
    }

    private void CreateBrandFooter()
    {
        Label footer = new Label
        {
            Text = "CoffeeOrderingApp · Phiên bản 1.0",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            Dock = DockStyle.Bottom,
            Height = 48,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(ContentLeft, 0, 0, 0)
        };

        Controls.Add(footer);
    }
}
