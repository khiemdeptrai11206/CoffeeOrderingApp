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

        public static Font Regular(
            float size,
            GraphicsUnit unit = GraphicsUnit.Point
        )
        {
            return new Font(
                FontFamily,
                size,
                FontStyle.Regular,
                unit
            );
        }

        public static Font SemiBold(
            float size,
            GraphicsUnit unit = GraphicsUnit.Point
        )
        {
            return new Font(
                FontFamily,
                size,
                FontStyle.Bold,
                unit
            );
        }

        public static Font Light(
            float size,
            GraphicsUnit unit = GraphicsUnit.Point
        )
        {
            return new Font(
                LightFontFamily,
                size,
                FontStyle.Regular,
                unit
            );
        }

        public static Font SemiBoldFace(
            float size,
            GraphicsUnit unit = GraphicsUnit.Point
        )
        {
            return new Font(
                SemiBoldFontFamily,
                size,
                FontStyle.Regular,
                unit
            );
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
