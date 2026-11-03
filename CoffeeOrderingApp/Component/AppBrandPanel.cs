using CoffeeOrderingApp.Utils;
using System.Drawing.Drawing2D;

namespace CoffeeOrderingApp.Component;

public class AppBrandPanel : UserControl
{
    private const int DescriptionLineHeight = 27;
    private const int CollapseWidth = 1024;
    private const float TitleMaxSize = 52f;
    private const float TitleMinSize = 36f;
    private const float TitleLineHeightFactor = 1.15f;
    private const float TitleTrackingFactor = -0.02f;

    private const string BrandName = "CoffeeOrderingApp";
    private const string BrandSubtitle = "CAFE POS";
    private const string EyebrowText = "PHẦN MỀM QUẢN LÝ QUÁN";
    private const string TitleLine1 = "Mỗi đơn hàng,";
    private const string TitleLine2 = "một trải nghiệm trọn vẹn.";
    private const string DescriptionLine1 = "Nhanh hơn tại quầy. Dễ dàng cho nhân viên.";
    private const string DescriptionLine2 = "Chính xác trong từng đơn hàng.";
    private const string FooterText = "CoffeeOrderingApp · Phiên bản 2.4";

    private static readonly Size MeasureSize = new(4096, 4096);
    private static readonly TextFormatFlags TextFlags =
        TextFormatFlags.NoPadding |
        TextFormatFlags.NoPrefix |
        TextFormatFlags.SingleLine;

    private readonly Font _brandNameFont;
    private readonly Font _subtitleFont;
    private readonly Font _eyebrowFont;
    private readonly Font _descriptionFont;
    private readonly Font _footerFont;

    private Font _titleFont;
    private float _titleSize = TitleMaxSize;
    private int _titleAvailableWidth = -1;
    private bool _collapsed;

