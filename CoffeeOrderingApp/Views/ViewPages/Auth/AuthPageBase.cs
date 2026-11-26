using System.Reflection;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.ViewPages.Auth;

public abstract class AuthPageBase : Form
{
    protected readonly Panel ContentPanel;
    protected readonly Panel RightWrapper;
    private AuthPageBase? _embeddedChildPage;

    public event EventHandler? BackToHostRequested;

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

        RightWrapper = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = AppTheme.Colors.Surface
        };

        RightWrapper.Controls.Add(ContentPanel);
        layout.Controls.Add(RightWrapper, 1, 0);

        CenterContent();

        RightWrapper.Resize += (_, _) =>
        {
            CenterContent();
            _embeddedChildPage?.CenterContent();
        };
    }

    public Panel GetContentPanel() => ContentPanel;

    protected void RequestBackToHost()
    {
        if (BackToHostRequested != null)
        {
            BackToHostRequested.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Close();
        }
    }

    protected void ShowChildInRightPanel(AuthPageBase childPage)
    {
        CloseEmbeddedChild();

        _embeddedChildPage = childPage;
        childPage.BackToHostRequested += (_, _) => CloseEmbeddedChild();

        RightWrapper.SuspendLayout();
        ContentPanel.Visible = false;

        var childContent = childPage.GetContentPanel();
        childContent.Parent?.Controls.Remove(childContent);
        RightWrapper.Controls.Add(childContent);
        childPage.CenterContent();

        if (childPage.AcceptButton != null)
        {
            AcceptButton = childPage.AcceptButton;
        }

        var parentForm = ContentPanel.FindForm();
        if (parentForm != null && childPage.AcceptButton != null)
        {
            parentForm.AcceptButton = childPage.AcceptButton;
        }

        RightWrapper.ResumeLayout(true);
    }

    protected void CloseEmbeddedChild()
    {
        if (_embeddedChildPage == null) return;

        var oldChild = _embeddedChildPage;
        _embeddedChildPage = null;

        RightWrapper.SuspendLayout();
        var childContent = oldChild.GetContentPanel();
        if (RightWrapper.Controls.Contains(childContent))
        {
            RightWrapper.Controls.Remove(childContent);
        }

        ContentPanel.Visible = true;
        CenterContent();
        RightWrapper.ResumeLayout(true);

        oldChild.Dispose();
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

    public void CenterContent()
    {
        var right = ContentPanel.Parent;
        if (right == null) return;

        int left = Math.Max(0, (right.ClientSize.Width - ContentPanel.Width) / 2);
        int top = Math.Max(0, (right.ClientSize.Height - ContentPanel.Height) / 2);
        ContentPanel.Location = new Point(left, top);
    }

    protected int AddCenteredPromptLink(int y, string promptText, string linkText, EventHandler onClick)
    {
        var promptLabel = new Label
        {
            Text = promptText,
            Font = AppTheme.Typography.Regular(9.5F),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true
        };

        var actionLink = new LinkLabel
        {
            Text = linkText,
            Font = AppTheme.Typography.SemiBold(9.5F),
            LinkColor = AppTheme.Colors.Primary,
            ActiveLinkColor = AppTheme.Colors.PrimaryDark,
            LinkBehavior = LinkBehavior.HoverUnderline,
            Cursor = Cursors.Hand,
            AutoSize = true
        };
        actionLink.Click += onClick;

        ContentPanel.Controls.Add(promptLabel);
        ContentPanel.Controls.Add(actionLink);

        int rowWidth = promptLabel.Width + 6 + actionLink.Width;
        int targetWidth = Math.Max(ContentPanel.Width, AppTheme.Sizes.ContentWidth);
        int startX = Math.Max(0, (targetWidth - rowWidth) / 2);
        promptLabel.Location = new Point(startX, y);
        actionLink.Location = new Point(
            promptLabel.Right + 6,
            y + (promptLabel.Height - actionLink.Height) / 2);

        return Math.Max(promptLabel.Bottom, actionLink.Bottom);
    }

    private Form GetOwnerForm()
    {
        var activeForm = ContentPanel.FindForm() ?? FindForm() ?? this;
        return activeForm;
    }

    public void ShowMessage(string message) =>
        MessageBox.Show(GetOwnerForm(), message, "Thông báo", MessageBoxButtons.OK,
            MessageBoxIcon.Information);

    public void ShowErrorMessage(string message) =>
        MessageBox.Show(GetOwnerForm(), message, "Thông báo lỗi", MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

    public void ShowSuccessMessage(string message) =>
        MessageBox.Show(GetOwnerForm(), message, "Thông báo", MessageBoxButtons.OK,
            MessageBoxIcon.Information);
}
