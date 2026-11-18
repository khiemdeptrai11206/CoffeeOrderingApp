using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

public partial class OrderPage : UserControl, IOrderView
{
    private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
    private static readonly Dictionary<string, Image?> ImageCache = new(StringComparer.OrdinalIgnoreCase);

    private string _tableId = string.Empty;
    private List<CartItemDto> _currentCartItems = new();

    public event EventHandler? BackClicked;
    public event EventHandler<CategoryDto>? CategorySelected;
    public event EventHandler<string>? SearchTextChanged;
    public event EventHandler<ProductDto>? ProductAdded;
    public event EventHandler<CartItemDto>? QuantityIncreased;
    public event EventHandler<CartItemDto>? QuantityDecreased;
    public event EventHandler? CartCleared;
    public event EventHandler? CheckoutClicked;

    public event EventHandler? CheckoutRequested;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string TableId
    {
        get => _tableId;
        set => _tableId = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string NoteText
    {
        get => _txtNote.Text;
        set => _txtNote.Text = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<CartItemDto> CartItems => _currentCartItems;

    public OrderPage()
    {
        InitializeComponent();
        BuildLayout();
        WireEvents();
    }

    public void SetTableInfo(string tableId, int itemCount)
    {
        TableId = tableId;
        if (_lblOrderSubtitle != null)
        {
            _lblOrderSubtitle.Text = string.IsNullOrWhiteSpace(tableId)
                ? $"{itemCount} món đã chọn"
                : $"Bàn {tableId} · {itemCount} món";
        }
    }

    public void DisplayCategories(List<CategoryDto> categories, int selectedCategoryId)
    {
        ReplaceItems(_flpCategories, categories, category =>
        {
            var button = CreateCategoryButton(category.Name, category.Id == selectedCategoryId);
            button.Click += (_, _) => CategorySelected?.Invoke(this, category);
            return button;
        });
    }

    public void DisplayProducts(List<ProductDto> products)
    {
        ReplaceItems(_flpProducts, products, product =>
            BuildProductCard(
                GetInitials(product.Name),
                product.Name,
                FormatMoney(product.Price),
                LoadProductImage(product.Image),
                () => ProductAdded?.Invoke(this, product)));
    }

    public void DisplayCart(List<CartItemDto> items, decimal subTotal, decimal grandTotal)
    {
        _currentCartItems = items;
        ReplaceItems(_flpOrderItems, items, item =>
            BuildOrderItem(
                item.ProductName,
                FormatMoney(item.UnitPrice),
                GetInitials(item.ProductName),
                LoadProductImage(item.Image),
                item.Quantity,
                () => QuantityDecreased?.Invoke(this, item),
                () => QuantityIncreased?.Invoke(this, item)));

        _btnClear.Enabled = items.Count > 0;
        _lblSubtotal.Text = FormatMoney(subTotal);
        _lblTotal.Text = FormatMoney(grandTotal);
    }

    public void ShowMessage(string message)
    {
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void WireEvents()
    {
        _btnBack.Click += OnBackClicked;
        _txtSearch.TextChanged += (_, _) => SearchTextChanged?.Invoke(this, _txtSearch.Text);
        _btnClear.Click += (_, _) => CartCleared?.Invoke(this, EventArgs.Empty);
        _btnCheckout.Click += (_, _) =>
        {
            if (_currentCartItems.Count == 0)
            {
                ShowMessage("Giỏ hàng đang trống! Vui lòng chọn món trước khi kiểm tra đơn.");
                return;
            }

            CheckoutClicked?.Invoke(this, EventArgs.Empty);
            CheckoutRequested?.Invoke(this, EventArgs.Empty);
        };
    }

    private void OnBackClicked(object? sender, EventArgs e)
    {
        BackClicked?.Invoke(this, EventArgs.Empty);
    }

    private static Image? LoadProductImage(string? imageFileName)
    {
        if (string.IsNullOrWhiteSpace(imageFileName))
            return null;

        string cleanName = Path.GetFileName(imageFileName.Trim());
        if (ImageCache.TryGetValue(cleanName, out var cached))
            return cached;

        Image? loaded = null;

        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            string resourceName = $"CoffeeOrderingApp.Resource.ProductImages.{cleanName}";
            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream != null)
            {
                using var temp = Image.FromStream(stream);
                loaded = new Bitmap(temp);
            }
            else
            {
                var candidatePaths = new[]
                {
                    Path.Combine(AppContext.BaseDirectory, "Resource", "ProductImages", cleanName),
                    Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Resource", "ProductImages", cleanName))
                };

                foreach (var path in candidatePaths)
                {
                    if (File.Exists(path))
                    {
                        using var temp = Image.FromFile(path);
                        loaded = new Bitmap(temp);
                        break;
                    }
                }
            }
        }
        catch
        {
            loaded = null;
        }

        ImageCache[cleanName] = loaded;
        return loaded;
    }

    private static void ReplaceItems<T>(
        FlowLayoutPanel panel, List<T> items, Func<T, Control> createControl)
    {
        panel.SuspendLayout();

        try
        {
            while (panel.Controls.Count > 0)
                panel.Controls[0].Dispose();

            foreach (var item in items)
                panel.Controls.Add(createControl(item));
        }
        finally
        {
            panel.ResumeLayout(true);
        }
    }

    private static string FormatMoney(decimal value) =>
        $"{value.ToString("N0", VietnameseCulture)} đ";

    private static string GetInitials(string name)
    {
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length switch
        {
            0 => string.Empty,
            1 => words[0][..Math.Min(2, words[0].Length)].ToUpper(VietnameseCulture),
            _ => $"{words[0][0]}{words[1][0]}".ToUpper(VietnameseCulture)
        };
    }
}
