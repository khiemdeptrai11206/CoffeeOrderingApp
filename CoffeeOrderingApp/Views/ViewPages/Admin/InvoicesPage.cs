using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Views.Admin;

public partial class InvoicesPage : UserControl, IInvoicesView
{
    private IReadOnlyList<AdminInvoiceRowDto> _allInvoices = Array.Empty<AdminInvoiceRowDto>();
    private bool _activated, _loading, _viewClosed;

    public event EventHandler? LoadRequested;
    public event EventHandler<(int OrderId, AppEnum.PaymentMethod Method)>? MarkPaidRequested;
    public event EventHandler<int>? CancelOrderRequested;
    public event EventHandler? ViewClosed;

    public InvoicesPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        refreshButton.Click += (_, _) =>
        {
            if (!_loading) LoadRequested?.Invoke(this, EventArgs.Empty);
        };
        searchTextBox.TextChanged += (_, _) => ApplyClientFilters();
        statusComboBox.SelectedIndexChanged += (_, _) => ApplyClientFilters();

        invoicesGrid.CellFormatting += InvoicesGrid_CellFormatting;
        invoicesGrid.CellContentClick += InvoicesGrid_CellContentClick;
        invoicesGrid.CellDoubleClick += InvoicesGrid_CellDoubleClick;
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
        if (IsDisposed || DesignMode || _loading) return;
        _activated = true;
        LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    public void ShowLoading()
    {
        _loading = true;
        refreshButton.Enabled = false;
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Text = "Đang tải danh sách hóa đơn…";
    }

    public void ShowInvoices(AdminInvoicesDto data)
    {
        _allInvoices = data.Invoices;
        _loading = false;
        refreshButton.Enabled = true;
        ApplyClientFilters();
    }

    public void ShowLoadError(string message)
    {
        _allInvoices = Array.Empty<AdminInvoiceRowDto>();
        invoicesGrid.Rows.Clear();
        _loading = false;
        refreshButton.Enabled = true;
        subtitleLabel.ForeColor = AppTheme.Colors.RedAccent;
        subtitleLabel.Text = message;
    }

    public void ShowFeedbackMessage(string message, bool isError = false)
    {
        if (isError)
        {
            MessageBox.Show(FindForm() ?? (IWin32Window)this, message, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            subtitleLabel.ForeColor = AppTheme.Colors.Success;
            subtitleLabel.Text = message;
        }
    }

    private void ApplyClientFilters()
    {
        if (_loading) return;
        string keyword = searchTextBox.Text.Trim();
        int statusIndex = statusComboBox.SelectedIndex;

        var filtered = _allInvoices.Where(inv =>
        {
            bool matchStatus = statusIndex switch
            {
                1 => inv.Status == AppEnum.OrderStatus.Unpaid,
                2 => inv.Status == AppEnum.OrderStatus.Paid,
                3 => inv.Status == AppEnum.OrderStatus.Cancelled,
                _ => true
            };
            if (!matchStatus) return false;

            if (keyword.Length == 0) return true;
            return inv.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || inv.TablesOrType.Contains(keyword, StringComparison.CurrentCultureIgnoreCase);
        }).ToList();

        invoicesGrid.Rows.Clear();
        foreach (var inv in filtered)
        {
            int rowIdx = invoicesGrid.Rows.Add(
                inv.Code,
                inv.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                inv.TablesOrType,
                inv.TotalPrice,
                inv.StatusText,
                "Xem");
            invoicesGrid.Rows[rowIdx].Tag = inv;
        }
        invoicesGrid.ClearSelection();

        int unpaidCount = _allInvoices.Count(i => i.Status == AppEnum.OrderStatus.Unpaid);
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Text = unpaidCount > 0
            ? $"Hiển thị {filtered.Count}/{_allInvoices.Count} hóa đơn · {unpaidCount} đơn chưa thanh toán"
            : $"Hiển thị {filtered.Count}/{_allInvoices.Count} hóa đơn";
    }

    private void InvoicesGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= invoicesGrid.Rows.Count) return;
        if (e.ColumnIndex != statusColumn.Index) return;
        if (invoicesGrid.Rows[e.RowIndex].Tag is not AdminInvoiceRowDto inv) return;

        e.CellStyle.ForeColor = inv.Status switch
        {
            AppEnum.OrderStatus.Paid => AppTheme.Colors.Success,
            AppEnum.OrderStatus.Cancelled => AppTheme.Colors.RedAccent,
            _ => Color.FromArgb(180, 110, 20)
        };
        e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
        e.CellStyle.Font = AppTheme.Typography.SemiBoldFace(9.5F);
    }

    private void InvoicesGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_loading || e.RowIndex < 0 || e.RowIndex >= invoicesGrid.Rows.Count) return;
        if (e.ColumnIndex != detailColumn.Index) return;
        if (invoicesGrid.Rows[e.RowIndex].Tag is AdminInvoiceRowDto inv)
            OpenInvoiceDetail(inv);
    }

    private void InvoicesGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_loading || e.RowIndex < 0 || e.RowIndex >= invoicesGrid.Rows.Count) return;
        if (invoicesGrid.Rows[e.RowIndex].Tag is AdminInvoiceRowDto inv)
            OpenInvoiceDetail(inv);
    }

    private void OpenInvoiceDetail(AdminInvoiceRowDto inv)
    {
        using var dialog = new InvoiceDetailDialog(inv);
        if (dialog.ShowDialog(FindForm() ?? (IWin32Window)this) != DialogResult.OK) return;

        if (dialog.SelectedAction == InvoiceDialogAction.MarkPaid)
        {
            MarkPaidRequested?.Invoke(this, (inv.OrderId, AppEnum.PaymentMethod.Cash));
        }
        else if (dialog.SelectedAction == InvoiceDialogAction.CancelOrder)
        {
            var confirm = MessageBox.Show(
                FindForm() ?? (IWin32Window)this,
                $"Bạn có chắc chắn muốn hủy hóa đơn {inv.Code}?",
                "Xác nhận hủy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
                CancelOrderRequested?.Invoke(this, inv.OrderId);
        }
    }

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }
}
