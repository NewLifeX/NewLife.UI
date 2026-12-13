using Android.App;
using Android.Graphics;
using Android.Content.PM;
using Android.Views;
using NewLife.Imaging;
using NewLife.UI.Layout;

namespace NewLife.UI.Android;

/// <summary>Android 界面活动：承载一个 NewLife.UI 界面树，把 Surface 绘制回调接到渲染器。
/// 继承 AppCompatActivity 以获得系统暗色主题、返回栈与生命周期兼容性</summary>
[Activity(Label = "NewLife.UI", MainLauncher = false,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden)]
public class UIApplicationActivity : Activity, ISurfaceHolderCallback
{
    private NewLife.UI.Hosting.OffscreenHost? _host;
    private readonly Object _sync = new();
    private Boolean _attached;

    /// <summary>界面根元素，子类在 <see cref="OnCreate"/> 中设置后置空即可触发重绘</summary>
    public UiElement? Root { get; set; }

    /// <summary>绘制主题</summary>
    public Rendering.UiTheme Theme { get; set; } = Rendering.UiTheme.CreateLight();

    /// <summary>设备缩放比例，1.0 表示 160 dpi</summary>
    public Double Scaling { get; private set; } = 1;

    /// <summary>系统字体中托管渲染器无法解析轮廓的那部分，需要平台栅格化</summary>
    public IReadOnlyList<String> PlatformOnlyFonts { get; private set; } = [];

    /// <summary>是否交由平台绘制文字。系统字体全是 CFF 轮廓时必须开启，否则中文显示为方框</summary>
    public Boolean UsePlatformText { get; set; }

    /// <inheritdoc/>
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        Scaling = Resources?.DisplayMetrics?.Density ?? 1;

        // 移动端没有桌面字体目录，必须显式探测系统字体，否则文字不显示
        Theme.Fonts = Rendering.UiFontProbe.Detect();

        // 系统唯一的中文字体若是 CFF 轮廓，托管渲染器拿不到字形，改由平台栅格化补齐
        PlatformOnlyFonts = Rendering.UiFontProbe.FindPlatformOnlyFonts();
        if (PlatformOnlyFonts.Count > 0) UsePlatformText = true;

