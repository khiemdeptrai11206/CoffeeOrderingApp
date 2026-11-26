using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public sealed class CategoryItemDialog : Form
{
    private readonly TextBox _nameBox;
    private readonly NumericUpDown _sortOrderInput;
    private readonly AdminCategoryItemDto? _existing;

    public AdminCategorySaveRequestDto? ResultRequest { get; private set; }

    public CategoryItemDialog(AdminCategoryItemDto? existing = null, int suggestedSortOrder = 1)
    {
        _existing = existing;
        bool isEdit = existing != null;

        Text = isEdit ? "Sửa danh mục" : "Thêm danh mục mới";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, 240);
        BackColor = Color.White;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22, 18, 22, 18),
            ColumnCount = 1,
            RowCount = 3
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _nameBox = new TextBox
        {
            Dock = DockStyle.Top,
            PlaceholderText = "Nhập tên danh mục (ví dụ: Cà phê, Trà, Nước ép)...",
            Text = existing?.Name ?? string.Empty
        };

        _sortOrderInput = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 999,
            Increment = 1,
            DecimalPlaces = 0,
            Value = Math.Clamp(existing?.SortOrder ?? suggestedSortOrder, 1, 999),
            Dock = DockStyle.Top
        };

        root.Controls.Add(WrapField("Tên danh mục *", _nameBox), 0, 0);
        root.Controls.Add(WrapField("Thứ tự hiển thị", _sortOrderInput), 0, 1);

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
        root.Controls.Add(footer, 0, 2);

        Controls.Add(root);
        AcceptButton = saveBtn;
        CancelButton = cancelBtn;
    }

    private void SaveBtn_Click(object? sender, EventArgs e)
    {
        string name = _nameBox.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show(this, "Vui lòng nhập tên danh mục.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _nameBox.Focus();
            return;
        }

        ResultRequest = new AdminCategorySaveRequestDto(
            _existing?.Id,
            name,
            (int)_sortOrderInput.Value);

        DialogResult = DialogResult.OK;
        Close();
    }

    private static Panel WrapField(string labelText, Control editor)
    {
        var panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 4) };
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
