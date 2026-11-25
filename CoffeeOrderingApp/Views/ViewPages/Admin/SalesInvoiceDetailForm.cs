namespace CoffeeOrderingApp.Views.Admin;

public partial class SalesInvoiceDetailForm : Form
{
    public SalesInvoiceDetailForm()
    {
        InitializeComponent();
    }

    public SalesInvoiceDetailForm(string title, string text) : this()
    {
        Text = "Chi tiết " + title;
        detailText.Text = text.ReplaceLineEndings(Environment.NewLine);
        detailText.SelectionStart = 0;
        detailText.SelectionLength = 0;
    }
}
