using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.POS;

namespace CoffeeOrderingApp.Views.Admin;

public sealed class InventoryItemDialog : Form
{
    private const int ToppingCategoryId = -1;
    private readonly ComboBox _groupCombo;
    private readonly TextBox _nameBox;
    private readonly ComboBox _unitCombo;
    private readonly NumericUpDown _purchasePriceInput;
    private readonly NumericUpDown _salePriceInput;
    private readonly PictureBox _previewBox;
    private readonly Button _chooseImageBtn;
    private readonly Label _imageStatusLabel;
    private readonly InventoryItemDto? _existing;
    private string? _selectedSourcePath;
    private Image? _previewImage;

    public InventorySaveRequestDto? ResultRequest { get; private set; }

    public InventoryItemDialog(
        IReadOnlyList<InventoryCategoryDto> categories,
        InventoryItemDto? existing = null)
    {
        _existing = existing;
        bool isEdit = existing != null;

        Text = isEdit ? "Sửa mặt hàng" : "Thêm mặt hàng mới";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(460, 424);
        BackColor = Color.White;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22, 18, 22, 18),
            ColumnCount = 2,
            RowCount = 5
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 98F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var availableGroups = categories
            .Where(c => c.Id.HasValue)
            .Where(c => !isEdit || (existing!.IsTopping ? c.Id == ToppingCategoryId : c.Id != ToppingCategoryId))
            .ToList();

