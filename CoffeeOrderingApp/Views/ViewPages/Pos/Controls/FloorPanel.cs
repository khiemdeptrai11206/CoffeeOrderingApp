using System.Reflection;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.POS;

public class FloorPanel : Panel
{
    public const int FixedWidth = 1367;
    public const int FixedHeight = 600;

    public event EventHandler<TableDto>? TableClicked;

    public FloorPanel()
    {
        Size = new Size(FixedWidth, FixedHeight);
        BackColor = AppTheme.Colors.Background;
        DoubleBuffered = true;

        BackgroundImage = LoadBackground();
        BackgroundImageLayout = ImageLayout.Stretch;
    }
    
    public void SetTables(List<TableDto> tables)
    {
        SuspendLayout();

        // Xóa các bàn cũ
        while (Controls.Count > 0)
        {
            var ctrl = Controls[0];
            Controls.RemoveAt(0);
            ctrl.Dispose();
        }

        // Tạo OneTable mới và thêm trực tiếp vào Panel theo vị trí cố định
        foreach (var table in tables)
        {
            var oneTable = new OneTable(table);
            oneTable.TableClicked += (_, dto) => TableClicked?.Invoke(this, dto);
            Controls.Add(oneTable);
        }

        ResumeLayout(true);
    }

    private static Image? LoadBackground()
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(
            "CoffeeOrderingApp.Resource.floorPlan.png");
        return stream == null ? null : Image.FromStream(stream);
    }
}
