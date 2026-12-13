using Android.Graphics;
using NewLife.Imaging;
using NewLife.Imaging.Rendering;
using NewLife.UI.Rendering;

namespace NewLife.UI.Android;

/// <summary>用系统字体栅格化字形，补上本机字体不支持的轮廓类型。
/// 部分系统的中文字体是 CFF 轮廓，托管解析器只支持 TrueType；此时改由平台栅格化，
/// 保持同一套字体集合与回退规则，界面层无需感知差异</summary>
public static class AndroidFontPixels
{
    /// <summary>判断字符能否由给定字体绘制：托管字体收录即视为可绘制</summary>
    /// <param name="font">托管字体</param>
    /// <param name="codePoint">Unicode 码点</param>
    /// <returns>可绘制为真</returns>
    public static Boolean CanRender(RenderFont? font, Int32 codePoint) => font != null && font.GetGlyphIndex(codePoint) > 0;

    /// <summary>用系统字体把单个字符栅格化成位图</summary>
    /// <param name="text">待绘制文本，通常为单字符</param>
    /// <param name="size">字号，逻辑像素</param>
    /// <returns>位图；绘制失败时返回 null</returns>
    public static Bitmap? Rasterize(String text, Double size)
    {
        if (text.IsNullOrEmpty() || size <= 0) return null;

        var pixelSize = (Single)Math.Round(size);
        using var paint = new Paint(PaintFlags.AntiAlias);
        paint.SetTypeface(Typeface.Create(Typeface.Default, TypefaceStyle.Normal)!);
        paint.TextSize = pixelSize;

        var width = (Int32)Math.Ceiling(paint.MeasureText(text)) + 2;
        var metrics = paint.GetFontMetrics();
        var height = (Int32)Math.Ceiling(metrics!.Descent - metrics.Ascent) + 2;
        if (width <= 0 || height <= 0) return null;

        var bitmap = Bitmap.CreateBitmap(width, height, Bitmap.Config.Argb8888!);
        if (bitmap == null) return null;

        using (var canvas = new Canvas(bitmap))
        {
            canvas.DrawText(text, 1, 1 - metrics.Ascent, paint);
        }

        return bitmap;
    }
}
