using CoffeeOrderingApp.Models;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

public partial class OpenTablePage : Form, IOpenTableView
{
    public event EventHandler? BackClicked;
    public event EventHandler? ConfirmClicked;
    public event EventHandler<int>? GuestCountChanged;

    public string TableId { get; private set; } = "";

    public int GuestCount =>
        int.TryParse(lblGuestCount.Text, out int count)
            ? count : 1;

    public string Note => txtNote.Text;

    public OpenTablePage()
    {
        InitializeComponent();

        btnBack.Click += (s, e) =>
            BackClicked?.Invoke(this, EventArgs.Empty);

        btnMinus.Click += (s, e) =>
            GuestCountChanged?.Invoke(this, GuestCount - 1);

        btnPlus.Click += (s, e) =>
            GuestCountChanged?.Invoke(this, GuestCount + 1);

        btnConfirm.Click += (s, e) =>
            ConfirmClicked?.Invoke(this, EventArgs.Empty);
    }

    public void SetTable(TableModel table)
    {
        TableId = table.Id;
        lblTableName.Text = $"Bàn {table.Id}";
    }

    public void SetGuestCount(int count)
    {
        lblGuestCount.Text = count.ToString();
    }

    public void ShowMessage(string message)
    {
        MessageBox.Show(this, message);
    }
}