using System.Windows.Forms;

namespace CoffeeOrderingApp.Views.POS;

public partial class MyOrdersPage : Form
{
    public MyOrdersPage()
    {
        InitializeComponent();
        _topBar.TablesClicked += (_, _) => Close();
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != Keys.Escape)
            return base.ProcessCmdKey(ref msg, keyData);

        Close();
        return true;
    }
    
    public static void ShowFrom(Form owner, TopNavBar? source = null)
    {
        using var page = new MyOrdersPage();

        if (source is not null)
        {
            page._topBar.BrandText = source.BrandText;
            page._topBar.UserName = source.UserName;
            page._topBar.UserRole = source.UserRole;
            page._topBar.UserInitials = source.UserInitials;
        }

        page.ShowDialog(owner);
    }
}