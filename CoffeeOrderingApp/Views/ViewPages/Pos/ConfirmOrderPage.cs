using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewInterfaces;
using static CoffeeOrderingApp.Utils.AppTheme.Colors;

namespace CoffeeOrderingApp.Views.POS;

public partial class ConfirmOrderPage : UserControl, IConfirmOrderView
{
    private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

    public event EventHandler? BackClicked;
    public event EventHandler? SaveAndSendClicked;
    public event EventHandler<CartItemDto>? ItemDeleteClicked;

    public ConfirmOrderPage()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        _btnBack.Click += (_, _) => BackClicked?.Invoke(this, EventArgs.Empty);
        _btnSaveAndSend.Click += (_, _) => SaveAndSendClicked?.Invoke(this, EventArgs.Empty);
    }

    public void SetOrderSummary(
        string tableName,
        int guestCount,
        string staffName,
        string timeText,
        int totalItemCount,
        decimal grandTotal)
    {
        _lblTableValue.Text = tableName;
        _lblGuestValue.Text = $"{guestCount} khách";
        _lblStaffValue.Text = staffName;
        _lblTimeValue.Text = timeText;
        _lblItemCount.Text = $"{totalItemCount} món";
        _lblTotalValue.Text = FormatMoney(grandTotal);
    }

    public void DisplayOrderItems(List<CartItemDto> items, string? note)
    {
        _flpItems.SuspendLayout();
        try
        {
            while (_flpItems.Controls.Count > 0)
            {
                _flpItems.Controls[0].Dispose();
            }

            int index = 1;
            int rowWidth = GetItemRowWidth();

            foreach (var item in items)
            {
                var currentItem = item;
                string subNote = !string.IsNullOrWhiteSpace(note)
                    ? note.Trim()
                    : (!string.IsNullOrWhiteSpace(item.Description) ? item.Description : "Không đường · Ít đá");

                var row = BuildOrderItemRow(
                    index++,
                    item.ProductName,
                    subNote,
                    item.Quantity,
                    FormatMoney(item.TotalPrice),
                    rowWidth,
                    () => ItemDeleteClicked?.Invoke(this, currentItem));

                _flpItems.Controls.Add(row);
            }

            if (items.Count == 0)
            {
                _flpItems.Controls.Add(new Label
                {
                    Text = "Chưa có món nào trong đơn.",
                    Font = AppTheme.Typography.Regular(10F),
                    ForeColor = TextMuted,
                    BackColor = SurfacePaper,
                    AutoSize = true,
                    Margin = new Padding(4, 24, 0, 0)
                });
            }
        }
        finally
        {
            _flpItems.ResumeLayout(true);
        }
    }

    public void ShowMessage(string message, bool isError = false)
    {
        MessageBox.Show(
            this,
            message,
            isError ? "Thông báo lỗi" : "Thông báo",
            MessageBoxButtons.OK,
            isError ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
    }

    private static string FormatMoney(decimal value) =>
        $"{value.ToString("N0", ViCulture)}đ";
}
