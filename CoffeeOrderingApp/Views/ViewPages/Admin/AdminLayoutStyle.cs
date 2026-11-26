using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

/// <summary>
/// Các hằng số và hàm căn lề dùng chung cho mọi trang Admin,
/// để các trang luôn thẳng hàng với nhau (sửa 1 chỗ là đồng bộ cả app).
/// </summary>
internal static class AdminLayoutStyle
{
    public const int HeaderRowHeight = 88;       // Tổng chiều cao khối tiêu đề trang
    public const int HeaderTitleRowHeight = 48;  // Hàng chứa tiêu đề + cụm nút
    public const int CardGap = 16;               // Khoảng cách giữa các thẻ / khung
    public const int ButtonWidth = 112;
    public const int ButtonHeight = 36;
    public const int ButtonGap = 8;
    public const int GridCellPadding = 10;

    public static readonly Padding PagePadding = new(28, 20, 28, 24);
    public static readonly Padding CardPadding = new(20, 16, 20, 16);

    public static void StylePrimaryButton(Button button)
    {
        StyleButtonBase(button);
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = AppTheme.Colors.TealPrimary;
        button.ForeColor = Color.White;
    }

    public static void StyleSecondaryButton(Button button)
    {
        StyleButtonBase(button);
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = AppTheme.Colors.Border;
        button.BackColor = Color.White;
        button.ForeColor = AppTheme.Colors.TextPrimary;
    }

    private static void StyleButtonBase(Button button)
    {
        button.Size = new Size(ButtonWidth, ButtonHeight);
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        button.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        button.Cursor = Cursors.Hand;
    }

    /// <summary>
    /// Xếp các control vào cụm bên phải hàng tiêu đề, tính từ PHẢI sang TRÁI,
    /// mỗi control tự canh giữa theo chiều dọc của hàng tiêu đề.
    /// </summary>
    public static void ConfigureHeaderActions(FlowLayoutPanel flow, params Control[] rightToLeft)
    {
        flow.Dock = DockStyle.Fill;
        flow.FlowDirection = FlowDirection.RightToLeft;
        flow.WrapContents = false;
        flow.Margin = Padding.Empty;
        flow.Padding = Padding.Empty;

        for (int i = 0; i < rightToLeft.Length; i++)
        {
            var control = rightToLeft[i];
            int top = Math.Max(0, (HeaderTitleRowHeight - control.Height) / 2);
            control.Margin = new Padding(i == 0 ? 0 : ButtonGap, top, 0, 0);
            flow.Controls.Add(control);
        }
    }

    /// <summary>
    /// Dàn n thẻ có độ rộng BẰNG NHAU, cách nhau đúng CardGap
    /// (n cột phần trăm xen kẽ n-1 cột đệm cố định, Margin của thẻ = 0).
    /// </summary>
    public static void ConfigureCardRow(TableLayoutPanel layout, params Control[] cards)
    {
        int count = cards.Length;
        layout.Controls.Clear();
        layout.ColumnStyles.Clear();
        layout.RowStyles.Clear();
        layout.ColumnCount = count * 2 - 1;
        layout.RowCount = 1;
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        for (int i = 0; i < count; i++)
        {
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / count));
            if (i < count - 1)
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, CardGap));

            cards[i].Margin = Padding.Empty;
            layout.Controls.Add(cards[i], i * 2, 0);
        }
    }

    /// <summary>
    /// Gọi SAU KHI đã thêm cột: tiêu đề cột căn cùng hướng với dữ liệu của cột đó,
    /// và cột đầu tiên không thụt lề trái để thẳng mép với ô tìm kiếm / tiêu đề card.
    /// </summary>
    public static void AlignGridHeaders(DataGridView grid)
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            var alignment = column.DefaultCellStyle.Alignment;
            if (alignment != DataGridViewContentAlignment.NotSet)
                column.HeaderCell.Style.Alignment = alignment;
        }

        if (grid.Columns.Count > 0)
        {
            var first = grid.Columns[0];
            var padding = new Padding(0, 0, GridCellPadding, 0);
            first.DefaultCellStyle.Padding = padding;
            first.HeaderCell.Style.Padding = padding;
        }
    }
}
