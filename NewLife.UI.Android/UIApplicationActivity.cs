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

    /// <inheritdoc/>
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        Scaling = Resources?.DisplayMetrics?.Density ?? 1;

        // 移动端没有桌面字体目录，必须显式探测系统字体，否则文字不显示
        Theme.Fonts = Rendering.UiFontProbe.Detect();
        global::Android.Util.Log.Info("NewLife.UI", $"ttc faces={Rendering.UiFontLibrary.CountFaces("/system/fonts/NotoSansCJK-Regular.ttc")} fonts={(Theme.Fonts == null ? -1 : Theme.Fonts.Fonts.Count)} cn={Rendering.UiFontProbe.HasChineseGlyphPublic("/system/fonts/NotoSansCJK-Regular.ttc")}");
        var probe = Rendering.UiFontLibrary.LoadFace("/system/fonts/NotoSansCJK-Regular.ttc", 0, 14);
        global::Android.Util.Log.Info("NewLife.UI", $"face0={(probe == null ? "null:" + Rendering.UiFontLibrary.LastError : probe.Font.FamilyName + "/" + probe.Font.GlyphCount + "/中" + probe.Font.GetGlyphIndex('中'))}");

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
            // 尺寸以逻辑像素表达，界面层按 Scaling 换算到物理像素
            var size = new UiSize(width / Scaling, height / Scaling);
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
                        global::Android.Util.Log.Info("NewLife.UI", $"render {width}x{height} scale={Scaling} fonts={(Theme.Fonts == null ? "null" : Theme.Fonts.Fonts.Count.ToString())} names={String.Join(",", Theme.Fonts?.Fonts.Select(f => f.ToString()) ?? [])}");

            // 帧是 BGRA，Android 位图按 ARGB 解读，需先转成 RGBA 字节序
            using var bitmap = Bitmap.CreateBitmap(width, height, Bitmap.Config.Argb8888!);
            var pixels = frame.ToArray();
            for (var i = 0; i + 3 < pixels.Length; i += 4)
            {
                (pixels[i], pixels[i + 2]) = (pixels[i + 2], pixels[i]);
            }
            bitmap.CopyPixelsFromBuffer(Java.Nio.ByteBuffer.Wrap(pixels)!);
            canvas.DrawBitmap(bitmap, 0, 0, null);
        }
        finally
        {
            holder.UnlockCanvasAndPost(canvas);
        }
    }
}
