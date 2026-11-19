using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Views.POS;

// View được host trong MainLayoutForm; việc đọc database do Presenter/Service xử lý.
public partial class MyOrderPage : UserControl, IMyOrdersView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private bool _bindingActiveOrders;
    private string _userName = "bạn";
    private string _summary = "";
    private float _originalActiveRowHeight;
    private int _originalPageHeight;
    private int _originalScrollHeight;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public MyOrdersPeriod SelectedPeriod => (MyOrdersPeriod)Math.Max(0, periodComboBox.SelectedIndex);
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SearchText => searchTextBox.Text.Trim();
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int? SelectedActiveOrderId => (activeOrderPicker.SelectedItem as MyOrderHeaderDto)?.Id;

    public event EventHandler? LoadRequested;
    public event EventHandler? FilterRequested;
    public event EventHandler? ActiveOrderSelected;
    public event EventHandler? CheckoutRequested;
    public event EventHandler? MoveTableRequested;
    public event EventHandler? ViewClosed;

    public MyOrderPage()
    {
        InitializeComponent();
        _originalActiveRowHeight = pageLayout.RowStyles[2].Height;
        _originalPageHeight = pageLayout.Height;
        _originalScrollHeight = contentPanel.AutoScrollMinSize.Height;

        periodComboBox.Items.AddRange(new object[] { "Tất cả", "Hôm nay", "7 ngày gần đây", "Tháng này" });
        periodComboBox.SelectedIndex = 0;

        checkoutButton.Click += (_, _) => CheckoutRequested?.Invoke(this, EventArgs.Empty);
        moveTableButton.Click += (_, _) => MoveTableRequested?.Invoke(this, EventArgs.Empty);

        ShowActiveOrder(null);
        descriptionLabel.Text = "Mở trang để tải đơn hàng từ database";
        Disposed += (_, _) => ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    // OnLoad chỉ phát yêu cầu; không truy vấn database trong constructor/Designer.
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    private static string Money(decimal value) => value.ToString("N0", Vietnamese) + "đ";

    private void FilterButton_Click(object? sender, EventArgs e) => FilterRequested?.Invoke(this, EventArgs.Empty);

    private void SearchTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        FilterRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ActiveOrderPicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_bindingActiveOrders) ActiveOrderSelected?.Invoke(this, EventArgs.Empty);
    }

    public void ShowUserName(string name) => _userName = name;

    public void SetLoading(bool loading)
    {
        filterButton.Enabled = periodComboBox.Enabled = searchTextBox.Enabled = !loading;
        activeOrderPicker.Enabled = historyGrid.Enabled = !loading;
        checkoutButton.Enabled = moveTableButton.Enabled = !loading;
        filterButton.Text = loading ? "Đang tải…" : "Lọc đơn hàng";
        descriptionLabel.Text = loading ? "Đang tải đơn hàng…" : _summary;
    }

    public void ShowOrders(MyOrdersDto data)
    {
        _bindingActiveOrders = true;
        try
        {
            activeOrderPicker.Items.Clear();
            foreach (var order in data.ActiveOrders) activeOrderPicker.Items.Add(order.Header);
            activeOrderPicker.Visible = data.ActiveOrders.Count > 1;
        }
        finally { _bindingActiveOrders = false; }

        historyGrid.Rows.Clear();
        foreach (var order in data.History)
        {
            string payment = order.PaymentMethod switch
            {
                AppEnum.PaymentMethod.Cash => "Tiền mặt",
                AppEnum.PaymentMethod.BankTransfer => "Chuyển khoản",
                AppEnum.PaymentMethod.Card => "Thẻ",
                _ => "Chưa ghi nhận"
            };
            historyGrid.Rows.Add(order.Code, order.CreatedAt.ToString("dd/MM/yyyy · HH:mm", Vietnamese),
                order.Tables, Money(order.Total), payment);
        }
        historyGrid.ClearSelection();
        _summary = $"Đơn hàng của {_userName} · {data.ActiveOrders.Count} đơn đang phục vụ · "
            + (data.History.Count == 0 ? "Không có hóa đơn phù hợp" : $"{data.History.Count} hóa đơn đã thanh toán");
        descriptionLabel.Text = _summary;
    }

    public void ShowActiveOrder(MyActiveOrderDto? order)
    {
        activeItemsGrid.Rows.Clear();

        if (order == null)
        {
            SetActiveOrderPanelVisible(false);
            return;
        }

        SetActiveOrderPanelVisible(true);
        orderFooter.Visible = true;

        _bindingActiveOrders = true;
        try { activeOrderPicker.SelectedItem = order.Header; }
        finally { _bindingActiveOrders = false; }
        statusLabel.Text = "Đang phục vụ";
        activeOrderTitle.Text = $"Đơn {order.Header.Code} · {order.Header.Tables}";
        activeOrderInfo.Text = $"{order.Items.Sum(i => i.Quantity)} món · Gọi lúc {order.Header.CreatedAt:dd/MM/yyyy HH:mm}";
        activeOrderTotal.Text = Money(order.Header.Total);
        foreach (var item in order.Items)
            activeItemsGrid.Rows.Add($"{item.Name} ×{item.Quantity}", Money(item.Total));
        activeItemsGrid.ClearSelection();
    }

    private void SetActiveOrderPanelVisible(bool visible)
    {
        if (activeOrderPanel.Visible == visible &&
            ((visible && pageLayout.RowStyles[2].Height > 0) || (!visible && pageLayout.RowStyles[2].Height == 0)))
        {
            return;
        }

        if (pageLayout.RowStyles[2].Height > 0)
        {
            _originalActiveRowHeight = pageLayout.RowStyles[2].Height;
            _originalPageHeight = pageLayout.Height;
            _originalScrollHeight = contentPanel.AutoScrollMinSize.Height;
        }

        pageLayout.SuspendLayout();
        try
        {
            activeOrderPanel.Visible = visible;
            pageLayout.RowStyles[2].Height = visible ? _originalActiveRowHeight : 0F;

            int delta = (int)_originalActiveRowHeight;
            int targetPageHeight = visible ? _originalPageHeight : Math.Max(400, _originalPageHeight - delta);
            int targetScrollHeight = visible ? _originalScrollHeight : Math.Max(450, _originalScrollHeight - delta);

            pageLayout.MinimumSize = new System.Drawing.Size(pageLayout.MinimumSize.Width, targetPageHeight);
            pageLayout.Height = targetPageHeight;
            contentPanel.AutoScrollMinSize = new System.Drawing.Size(contentPanel.AutoScrollMinSize.Width, targetScrollHeight);
        }
        finally
        {
            pageLayout.ResumeLayout(true);
        }
    }

    public void ShowMessage(string message)
    {
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void ShowLoadError(string message)
    {
        ShowOrders(new MyOrdersDto(Array.Empty<MyActiveOrderDto>(), Array.Empty<MyOrderHeaderDto>()));
        ShowActiveOrder(null);
        _summary = message;
        descriptionLabel.Text = message;
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
