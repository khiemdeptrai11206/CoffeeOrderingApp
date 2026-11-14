using System;
using System.Windows.Forms;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

/// <summary>
/// Trang mở bàn - UserControl được host trong MainLayoutForm.contentPanel
/// </summary>
public partial class OpenTablePage : UserControl, IOpenTableView
{
    private int _tableId;

    public event EventHandler? BackClicked;
    public event EventHandler? ConfirmClicked;
    public event EventHandler<int>? GuestCountChanged;

    public int TableId => _tableId;
    public int GuestCount => int.TryParse(_lblGuestCount.Text, out int count) ? count : 1;
    public string Note => _txtNote.Text;

    public OpenTablePage()
    {
        InitializeComponent();
        WireEvents();
    }

    public OpenTablePage(TableDto table) : this()
    {
        SetTable(table);
    }

    public void SetTable(TableDto table)
    {
        _tableId = table.Id;
        _lblTableName.Text = $"Bàn {table.Name}";
        _lblSub.Text = $"Bàn {table.Name} · Mời anh/chị chọn số người";
        SetGuestCount(table.GuestCount > 0 ? table.GuestCount : 2);
    }

    public void SetGuestCount(int count)
    {
        _lblGuestCount.Text = Math.Max(1, count).ToString();
    }

    public void ShowMessage(string message)
    {
        MessageBox.Show(this, message, "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void WireEvents()
    {
        _btnBack.Click += OnBackClicked;
        _btnConfirm.Click += (_, _) => ConfirmClicked?.Invoke(this, EventArgs.Empty);
        _btnMinus.Click += (_, _) => GuestCountChanged?.Invoke(this, GuestCount - 1);
        _btnPlus.Click += (_, _) => GuestCountChanged?.Invoke(this, GuestCount + 1);
    }

    private void OnBackClicked(object? sender, EventArgs e)
    {
        BackClicked?.Invoke(this, EventArgs.Empty);
    }
}
