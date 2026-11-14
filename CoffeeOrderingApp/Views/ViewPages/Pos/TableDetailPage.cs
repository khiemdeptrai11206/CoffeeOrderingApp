using System;
using System.Drawing;
using System.Windows.Forms;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

public partial class TableDetailPage : UserControl, ITableDetailView
{
    private int _tableId;

    // Constructor nhận ID bàn từ TablesPageHost truyền sang
    public TableDetailPage(int tableId)
    {
        InitializeComponent();
        _tableId = tableId;
        RegisterControlEvents();
    }

    // Constructor mặc định (phòng hờ khi cần khởi tạo không tham số)
    public TableDetailPage()
    {
        InitializeComponent();
        RegisterControlEvents();
    }

    private void RegisterControlEvents()
    {
        // Gắn sự kiện click các nút trên giao diện nếu có
    }

    public event EventHandler? AddMoreItemClicked;
    public event EventHandler? CancelItemClicked;
    public event EventHandler? CheckoutClicked;
    public event EventHandler? TransferTableClicked;
    public event EventHandler? MergeTableClicked;
    public event EventHandler? BackClicked;

    public void DisplayTableInfo(string tableName, string status, string openTime, string guestCount, string duration)
    {
        // Cập nhật tên bàn, thời gian, số khách lên UI
    }

    public void BindOrderItems(object dataSource)
    {
        // Đổ danh sách món ăn đã đặt vào bảng hoặc danh sách
    }

    public void DisplayTotalAmount(string subtotal, string discount, string total)
    {
        // Hiển thị tạm tính, giảm giá và tổng tiền thanh toán
    }

    public void ShowErrorMessage(string message)
    {
        MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public void ShowSuccessMessage(string message)
    {
        MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void SetLoading(bool isLoading)
    {
        // Hiệu ứng chờ khi tải dữ liệu từ database
    }
}