    public AppBrandPanel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true
        );

        BackColor = AppTheme.Colors.Background;
        DoubleBuffered = true;
        Dock = DockStyle.Fill;

        _brandNameFont = AppTheme.Typography.SemiBoldFace(
            AppTheme.Typography.Title,
            GraphicsUnit.Pixel
        );
        _subtitleFont = AppTheme.Typography.SemiBoldFace(
            AppTheme.Typography.Medium,
            GraphicsUnit.Pixel
        );
        _eyebrowFont = AppTheme.Typography.SemiBoldFace(
            AppTheme.Typography.Caption,
            GraphicsUnit.Pixel
        );
        _descriptionFont = AppTheme.Typography.Regular(
            AppTheme.Typography.Large,
            GraphicsUnit.Pixel
        );
        _footerFont = AppTheme.Typography.Regular(
            AppTheme.Typography.BodySmall,
            GraphicsUnit.Pixel
        );
        _titleFont = AppTheme.Typography.Light(
            TitleMaxSize,
            GraphicsUnit.Pixel
        );
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        UpdateResponsiveState();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        UpdateResponsiveState();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var backgroundBrush = new SolidBrush(AppTheme.Colors.Background))
        {
            g.FillRectangle(backgroundBrush, ClientRectangle);
        }

        if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
        {
            return;
        }

        if (_collapsed)
        {
            DrawLogo(g, AppTheme.Spacing.Huge, AppTheme.Spacing.Huge);
            return;
        }

        EnsureTitleFont(Math.Max(1, ClientSize.Width - (AppTheme.Spacing.Huge * 2)));

        BrandLayout layout = CalculateLayout();

        DrawIllustration(g);
        DrawHeader(g);
        DrawContent(g, layout);
        DrawFooter(g, layout);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _brandNameFont.Dispose();
            _subtitleFont.Dispose();
            _eyebrowFont.Dispose();
            _descriptionFont.Dispose();
            _footerFont.Dispose();
            _titleFont.Dispose();
        }

        base.Dispose(disposing);
    }

    private void UpdateResponsiveState()
    {
        int collapseThreshold = (int)Math.Round(
            CollapseWidth * (DeviceDpi / 96.0)
        );

        bool collapsed = GetViewportWidth() < collapseThreshold;

        if (collapsed == _collapsed)
        {
            return;
        }

        _collapsed = collapsed;
        Invalidate();
    }

    private int GetViewportWidth()
    {
        Form? form = FindForm();

        return form?.ClientSize.Width ?? int.MaxValue;
    }

    private BrandLayout CalculateLayout()
    {
        int eyebrowHeight = MeasureTextHeight(EyebrowText, _eyebrowFont);
        int titleLineHeight = (int)Math.Ceiling(_titleSize * TitleLineHeightFactor);
        int titleBlockHeight = titleLineHeight * 2;
        int descriptionBlockHeight = DescriptionLineHeight * 2;
        int footerHeight = MeasureTextHeight(FooterText, _footerFont);
        int headerBottom = AppTheme.Spacing.Huge + AppTheme.Sizes.LogoSize;
        int footerTop = ClientSize.Height - AppTheme.Spacing.Huge - footerHeight;
        int availableHeight = footerTop - headerBottom;
        int contentHeight =
            eyebrowHeight +
            AppTheme.Spacing.Large +
            titleBlockHeight +
            AppTheme.Spacing.XLarge +
            descriptionBlockHeight;

        int gap = Math.Max(
            AppTheme.Spacing.XLarge,
            (availableHeight - contentHeight) / 2
        );
        int contentTop = headerBottom + gap;
        int titleTop = contentTop + eyebrowHeight + AppTheme.Spacing.Large;
        int descriptionTop = titleTop + titleBlockHeight + AppTheme.Spacing.XLarge;

        return new BrandLayout(
            contentTop,
            titleTop,
            titleLineHeight,
            descriptionTop,
            footerTop
        );
    }

    private void EnsureTitleFont(int availableWidth)
    {
        if (_titleAvailableWidth == availableWidth)
        {
            return;
        }

        _titleAvailableWidth = availableWidth;

        float size = TitleMaxSize;
        Font font = AppTheme.Typography.Light(size, GraphicsUnit.Pixel);
        float tracking = TitleTrackingFactor * size;

        while (
            size > TitleMinSize &&
            (
                MeasureTrackedWidth(TitleLine1, font, tracking) > availableWidth ||
                MeasureTrackedWidth(TitleLine2, font, tracking) > availableWidth
            )
        )
        {
            font.Dispose();

            size -= 1f;
            font = AppTheme.Typography.Light(size, GraphicsUnit.Pixel);
            tracking = TitleTrackingFactor * size;
        }

        _titleSize = size;
        _titleFont.Dispose();
        _titleFont = font;
    }

    private void DrawHeader(Graphics g)
    {
        int logoX = AppTheme.Spacing.Huge;
        int logoY = AppTheme.Spacing.Huge;

        DrawLogo(g, logoX, logoY);

        int textX = logoX + AppTheme.Sizes.LogoSize + AppTheme.Spacing.MediumLarge;
        int brandNameHeight = MeasureTextHeight(BrandName, _brandNameFont);
        int subtitleHeight = MeasureTextHeight(BrandSubtitle, _subtitleFont);
        int textGap = AppTheme.Spacing.XSmall;
        int textBlockHeight = brandNameHeight + textGap + subtitleHeight;
        int textTop = logoY + ((AppTheme.Sizes.LogoSize - textBlockHeight) / 2);

        DrawText(g, BrandName, _brandNameFont, AppTheme.Colors.Primary, textX, textTop);
        DrawTrackedText(
            g,
            BrandSubtitle,
            _subtitleFont,
            AppTheme.Colors.TextSecondary,
            textX,
            textTop + brandNameHeight + textGap,
            0.2f * AppTheme.Typography.Medium
        );
    }

    private void DrawContent(Graphics g, BrandLayout layout)
    {
        DrawTrackedText(
            g,
            EyebrowText,
            _eyebrowFont,
            AppTheme.Colors.Primary,
            AppTheme.Spacing.Huge,
            layout.ContentTop,
            0.18f * AppTheme.Typography.Caption
        );

        float titleTracking = TitleTrackingFactor * _titleSize;

        DrawTrackedText(
            g,
            TitleLine1,
            _titleFont,
            AppTheme.Colors.PrimaryDark,
            AppTheme.Spacing.Huge,
            layout.TitleTop,
            titleTracking
        );

        DrawTrackedText(
            g,
            TitleLine2,
            _titleFont,
            AppTheme.Colors.PrimaryDark,
            AppTheme.Spacing.Huge,
            layout.TitleTop + layout.TitleLineHeight,
            titleTracking
        );

        DrawText(
            g,
            DescriptionLine1,
            _descriptionFont,
            AppTheme.Colors.TextSecondary,
            AppTheme.Spacing.Huge,
            layout.DescriptionTop
        );

        DrawText(
            g,
            DescriptionLine2,
            _descriptionFont,
            AppTheme.Colors.TextSecondary,
            AppTheme.Spacing.Huge,
            layout.DescriptionTop + DescriptionLineHeight
        );
    }

    private void DrawFooter(Graphics g, BrandLayout layout)
    {
        DrawText(
            g,
            FooterText,
            _footerFont,
            AppTheme.Colors.TextSecondary,
            AppTheme.Spacing.Huge,
            layout.FooterTop
        );
    }

    private void DrawIllustration(Graphics g)
    {
        const float circleSize = 420f;

        float centerX = ClientSize.Width - 100f;
        float centerY = ClientSize.Height - 80f;

        using (var circleBrush = new SolidBrush(AppTheme.Colors.PrimaryLight))
        {
            g.FillEllipse(
                circleBrush,
                centerX - (circleSize / 2f),
                centerY - (circleSize / 2f),
                circleSize,
                circleSize
            );
        }

        var card = new RectangleF(
            centerX - 95.5f,
            centerY - 98f,
            175f,
            140f
        );

        DrawCardShadow(g, card);

        using (GraphicsPath cardPath = CreateRoundedPath(card, 40f, 64f))
        using (var cardBrush = new SolidBrush(AppTheme.Colors.Surface))
        {
            g.FillPath(cardBrush, cardPath);
        }

        var iconBounds = new RectangleF(
            card.X + ((card.Width - 64f) / 2f),
            card.Y + ((card.Height - 64f) / 2f),
            64f,
            64f
        );

        DrawCoffeeLineIcon(g, iconBounds, 3f, AppTheme.Colors.Primary, false);
        DrawPaginationDots(g, centerX - 8f, card.Bottom + 12f);
    }

    private static void DrawLogo(Graphics g, int x, int y)
    {
        using var shadowBrush = new SolidBrush(
            Color.FromArgb(6, AppTheme.Colors.Primary)
        );

        for (int i = 10; i >= 1; i--)
        {
            var shadowRect = new RectangleF(
                x - (i * 0.5f),
                y + 8f - (i * 0.2f),
                AppTheme.Sizes.LogoSize + i,
                AppTheme.Sizes.LogoSize + i
            );

            float radius = AppTheme.Sizes.LogoRadius + (i * 0.5f);
            using GraphicsPath shadowPath = CreateRoundedPath(
                shadowRect,
                radius,
                radius
            );

            g.FillPath(shadowBrush, shadowPath);
        }

        var logoRect = new RectangleF(
            x,
            y,
            AppTheme.Sizes.LogoSize,
            AppTheme.Sizes.LogoSize
        );

        using (GraphicsPath logoPath = CreateRoundedPath(
            logoRect,
            AppTheme.Sizes.LogoRadius,
            AppTheme.Sizes.LogoRadius
        ))
        using (var logoBrush = new SolidBrush(AppTheme.Colors.Primary))
        {
            g.FillPath(logoBrush, logoPath);
        }

        DrawCoffeeLineIcon(
            g,
            new RectangleF(x + 15f, y + 14f, 30f, 30f),
            2f,
            AppTheme.Colors.Background,
            true
        );
    }

    private static void DrawCardShadow(Graphics g, RectangleF card)
    {
        using var shadowBrush = new SolidBrush(
            Color.FromArgb(6, AppTheme.Colors.Primary)
        );

        for (int i = 10; i >= 1; i--)
        {
            var shadowRect = new RectangleF(
                card.X - (i * 0.6f),
                card.Y + 8f - (i * 0.15f),
                card.Width + (i * 1.2f),
                card.Height + (i * 1.2f)
            );

            using GraphicsPath shadowPath = CreateRoundedPath(
                shadowRect,
                40f + (i * 0.6f),
                64f + (i * 0.6f)
            );

            g.FillPath(shadowBrush, shadowPath);
        }
    }

    private static void DrawPaginationDots(
        Graphics g,
        float centerX,
        float centerY
    )
    {
        int[] sizes = { 5, 7, 9, 7, 5 };
        const float gap = 8f;

        float totalWidth = 0f;

        foreach (int size in sizes)
        {
            totalWidth += size;
        }

        totalWidth += gap * (sizes.Length - 1);

        float x = centerX - (totalWidth / 2f);

        using var brush = new SolidBrush(AppTheme.Colors.Primary);

        foreach (int size in sizes)
        {
            g.FillEllipse(
                brush,
                x,
                centerY - (size / 2f),
                size,
                size
            );

            x += size + gap;
        }
    }

    private static void DrawCoffeeLineIcon(
        Graphics g,
        RectangleF bounds,
        float strokeWidth,
        Color color,
        bool drawSteam
    )
    {
        GraphicsState state = g.Save();

        g.TranslateTransform(bounds.X, bounds.Y);

        float scale = Math.Min(bounds.Width, bounds.Height) / 32f;
        g.ScaleTransform(scale, scale);

        using var pen = new Pen(color, strokeWidth / scale)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        g.DrawLine(pen, 5f, 9f, 27f, 9f);

        using (var cup = new GraphicsPath())
        {
            cup.AddLine(6f, 9f, 7f, 22f);
            cup.AddBezier(7f, 22f, 7f, 26f, 25f, 26f, 25f, 22f);
            cup.AddLine(25f, 22f, 26f, 9f);

            g.DrawPath(pen, cup);
        }

        using (var handle = new GraphicsPath())
        {
            handle.AddBezier(26f, 13f, 32f, 13f, 32f, 22f, 25f, 22f);

            g.DrawPath(pen, handle);
        }

        if (drawSteam)
        {
            g.DrawBezier(pen, 12f, 6f, 9f, 3f, 15f, 3f, 12f, 0.5f);
            g.DrawBezier(pen, 19f, 6f, 16f, 3f, 22f, 3f, 19f, 0.5f);
        }

        g.Restore(state);
    }

    private static GraphicsPath CreateRoundedPath(
        RectangleF rect,
        float topRadius,
        float bottomRadius
    )
    {
        var path = new GraphicsPath();

        float maxRadius = Math.Min(rect.Width, rect.Height) / 2f;
        float top = Math.Clamp(topRadius, 0f, maxRadius);
        float bottom = Math.Clamp(bottomRadius, 0f, maxRadius);

        float topDiameter = top * 2f;
        float bottomDiameter = bottom * 2f;

        if (topDiameter > 0f)
        {
            path.AddArc(rect.X, rect.Y, topDiameter, topDiameter, 180f, 90f);
            path.AddArc(
                rect.Right - topDiameter,
                rect.Y,
                topDiameter,
                topDiameter,
                270f,
                90f
            );
        }
        else
        {
            path.AddLine(rect.X, rect.Y, rect.Right, rect.Y);
        }

        if (bottomDiameter > 0f)
        {
            path.AddArc(
                rect.Right - bottomDiameter,
                rect.Bottom - bottomDiameter,
                bottomDiameter,
                bottomDiameter,
                0f,
                90f
            );

            path.AddArc(
                rect.X,
                rect.Bottom - bottomDiameter,
                bottomDiameter,
                bottomDiameter,
                90f,
                90f
            );
        }
        else
        {
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
        }

        path.CloseFigure();

        return path;
    }

    private static void DrawText(
        Graphics g,
        string text,
        Font font,
        Color color,
        int x,
        int y
    )
    {
        TextRenderer.DrawText(
            g,
            text,
            font,
            new Point(x, y),
            color,
            TextFlags
        );
    }

    private static void DrawTrackedText(
        Graphics g,
        string text,
        Font font,
        Color color,
        int x,
        int y,
        float tracking
    )
    {
        float cursor = x;

        foreach (char character in text)
        {
            string value = character.ToString();

            TextRenderer.DrawText(
                g,
                value,
                font,
                new Point((int)Math.Round(cursor), y),
                color,
                TextFlags
            );

            cursor += TextRenderer.MeasureText(
                value,
                font,
                MeasureSize,
                TextFlags
            ).Width + tracking;
        }
    }

    private static float MeasureTrackedWidth(
        string text,
        Font font,
        float tracking
    )
    {
        float width = 0f;

        foreach (char character in text)
        {
            width += TextRenderer.MeasureText(
                character.ToString(),
                font,
                MeasureSize,
                TextFlags
            ).Width + tracking;
        }

        return Math.Max(0f, width - tracking);
    }

    private static int MeasureTextHeight(string text, Font font)
    {
        return TextRenderer.MeasureText(
            text,
            font,
            MeasureSize,
            TextFlags
        ).Height;
    }

    private readonly record struct BrandLayout(
        int ContentTop,
        int TitleTop,
        int TitleLineHeight,
        int DescriptionTop,
        int FooterTop
    );
}
