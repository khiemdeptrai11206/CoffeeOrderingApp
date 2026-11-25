using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class StockAlertsPage : UserControl, IStockAlertsView
{
    private bool _activated, _viewClosed;

    public event EventHandler? LoadRequested;
    public event EventHandler<RestockItemRequestDto>? QuickRestockRequested;
    public event EventHandler? ViewClosed;

    public StockAlertsPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        refreshButton.Click += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
        alertsGrid.CellFormatting += AlertsGrid_CellFormatting;
        alertsGrid.CellContentClick += AlertsGrid_CellContentClick;
        Disposed += NotifyViewClosed;
    }

    public void EnsureLoaded()
    {
        if (IsDisposed || DesignMode) return;
        if (!_activated)
        {
            _activated = true;
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Reload()
    {
        if (IsDisposed || DesignMode) return;
        _activated = true;
        LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    public void ShowAlerts(IReadOnlyList<StockAlertItemDto> items)
    {
        alertsGrid.Rows.Clear();
        if (items.Count == 0)
        {
            subtitleLabel.Text = "Tất cả sản phẩm và topping hiện đều đủ tồn kho";
            subtitleLabel.ForeColor = AppTheme.Colors.Success;
            alertsGrid.Visible = false;
            emptyStateLabel.Visible = true;
            return;
        }

        int outCount = items.Count(i => i.CurrentStock <= 0);
        subtitleLabel.Text = outCount > 0
            ? $"Có {items.Count} mặt hàng dưới định mức ({outCount} mặt hàng đã hết)"
            : $"Có {items.Count} mặt hàng sắp hết cần nhập thêm";
        subtitleLabel.ForeColor = AppTheme.Colors.RedAccent;

        emptyStateLabel.Visible = false;
        alertsGrid.Visible = true;

        foreach (var item in items)
        {
            int idx = alertsGrid.Rows.Add(
                $"{item.Name} ({item.Unit})",
                item.CurrentStock.ToString("N0"),
                item.MinimumStock.ToString("N0"),
                item.StatusText,
                "+ Nhập thêm");
            alertsGrid.Rows[idx].Tag = item;
        }
        alertsGrid.ClearSelection();
    }

    public void ShowErrorMessage(string message) => MessageBox.Show(
        FindForm() ?? (IWin32Window)this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void AlertsGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= alertsGrid.Rows.Count) return;
        if (alertsGrid.Rows[e.RowIndex].Tag is not StockAlertItemDto item) return;

        if (e.ColumnIndex == statusColumn.Index)
        {
            e.CellStyle.ForeColor = item.CurrentStock <= 0
                ? AppTheme.Colors.RedAccent
                : Color.FromArgb(180, 110, 20);
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            e.CellStyle.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        }
        else if (e.ColumnIndex == stockColumn.Index && item.CurrentStock <= 0)
        {
            e.CellStyle.ForeColor = AppTheme.Colors.RedAccent;
            e.CellStyle.SelectionForeColor = AppTheme.Colors.RedAccent;
            e.CellStyle.Font = AppTheme.Typography.SemiBoldFace(10F);
        }
    }

    private void AlertsGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= alertsGrid.Rows.Count) return;
        if (e.ColumnIndex != restockColumn.Index) return;
        if (alertsGrid.Rows[e.RowIndex].Tag is not StockAlertItemDto item) return;

        int? qty = PromptQuantity(item);
        if (qty is int added && added > 0)
        {
            QuickRestockRequested?.Invoke(this, new RestockItemRequestDto(item.EntityId, item.IsTopping, added));
        }
    }

    private int? PromptQuantity(StockAlertItemDto item)
    {
        using var dialog = new Form
        {
            Text = "Nhập thêm hàng",
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(340, 156),
            BackColor = Color.White,
            Font = AppTheme.Typography.Regular(10F)
        };

        var label = new Label
        {
            Text = $"Số lượng nhập thêm cho {item.Name} ({item.Unit}):",
            Location = new Point(20, 18),
            Size = new Size(300, 24),
            AutoEllipsis = true
        };

        var input = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 100_000,
            Value = Math.Max(1, item.ReorderQuantity),
            ThousandsSeparator = true,
            Location = new Point(20, 48),
            Size = new Size(300, 30)
        };

        var saveBtn = new Button
        {
            Text = "Lưu",
            Size = new Size(92, 34),
            Location = new Point(228, 98),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppTheme.Colors.TealPrimary,
            ForeColor = Color.White,
            DialogResult = DialogResult.OK,
            Cursor = Cursors.Hand
        };
        saveBtn.FlatAppearance.BorderSize = 0;

        var cancelBtn = new Button
        {
            Text = "Hủy",
            Size = new Size(84, 34),
            Location = new Point(136, 98),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            DialogResult = DialogResult.Cancel,
            Cursor = Cursors.Hand
        };
        cancelBtn.FlatAppearance.BorderColor = AppTheme.Colors.Border;

        dialog.Controls.AddRange(new Control[] { label, input, saveBtn, cancelBtn });
        dialog.AcceptButton = saveBtn;
        dialog.CancelButton = cancelBtn;
        dialog.Shown += (_, _) => { input.Focus(); input.Select(0, input.Text.Length); };

        return dialog.ShowDialog(FindForm() ?? (IWin32Window)this) == DialogResult.OK
            ? (int)input.Value
            : null;
    }

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }
}