        var surface = new SurfaceView(this);
        surface.Holder?.AddCallback(this);
        SetContentView(surface);
    }

    /// <inheritdoc/>
    public void SurfaceCreated(ISurfaceHolder holder) => _attached = true;

    /// <inheritdoc/>
    public void SurfaceChanged(ISurfaceHolder holder, Format format, Int32 width, Int32 height)
    {
        if (Root == null) return;

        lock (_sync)
        {
            // 尺寸以逻辑像素表达，界面层按 Scaling 换算到物理像素；Android 的 Surface 报物理像素
            var size = new UiSize(Rendering.UiScaling.ToLogical(width, Scaling), Rendering.UiScaling.ToLogical(height, Scaling));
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

            RenderTo(holder, width, height);
        }
    }

    /// <inheritdoc/>
    public void SurfaceDestroyed(ISurfaceHolder holder) => _attached = false;

    /// <summary>把当前界面绘制到 Surface 的位图缓冲</summary>
    /// <param name="holder">Surface 持有者</param>
    /// <param name="width">物理像素宽度</param>
    /// <param name="height">物理像素高度</param>
    public void RenderTo(ISurfaceHolder holder, Int32 width, Int32 height)
    {
        if (_host == null || !_attached) return;

        var canvas = holder.LockCanvas();
        if (canvas == null) return;

        try
        {
            var frame = ImageFrame.Create(width, height, NewLife.Imaging.PixelFormat.Bgra32);
            _host.Render(frame, Theme);

            // 帧是 BGRA，Android 位图按 ARGB 解读，需先转成 RGBA 字节序
            using var bitmap = Bitmap.CreateBitmap(width, height, Bitmap.Config.Argb8888!);
            var pixels = frame.ToArray();
            for (var i = 0; i + 3 < pixels.Length; i += 4)
            {
                (pixels[i], pixels[i + 2]) = (pixels[i + 2], pixels[i]);
            }
            bitmap.CopyPixelsFromBuffer(Java.Nio.ByteBuffer.Wrap(pixels)!);
            canvas.DrawBitmap(bitmap, 0, 0, null);

            // 系统字体轮廓托管渲染器解析不了时，文字改由平台绘制，避免整片方框
            if (UsePlatformText) DrawTextOverlay(canvas, Scaling);
        }
        finally
        {
            holder.UnlockCanvasAndPost(canvas);
        }
    }

    /// <summary>用平台字体把界面中的文字重绘一遍，覆盖掉托管渲染器留下的缺字形方框</summary>
    /// <param name="canvas">目标画布</param>
    /// <param name="scaling">逻辑像素到物理像素的比例</param>
    private void DrawTextOverlay(Canvas canvas, Double scaling)
    {
        foreach (var (text, left, top, size, color, background) in TextItems())
        {
            if (text.IsNullOrEmpty()) continue;

            using var paint = new Paint(PaintFlags.AntiAlias);
            paint.SetTypeface(Typeface.Create(Typeface.Default, TypefaceStyle.Normal)!);
            paint.TextSize = (Single)(size * scaling);
            paint.Color = color;

            // 先抹掉托管渲染留下的缺字形方框，再写字
            if (background != null)
            {
                using var eraser = new Paint();
                eraser.Color = background.Value;
                var width = paint.MeasureText(text);
                var metrics = paint.GetFontMetrics()!;
                canvas.DrawRect(
                    (Single)(left * scaling) - 2,
                    (Single)(top * scaling) + metrics.Ascent - 2,
                    (Single)(left * scaling) + width + 2,
                    (Single)(top * scaling) + metrics.Descent + 2,
                    eraser);
            }

            canvas.DrawText(text, (Single)(left * scaling), (Single)(top * scaling), paint);
        }
    }

    /// <summary>枚举界面树中被支持绘制文字的控件，返回文本、位置、字号、颜色与底色</summary>
    /// <returns>待绘制文本项</returns>
    private IEnumerable<(String Text, Double Left, Double Top, Double Size, Color Color, Color? Background)> TextItems()
    {
        if (Root == null) yield break;

        var white = new Color(255, 255, 255, 255);
        foreach (var element in Walk(Root))
        {
            var bounds = element.GetBoundsInWindow();
            switch (element)
            {
                case NewLife.UI.Controls.Label label when !label.Text.IsNullOrEmpty():
                    yield return (label.Text!, bounds.X, bounds.Y + (bounds.Height - label.FontSize) / 2, label.FontSize, ToAndroidColor(label.Foreground), white);
                    break;
                case NewLife.UI.Controls.Button button when !button.Content.IsNullOrEmpty():
                    yield return (button.Content!, bounds.X + 12, bounds.Y + (bounds.Height - 14) / 2, 14, ToAndroidColor(button.Foreground), white);
                    break;
                case NewLife.UI.Controls.ListBoxItem item when !item.Text.IsNullOrEmpty():
                    yield return (item.Text!, bounds.X + 8, bounds.Y + (bounds.Height - 14) / 2, 14, new Color(32, 32, 32, 255), white);
                    break;
                case NewLife.UI.Controls.TextBox box when !box.Text.IsNullOrEmpty():
                    yield return (box.Text!, bounds.X + 8, bounds.Y + (bounds.Height - box.FontSize) / 2, box.FontSize, ToAndroidColor(box.Foreground), white);
                    break;
            }
        }
    }

    private static IEnumerable<UiElement> Walk(UiElement element)
    {
        yield return element;
        foreach (var child in element.Children)
        {
            foreach (var item in Walk(child)) yield return item;
        }
    }

    private static Color ToAndroidColor(NewLife.Imaging.Drawing.ImageColor? color) =>
        color == null ? new Color(0, 0, 0, 255) : new Color(color.Value.R, color.Value.G, color.Value.B, color.Value.A);
}
