using System.Windows.Forms;

namespace CoffeeOrderingApp.Views.POS;

// View lịch sử đơn được host trực tiếp trong MainLayoutForm để chuyển trang
// trong cùng một cửa sổ, không mở Form/ShowDialog mới.
public partial class OrderHistoryPage : UserControl
{
    public OrderHistoryPage()
    {
        InitializeComponent();
    }
}
