#if IOS || MACCATALYST
using CoreGraphics;
using Foundation;
using NewLife.Imaging;
using NewLife.UI.Layout;
using UIKit;

namespace NewLife.UI.iOS;

/// <summary>iOS 界面宿主：把界面树渲染成位图并贴到 UIView 层上。
/// 与 Android 宿主保持同一套流程（布局 → 合成 → 位图 → 平台层），
/// 差异只在平台绘图 API</summary>
public class UIViewControllerBase : UIViewController
{
    private NewLife.UI.Hosting.OffscreenHost? _host;

    /// <summary>界面根元素，在 <see cref="ViewDidLoad"/> 中赋值</summary>
    public UiElement? Root { get; set; }

    /// <summary>绘制主题</summary>
    public Rendering.UiTheme Theme { get; set; } = Rendering.UiTheme.CreateLight();

    /// <summary>设备缩放比例，1.0 表示非 Retina</summary>
    public Double Scaling { get; private set; } = 1;

    /// <summary>是否交由平台绘制文字。系统字体若全为 CFF 轮廓，托管渲染器拿不到字形</summary>
    public Boolean UsePlatformText { get; set; }

    /// <inheritdoc/>
    public override void ViewDidLoad()
    {
        base.ViewDidLoad();

        Scaling = UIScreen.MainScreen.Scale;
        if (!Rendering.UiScaling.IsValid(Scaling)) Scaling = 1;
        Theme.Fonts = Rendering.UiFontProbe.Detect();

        // 系统字体中渲染器解析不了轮廓的那部分，需要平台补齐文字
        var platformOnly = Rendering.UiFontProbe.FindPlatformOnlyFonts();
        if (platformOnly.Count > 0) UsePlatformText = true;

        View = new UIImageView { ContentMode = UIViewContentMode.Redraw, BackgroundColor = UIColor.White };
    }

    /// <inheritdoc/>
    public override void ViewDidLayoutSubviews()
    {
        base.ViewDidLayoutSubviews();

        if (Root == null || View == null) return;

        // 尺寸以逻辑像素表达，与 Android 宿主一致
        var size = new UiSize(View.Bounds.Width, View.Bounds.Height);
        if (size.Width <= 0 || size.Height <= 0) return;

        if (_host == null)
        {
            _host = new NewLife.UI.Hosting.OffscreenHost(Root, size) { Scaling = Scaling };
            _host.RunLayout();
        }
        else
        {
            _host.Resize(size);
            _host.RunLayout();
        }

        RenderInto(View);
    }

    /// <summary>把当前界面渲染成位图并贴到目标视图</summary>
    /// <param name="target">目标视图</param>
    public void RenderInto(UIView target)
    {
        if (_host == null || target is not UIImageView imageView) return;

        var width = Rendering.UiScaling.ToPhysical(_host.ClientSize.Width, Scaling);
        var height = Rendering.UiScaling.ToPhysical(_host.ClientSize.Height, Scaling);
        if (width <= 0 || height <= 0) return;

        var frame = ImageFrame.Create(width, height, PixelFormat.Bgra32);
        _host.Render(frame, Theme);
        imageView.Image = ToImage(frame);
        imageView.SetNeedsDisplay();
    }

    /// <summary>把 BGRA 帧转换为平台图像</summary>
    /// <param name="frame">像素帧</param>
    /// <returns>UIImage；转换失败时为 null</returns>
    private static UIImage? ToImage(ImageFrame frame)
    {
        // 帧是 BGRA，CoreGraphics 按 RGBA 解读，先交换红蓝通道
        var pixels = Rendering.UiPixelConvert.SwapRedBlue(frame.ToArray());

        using var data = NSData.FromArray(pixels);
        using var provider = new CGDataProvider(data);
        using var colorSpace = CGColorSpace.CreateDeviceRGB();
        using var image = new CGImage(
            frame.Width, frame.Height, 8, 32, frame.Width * 4,
            colorSpace, CGBitmapFlags.ByteOrder32Big | CGBitmapFlags.PremultipliedLast,
            provider, null, false, CGColorRenderingIntent.Default);

        return image == null ? null : UIImage.FromImage(image, 1, UIImageOrientation.Up);
    }
}

#endif
