using NewLife.Imaging;
using NewLife.UI.Rendering;

namespace NewLife.UI.Drawing;

/// <summary>离屏绘制入口：把界面树渲染成图像帧，并可编码为 PNG</summary>
public static class UiRenderer
{
    /// <summary>按给定尺寸与缩放把界面树渲染成新的图像帧</summary>
    /// <param name="root">根元素</param>
    /// <param name="width">逻辑宽度</param>
    /// <param name="height">逻辑高度</param>
    /// <param name="theme">主题，为空时使用浅色主题</param>
    /// <param name="scaling">设备缩放比例</param>
    /// <returns>RGBA32 图像帧，像素尺寸已按缩放放大</returns>
    public static ImageFrame Render(UiElement root, Int32 width, Int32 height, UiTheme? theme = null, Single scaling = 1)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));

        theme ??= UiTheme.CreateLight();
        theme.Fonts ??= UiFontProbe.Detect();
        scaling = scaling <= 0 ? 1 : scaling;

        var host = new Hosting.OffscreenHost(root, new Layout.UiSize(width, height)) { Scaling = scaling };
        host.RunLayout();

        var frame = ImageFrame.Create(
            Math.Max(1, (Int32)Math.Ceiling(width * scaling)),
            Math.Max(1, (Int32)Math.Ceiling(height * scaling)),
            PixelFormat.Rgba32);
        host.Render(frame, theme);
        return frame;
    }

    /// <summary>按给定尺寸把界面树直接渲染成 PNG 字节</summary>
    /// <param name="root">根元素</param>
    /// <param name="width">逻辑宽度</param>
    /// <param name="height">逻辑高度</param>
    /// <param name="theme">主题</param>
    /// <param name="scaling">设备缩放比例</param>
    /// <returns>PNG 字节</returns>
    public static Byte[] RenderToPng(UiElement root, Int32 width, Int32 height, UiTheme? theme = null, Single scaling = 1)
    {
        var frame = Render(root, width, height, theme, scaling);
        return new Imaging.Codecs.PngCodec().Encode(frame);
    }
}
