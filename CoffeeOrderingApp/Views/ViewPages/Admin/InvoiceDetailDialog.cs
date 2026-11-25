using System.Globalization;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Views.Admin;

public enum InvoiceDialogAction { None, MarkPaid, CancelOrder }

public sealed class InvoiceDetailDialog : Form
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    public InvoiceDialogAction SelectedAction { get; private set; } = InvoiceDialogAction.None;

    public InvoiceDetailDialog(AdminInvoiceRowDto invoice)
    {
        Text = $"Hóa đơn {invoice.Code}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(560, 440);
        BackColor = Color.White;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22, 18, 22, 18),
            ColumnCount = 1,
            RowCount = 4
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

        // 1. Header
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            ColumnCount = 2,
            RowCount = 2
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        header.Controls.Add(new Label
        {
            Text = $"{invoice.Code} · {invoice.TablesOrType}",
            Dock = DockStyle.Fill,
            Font = AppTheme.Typography.SemiBoldFace(13F),
            ForeColor = AppTheme.Colors.TealPrimary
        }, 0, 0);

        header.Controls.Add(new Label
        {
            Text = invoice.StatusText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopRight,
            Font = AppTheme.Typography.SemiBoldFace(10F),
            ForeColor = invoice.Status switch
            {
                AppEnum.OrderStatus.Paid => AppTheme.Colors.Success,
                AppEnum.OrderStatus.Cancelled => AppTheme.Colors.RedAccent,
                _ => Color.FromArgb(180, 110, 20)
            }
        }, 1, 0);

        header.Controls.Add(new Label
        {
            Text = $"{invoice.CreatedAt:dd/MM/yyyy HH:mm} · KH: {invoice.CustomerName}",
            Dock = DockStyle.Fill,
            ForeColor = AppTheme.Colors.TextMuted,
            Font = AppTheme.Typography.Regular(9F)
        }, 0, 1);
        header.SetColumnSpan(header.GetControlFromPosition(0, 1)!, 2);

        // 2. Clean 3-column items table
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 38,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            GridColor = Color.FromArgb(237, 240, 238)
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(246, 248, 247);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Colors.TextSecondary;
        grid.ColumnHeadersDefaultCellStyle.Font = AppTheme.Typography.SemiBoldFace(9F);
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.DefaultCellStyle.SelectionBackColor = AppTheme.Colors.TealLightBg;
        grid.DefaultCellStyle.SelectionForeColor = AppTheme.Colors.TextPrimary;
        grid.RowTemplate.Height = 40;

        var centerAlign = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        var moneyAlign = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            ForeColor = AppTheme.Colors.TealPrimary,
            Font = AppTheme.Typography.SemiBoldFace(9.5F)
        };

        grid.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Món đã gọi", FillWeight = 60F },
            new DataGridViewTextBoxColumn { HeaderText = "SL", FillWeight = 14F, DefaultCellStyle = centerAlign },
            new DataGridViewTextBoxColumn { HeaderText = "Thành tiền", FillWeight = 26F, DefaultCellStyle = moneyAlign });

        foreach (var item in invoice.Items)
        {
            string display = item.ProductName;
            if (!string.IsNullOrEmpty(item.SizeName))
                display += $" ({item.SizeName})";
            if (!string.IsNullOrEmpty(item.ToppingsSummary) && item.ToppingsSummary != "—")
                display += $" + {item.ToppingsSummary}";

            grid.Rows.Add(display, item.Quantity.ToString("N0", Vietnamese), Money(item.LineTotal));
        }

        // 3. Total line
        string discountPart = invoice.DiscountAmount > 0
            ? $" (Đã giảm {Money(invoice.DiscountAmount)})"
            : string.Empty;
        var totalLabel = new Label
        {
            Text = $"Tổng cộng: {Money(invoice.TotalPrice)}{discountPart}",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Font = AppTheme.Typography.SemiBoldFace(12.5F),
            ForeColor = AppTheme.Colors.TealPrimary
        };

        // 4. Footer buttons
        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 6, 0, 0)
        };

        var closeBtn = new Button
        {
            Text = "Đóng",
            Size = new Size(88, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            DialogResult = DialogResult.Cancel,
            Cursor = Cursors.Hand
        };
        closeBtn.FlatAppearance.BorderColor = AppTheme.Colors.Border;
        footer.Controls.Add(closeBtn);

        if (invoice.Status == AppEnum.OrderStatus.Unpaid)
        {
            var paidBtn = new Button
            {
                Text = "Xác nhận thanh toán",
                Size = new Size(164, 34),
                Margin = new Padding(0, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Colors.TealPrimary,
                ForeColor = Color.White,
                Font = AppTheme.Typography.SemiBoldFace(9.5F),
                Cursor = Cursors.Hand
            };
            paidBtn.FlatAppearance.BorderSize = 0;
            paidBtn.Click += (_, _) =>
            {
                SelectedAction = InvoiceDialogAction.MarkPaid;
                DialogResult = DialogResult.OK;
                Close();
            };

            var cancelOrderBtn = new Button
            {
                Text = "Hủy đơn",
                Size = new Size(92, 34),
                Margin = new Padding(0, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Colors.RedAccentSoft,
                ForeColor = AppTheme.Colors.RedAccent,
                Font = AppTheme.Typography.SemiBoldFace(9.5F),
                Cursor = Cursors.Hand
            };
            cancelOrderBtn.FlatAppearance.BorderSize = 0;
            cancelOrderBtn.Click += (_, _) =>
            {
                SelectedAction = InvoiceDialogAction.CancelOrder;
                DialogResult = DialogResult.OK;
                Close();
            };

            footer.Controls.Add(paidBtn);
            footer.Controls.Add(cancelOrderBtn);
        }

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(grid, 0, 1);
        root.Controls.Add(totalLabel, 0, 2);
        root.Controls.Add(footer, 0, 3);
        Controls.Add(root);

        CancelButton = closeBtn;
    }

    private static string Money(decimal value) => value.ToString("N0", Vietnamese) + "đ";
}
