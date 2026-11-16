using System.Reflection;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.ViewPages.Auth;

public abstract class AuthPageBase : Form
{
    protected readonly Panel ContentPanel;

    protected AuthPageBase()
    {
        WindowState = FormWindowState.Maximized;
        FormBorderStyle = FormBorderStyle.None;
        BackColor = AppTheme.Colors.Surface;
        Font = AppTheme.Typography.Regular(10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = AppTheme.Colors.Surface
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Controls.Add(layout);

        var brandPicture = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            Image = LoadBrandImage()
        };

        layout.Controls.Add(brandPicture, 0, 0);

        ContentPanel = new Panel
        {
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = AppTheme.Colors.Surface
        };

        var rightWrapper = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = AppTheme.Colors.Surface
        };

        rightWrapper.Controls.Add(ContentPanel);
        layout.Controls.Add(rightWrapper, 1, 0);

        CenterContent();

        rightWrapper.Resize += (_, _) => CenterContent();
    }

    private Image LoadBrandImage()
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(
            "CoffeeOrderingApp.Resource.brandPicture.png");

        if (stream == null)
            throw new FileNotFoundException(
                "Không tìm thấy tài nguyên CoffeeOrderingApp.Resource.brandPicture.png");

        return Image.FromStream(stream);
    }

    protected void CenterContent()
    {
        var right = ContentPanel.Parent;
        if (right == null) return;

        int left = Math.Max(0, (right.ClientSize.Width - ContentPanel.Width) / 2);
        int top = Math.Max(0, (right.ClientSize.Height - ContentPanel.Height) / 2);
        ContentPanel.Location = new Point(left, top);
    }

    public void ShowMessage(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK,
            MessageBoxIcon.Information);

    public void ShowErrorMessage(string message) =>
        MessageBox.Show(this, message, "Thông báo lỗi", MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

    public void ShowSuccessMessage(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK,
            MessageBoxIcon.Information);
}
