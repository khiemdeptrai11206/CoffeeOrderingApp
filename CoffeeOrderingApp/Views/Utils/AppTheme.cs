using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CoffeeOrderingApp.Utils;

public static class AppTheme
{
    public static class Colors
    {
        // Màu chủ đạo
        public static readonly Color Primary = Color.FromArgb(111, 78, 55);
        public static readonly Color PrimaryDark = Color.FromArgb(77, 51, 35);
        public static readonly Color PrimaryLight = Color.FromArgb(241, 232, 223);

        // Màu nền
        public static readonly Color Background = Color.FromArgb(250, 246, 240);
        public static readonly Color Surface = Color.White;

        // Màu chữ
        public static readonly Color TextPrimary = Color.FromArgb(38, 33, 30);
        public static readonly Color TextSecondary = Color.FromArgb(129, 118, 110);

        // Màu đường viền
        public static readonly Color Border = Color.FromArgb(220, 210, 200);

        // Màu trạng thái
        public static readonly Color Success = Color.FromArgb(63, 130, 80);
        public static readonly Color Danger = Color.FromArgb(190, 65, 65);
        public static readonly Color Warning = Color.FromArgb(220, 160, 60);
        
        // Bảng màu Saigon Sidewalk
        public static readonly Color TealPrimary = Color.FromArgb(31, 111, 107);   // #1F6F6B
        public static readonly Color TealLightBg = Color.FromArgb(220, 238, 233); // #DCEEE9
        public static readonly Color RedAccent = Color.FromArgb(200, 69, 45);     // #C8452D
        public static readonly Color RedAccentSoft = Color.FromArgb(248, 230, 223); // #F8E6DF
        public static readonly Color RedAccentSoftPressed = Color.FromArgb(240, 210, 200); // #F0D2C8
        public static readonly Color CreamBg = Color.FromArgb(245, 240, 228);       // #F5F0E4
        public static readonly Color SurfacePaper = Color.FromArgb(255, 252, 245);   // #FFFCF5
        public static readonly Color InkBorder = Color.FromArgb(27, 27, 27);         // #1B1B1B
        public static readonly Color TextMuted = Color.FromArgb(129, 118, 110);
        public static readonly Color GreenStatusBg = Color.FromArgb(220, 242, 230);
        public static readonly Color GreenStatusText = Color.FromArgb(38, 130, 80);
        public static readonly Color TealHover = Color.FromArgb(42, 125, 120);
        public static readonly Color TealPressed = Color.FromArgb(24, 91, 87);
        public static readonly Color RoleBadgeBackground = Color.FromArgb(220, 235, 230);
        public static readonly Color TipBackground = Color.FromArgb(231, 216, 184);
        public static readonly Color TipText = Color.FromArgb(105, 95, 85);

        // Bảng màu sàn quán
        public static readonly Color PageCream = Color.FromArgb(244, 235, 217);   // #F4EBD9
        public static readonly Color PaperCream = Color.FromArgb(255, 250, 240);  // #FFFAF0
        public static readonly Color FloorCream = Color.FromArgb(239, 227, 202);  // #EFE3CA
        public static readonly Color TabTrack = Color.FromArgb(232, 217, 190);    // #E8D9BE

        // Bảng màu trang chuyển bàn
        public static readonly Color ChoiceHoverBg = Color.FromArgb(250, 244, 230);  // #FAF4E6
        public static readonly Color InkMuted = Color.FromArgb(75, 70, 65);          // #4B4641
    }

    public static class Typography
    {
        public const string FontFamily = "Segoe UI";
        public const string LightFontFamily = "Segoe UI Light";
        public const string SemiBoldFontFamily = "Segoe UI Semibold";

        public const float ExtraSmall = 8f;
        public const float Small = 9f;
        public const float Normal = 10f;
        public const float Medium = 11f;
        public const float Caption = 12f;
        public const float BodySmall = 13f;
        public const float Large = 15f;
        public const float Title = 22f;
        public const float Heading = 28f;

        private static readonly Dictionary<(string Family, float Size, FontStyle Style, GraphicsUnit Unit), Font> Cache = new();
        private static readonly object CacheLock = new();

        private static Font GetFont(string family, float size, FontStyle style, GraphicsUnit unit)
        {
            var key = (family, size, style, unit);
            lock (CacheLock)
            {
                if (!Cache.TryGetValue(key, out var font))
                {
                    font = new Font(family, size, style, unit);
                    Cache[key] = font;
                }
                return font;
            }
        }

        public static Font Regular(float size, GraphicsUnit unit = GraphicsUnit.Point) =>
            GetFont(FontFamily, size, FontStyle.Regular, unit);

        public static Font SemiBold(float size, GraphicsUnit unit = GraphicsUnit.Point) =>
            GetFont(FontFamily, size, FontStyle.Bold, unit);

        public static Font Light(float size, GraphicsUnit unit = GraphicsUnit.Point) =>
            GetFont(LightFontFamily, size, FontStyle.Regular, unit);

        public static Font SemiBoldFace(float size, GraphicsUnit unit = GraphicsUnit.Point) =>
            GetFont(SemiBoldFontFamily, size, FontStyle.Regular, unit);

        public static Font Display(float size, GraphicsUnit unit = GraphicsUnit.Point) =>
            GetFont("Georgia", size, FontStyle.Bold, unit);

        public static Font Emoji(float size, GraphicsUnit unit = GraphicsUnit.Point) =>
            GetFont("Segoe UI Emoji", size, FontStyle.Regular, unit);
    }

    public static class Drawing
    {
        public static void Quality(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            var p = new GraphicsPath();
            if (radius <= 0.5f)
            {
                p.AddRectangle(r);
                return p;
            }
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Fill(Graphics g, RectangleF r, Color c, float radius = 0)
        {
            using var b = new SolidBrush(c);
            using var p = RoundRect(r, radius);
            g.FillPath(b, p);
        }

        public static void Box(Graphics g, RectangleF body, Color fill, float borderW, float shadow, float radius = 0)
        {
            if (shadow > 0)
            {
                var sr = body;
                sr.Offset(shadow, shadow);
                Fill(g, sr, Colors.InkBorder, radius);
            }
            Fill(g, body, fill, radius);
            if (borderW > 0)
            {
                var inner = RectangleF.Inflate(body, -borderW / 2f, -borderW / 2f);
                using var pen = new Pen(Colors.InkBorder, borderW) { LineJoin = LineJoin.Miter };
                using var p = RoundRect(inner, Math.Max(0, radius - borderW / 2f));
                g.DrawPath(pen, p);
            }
        }
    }

    public static class Sizes
    {
        public const int ButtonHeight = 56;

        public const int InputHeight = 56;

        public const int LogoSize = 60;

        public const int LogoRadius = 16;

        public const int ContentWidth = 520;

        public const int RoleSelectorHeight = 54;

        public const int LoginContentHeight = 500;
    }

    public static class Spacing
    {
        public const int XSmall = 4;
        public const int Small = 8;
        public const int Medium = 12;
        public const int MediumLarge = 16;
        public const int Large = 20;
        public const int XLarge = 24;
        public const int ExtraLarge = 32;
        public const int Section = 48;
        public const int Huge = 64;
    }
}