        _groupCombo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Top,
            DisplayMember = nameof(InventoryCategoryDto.Name)
        };
        _groupCombo.Items.AddRange(availableGroups.Cast<object>().ToArray());
        if (availableGroups.Count > 0)
        {
            int idx = existing != null
                ? availableGroups.FindIndex(c => c.Id == existing.CategoryId)
                : 0;
            _groupCombo.SelectedIndex = idx >= 0 ? idx : 0;
        }

        _unitCombo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, Dock = DockStyle.Top };
        _unitCombo.Items.AddRange(new object[] { "Ly", "Phần", "Miếng", "Chai", "Hộp" });
        _unitCombo.Text = existing?.Unit ?? "Ly";

        _nameBox = new TextBox
        {
            Dock = DockStyle.Top,
            PlaceholderText = "Nhập tên sản phẩm hoặc topping...",
            Text = existing?.Name ?? string.Empty
        };

        _purchasePriceInput = CreateNumeric(0, 100_000_000, 1000, existing?.PurchasePrice ?? 10000m);
        _salePriceInput = CreateNumeric(0, 100_000_000, 1000, existing?.SalePrice ?? 29000m);

        var imageRowLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            ColumnCount = 2,
            RowCount = 1
        };
        imageRowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
        imageRowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        imageRowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _previewBox = new PictureBox
        {
            Size = new Size(68, 68),
            Margin = new Padding(0, 2, 8, 0),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(246, 248, 247),
            BorderStyle = BorderStyle.FixedSingle
        };

        var imageActionsPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            ColumnCount = 1,
            RowCount = 2
        };
        imageActionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        imageActionsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        imageActionsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _chooseImageBtn = new Button
        {
            Text = "Chọn ảnh PNG...",
            Size = new Size(136, 32),
            Margin = new Padding(0, 2, 0, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = AppTheme.Colors.TextPrimary,
            Font = AppTheme.Typography.SemiBoldFace(9F),
            Cursor = Cursors.Hand
        };
        _chooseImageBtn.FlatAppearance.BorderColor = AppTheme.Colors.Border;
        _chooseImageBtn.Click += ChooseImageBtn_Click;

        _imageStatusLabel = new Label
        {
            Text = "Chưa chọn ảnh (chỉ hỗ trợ .png)",
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Font = AppTheme.Typography.Regular(8.5F),
            ForeColor = AppTheme.Colors.TextMuted
        };

        imageActionsPanel.Controls.Add(_chooseImageBtn, 0, 0);
        imageActionsPanel.Controls.Add(_imageStatusLabel, 0, 1);
        imageRowLayout.Controls.Add(_previewBox, 0, 0);
        imageRowLayout.Controls.Add(imageActionsPanel, 1, 0);

        var nameField = WrapField("Tên mặt hàng *", _nameBox, rightPad: false);
        root.Controls.Add(nameField, 0, 0);
        root.SetColumnSpan(nameField, 2);

        root.Controls.Add(WrapField("Danh mục *", _groupCombo, rightPad: true), 0, 1);
        root.Controls.Add(WrapField("Đơn vị *", _unitCombo, rightPad: false), 1, 1);

        root.Controls.Add(WrapField("Giá nhập / Giá vốn (VNĐ)", _purchasePriceInput, rightPad: true), 0, 2);
        root.Controls.Add(WrapField("Giá bán (VNĐ) *", _salePriceInput, rightPad: false), 1, 2);

        var imageField = WrapField("Ảnh minh họa (PNG)", imageRowLayout, rightPad: false);
        root.Controls.Add(imageField, 0, 3);
        root.SetColumnSpan(imageField, 2);

        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 14, 0, 0)
        };

        var saveBtn = new Button
        {
            Text = "Lưu",
            Size = new Size(108, 36),
            Margin = Padding.Empty,
            FlatStyle = FlatStyle.Flat,
            BackColor = AppTheme.Colors.TealPrimary,
            ForeColor = Color.White,
            Font = AppTheme.Typography.SemiBoldFace(9.5F),
            Cursor = Cursors.Hand
        };
        saveBtn.FlatAppearance.BorderSize = 0;
        saveBtn.Click += SaveBtn_Click;

        var cancelBtn = new Button
        {
            Text = "Hủy",
            Size = new Size(90, 36),
            Margin = new Padding(0, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            DialogResult = DialogResult.Cancel,
            Cursor = Cursors.Hand
        };
        cancelBtn.FlatAppearance.BorderColor = AppTheme.Colors.Border;

        footer.Controls.Add(saveBtn);
        footer.Controls.Add(cancelBtn);
        root.Controls.Add(footer, 0, 4);
        root.SetColumnSpan(footer, 2);

        Controls.Add(root);
        AcceptButton = saveBtn;
        CancelButton = cancelBtn;

        if (existing != null && !existing.IsTopping && !string.IsNullOrWhiteSpace(existing.Image))
        {
            SetPreviewImage(OrderPage.LoadProductImage(existing.Image, useCache: false));
        }

        UpdateImageControlsByCategory();

        _groupCombo.SelectedIndexChanged += (_, _) =>
        {
            if (_existing == null && _groupCombo.SelectedItem is InventoryCategoryDto g)
            {
                _unitCombo.Text = g.Id == ToppingCategoryId || g.Name == "Bánh" ? "Phần" : "Ly";
            }
            UpdateImageControlsByCategory();
        };

        FormClosed += (_, _) => SetPreviewImage(null);
    }

    private void UpdateImageControlsByCategory()
    {
        bool isTopping = (_groupCombo.SelectedItem as InventoryCategoryDto)?.Id == ToppingCategoryId;
        _chooseImageBtn.Enabled = !isTopping;
        if (isTopping)
        {
            SetPreviewImage(null);
            _imageStatusLabel.ForeColor = AppTheme.Colors.TextMuted;
            _imageStatusLabel.Text = "Topping không sử dụng ảnh minh họa";
        }
        else if (_selectedSourcePath != null)
        {
            _imageStatusLabel.ForeColor = AppTheme.Colors.TealPrimary;
            _imageStatusLabel.Text = Path.GetFileName(_selectedSourcePath);
        }
        else if (!string.IsNullOrWhiteSpace(_existing?.Image))
        {
            _imageStatusLabel.ForeColor = AppTheme.Colors.TextMuted;
            _imageStatusLabel.Text = _existing!.Image;
        }
        else
        {
            _imageStatusLabel.ForeColor = AppTheme.Colors.TextMuted;
            _imageStatusLabel.Text = "Chưa chọn ảnh (chỉ hỗ trợ .png)";
        }
    }

    private void ChooseImageBtn_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn ảnh món (PNG)",
            Filter = "Ảnh PNG (*.png)|*.png",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        if (!string.Equals(Path.GetExtension(dialog.FileName), ".png", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "Vui lòng chọn tệp định dạng .png.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var temp = Image.FromFile(dialog.FileName);
            SetPreviewImage(new Bitmap(temp));

            _selectedSourcePath = dialog.FileName;
            _imageStatusLabel.ForeColor = AppTheme.Colors.TealPrimary;
            _imageStatusLabel.Text = Path.GetFileName(dialog.FileName);
        }
        catch
        {
            MessageBox.Show(this, "Không thể đọc tệp ảnh PNG này. Vui lòng chọn ảnh khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SetPreviewImage(Image? newImage)
    {
        var old = _previewImage;
        _previewImage = newImage;
        _previewBox.Image = newImage;
        old?.Dispose();
    }

    private void SaveBtn_Click(object? sender, EventArgs e)
    {
        string name = _nameBox.Text.Trim();
        string unit = _unitCombo.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show(this, "Vui lòng nhập tên mặt hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _nameBox.Focus();
            return;
        }
        if (unit.Length == 0)
        {
            MessageBox.Show(this, "Vui lòng nhập đơn vị tính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _unitCombo.Focus();
            return;
        }
        if (_groupCombo.SelectedItem is not InventoryCategoryDto group || !group.Id.HasValue)
        {
            MessageBox.Show(this, "Vui lòng chọn danh mục.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool isTopping = group.Id.Value == ToppingCategoryId;
        string? savedImageName = isTopping ? null : _existing?.Image;

        if (!isTopping && !string.IsNullOrWhiteSpace(_selectedSourcePath))
        {
            try
            {
                string newFileName = $"sp_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}.png";
                string destPath = Path.Combine(AppDbContext.GetImagesDirectory(), newFileName);
                File.Copy(_selectedSourcePath, destPath, overwrite: true);
                savedImageName = newFileName;
            }
            catch
            {
                MessageBox.Show(this, "Không thể lưu tệp ảnh đã chọn. Vui lòng thử lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        ResultRequest = new InventorySaveRequestDto(
            _existing?.EntityId,
            isTopping,
            group.Id.Value,
            name,
            unit,
            _purchasePriceInput.Value,
            _salePriceInput.Value,
            _existing?.IsAvailable ?? true,
            _existing?.Description,
            savedImageName);

        DialogResult = DialogResult.OK;
        Close();
    }

    private static NumericUpDown CreateNumeric(decimal min, decimal max, decimal increment, decimal value) => new()
    {
        Minimum = min,
        Maximum = max,
        Increment = increment,
        ThousandsSeparator = true,
        DecimalPlaces = 0,
        Value = Math.Clamp(value, min, max),
        Dock = DockStyle.Top
    };

    private static Panel WrapField(string labelText, Control editor, bool rightPad)
    {
        var panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, rightPad ? 10 : 0, 4) };
        var lbl = new Label
        {
            Text = labelText,
            Dock = DockStyle.Top,
            Height = 20,
            Font = AppTheme.Typography.Regular(9F),
            ForeColor = AppTheme.Colors.TextMuted
        };
        panel.Controls.Add(editor);
        panel.Controls.Add(lbl);
        editor.BringToFront();
        return panel;
    }
}
