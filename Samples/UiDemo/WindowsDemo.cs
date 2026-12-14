#if WINDOWS
using NewLife.Imaging;
using NewLife.Imaging.Codecs;
using NewLife.UI.Hosting;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using NewLife.UI.Windows;
#endif

namespace NewLife.UI.Samples;

#if WINDOWS
/// <summary>Windows 统一样例：Win32 窗口 + 交互宿主。窗口只转发消息，布局、合成与重绘都由宿主完成</summary>
internal static class WindowsDemo
{
    /// <summary>由窗口决定是否使用 Direct2D；D2D 呈现器与 GDI 呈现器都支持，默认交给窗口按系统能力选择</summary>
    public static Boolean UseDirect2D { get; set; } = true;

    /// <summary>运行样例</summary>
    /// <param name="showcase">统一样例界面</param>
    /// <param name="size">客户区尺寸</param>
    /// <param name="once">是否只渲染一帧后退出</param>
    /// <param name="pngPath">截图输出路径，可为空</param>
    /// <returns>退出码</returns>
    public static Int32 Run(Showcase showcase, UiSize size, Boolean once, String? pngPath)
    {
        if (!WindowsCapabilities.IsWindows) return 2;

        using var window = new Win32Window("NewLife.UI 统一样例", (Int32)size.Width, (Int32)size.Height)
        {
            // 界面自行铺满整窗，跳过系统擦除避免闪烁
            SuppressEraseBackground = true,
            UseDirect2D = UseDirect2D,
            MinWidth = Program.MinWidth,
            MinHeight = Program.MinHeight,
        };
        if (!window.Create())
        {
            Console.WriteLine("Create window failed.");
            return 1;
        }

        // 建窗期间系统已经触发过 WM_SIZE，订阅在此之前建立不了，
        // 所以用窗口当前的客户区创建宿主，避免首帧按旧尺寸布局留下残影
        using var host = new InteractiveUiHost(showcase.Root, window.ClientSize, showcase.CreateTheme());
        host.SetScaling(window.Scaling);

        window.ClientSizeChanged += (s, e) => host.Resize(e);
        // 换到不同 DPI 的显示器：重新设缩放并重排，状态栏同步显示当前缩放
        window.DpiChanged += (s, e) =>
        {
            host.SetScaling(window.Scaling);
            showcase.Scaling = window.Scaling;
            showcase.SyncScaling();
            host.RequestLayout();
        };
        showcase.Scaling = window.Scaling;

        // 窗口只提供画布：每次重绘都在 Paint 回调里让宿主驱动一次布局与合成，再把帧贴回去。
        // 界面自行铺满整窗，所以只需把帧交给呈现器，不需要在回调里再画
        window.Paint += (s, frame) =>
        {
            // 先合成，再按本次是否为局部重绘决定回贴范围：布局变化、圆角阴影外扩都整帧回贴
            host.Update(frame);
            if (!host.DirtyUnsafe && !host.DirtyRegion.IsEmpty)
            {
                var left = (Int32)Math.Floor(host.DirtyRegion.X * host.Scaling);
                var top = (Int32)Math.Floor(host.DirtyRegion.Y * host.Scaling);
                var right = (Int32)Math.Ceiling(host.DirtyRegion.Right * host.Scaling);
                var bottom = (Int32)Math.Ceiling(host.DirtyRegion.Bottom * host.Scaling);
                window.PaintTile = (frame, left, top, right, bottom);
            }
        };
        window.Pointer += (s, e) => OnPointer(window, host, e.X, e.Y, e.Message);
        window.Wheel += (s, e) =>
        {
            host.Dispatch(UiInputEvent.Pointer(UiInputEventType.Wheel, e.X, e.Y, UiPointerButton.None, e.Delta));
            window.Invalidate();
        };
        window.Keyboard += (s, e) => OnKeyboard(window, host, e.Message, e.KeyCode, e.Shift, e.Control);

        // 主题按钮需要接入宿主主题，点击后整窗换肤
        showcase.ThemeButton.Click += (s, e) =>
        {
            host.Theme = showcase.ToggleTheme();
            host.RequestLayout();
        };

        if (once)
        {
            // 建窗后客户区尺寸才最终确定（DPI 换算在窗口过程里完成），先按实际尺寸重新布局再出帧
            host.RequestLayout();
            var frame = host.Update();
            var result = frame == null ? 1 : SavePng(frame, pngPath);
            Console.WriteLine($"presenter={window.PresenterName} scaling={window.Scaling:F2} clicks={showcase.Clicks}");
            return result;
        }
        window.Invalidate();
        window.Run();
        Console.WriteLine($"clicks={showcase.Clicks} dark={showcase.IsDark}");
        return 0;
    }


    private static void OnPointer(Win32Window window, InteractiveUiHost host, Double x, Double y, Int32 message)
    {
        var type = message switch
        {
            WindowMessages.WM_LBUTTONDOWN or WindowMessages.WM_RBUTTONDOWN => UiInputEventType.PointerDown,
            WindowMessages.WM_LBUTTONUP or WindowMessages.WM_RBUTTONUP => UiInputEventType.PointerUp,
            _ => UiInputEventType.PointerMove,
        };

        var button = message is WindowMessages.WM_RBUTTONDOWN or WindowMessages.WM_RBUTTONUP ? UiPointerButton.Right : UiPointerButton.Left;
        host.Dispatch(UiInputEvent.Pointer(type, x, y, button));

        // 点击可能触发回调（计数、换主题、列表选中），这些变化不一定落在指针元素自身的矩形里，整窗重绘最稳
        host.RequestLayout();
        window.Invalidate();
    }

    private static void OnKeyboard(Win32Window window, InteractiveUiHost host, Int32 message, Int32 keyCode, Boolean shift, Boolean control)
    {
        var e = message switch
        {
            // 输入法提交的字符随 WM_CHAR 到达，直接转成文本输入交给焦点元素；控制字符不进入文本
            WindowMessages.WM_CHAR => UiInputEvent.Key(UiInputEventType.TextInput, keyCode, keyCode is >= 0x20 and < 0x10000 ? ((Char)keyCode).ToString() : null, shift, control),
            WindowMessages.WM_KEYUP => UiInputEvent.Key(UiInputEventType.KeyUp, keyCode, null, shift, control),
            _ => UiInputEvent.Key(UiInputEventType.KeyDown, keyCode, null, shift, control),
        };

        // 控制字符（退格、回车）由 KeyDown 负责，不额外当文本插入
        if (e.Type == UiInputEventType.TextInput && e.Text == null) return;

        // 键盘引起的变化可能跨多个控件（焦点框、文本框内容），整窗重绘最稳，避免局部脏区漏掉内容变化
        host.Dispatch(e);
        host.RequestLayout();
        window.Invalidate();
    }


    /// <summary>把当前帧保存为 PNG，供文档与 CI 校验</summary>
    private static Int32 SavePng(ImageFrame frame, String? path)
    {
        path ??= Path.Combine("Bin", "ui-demo.png");
        var dir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (dir != null) Directory.CreateDirectory(dir);

        File.WriteAllBytes(path, new PngCodec().Encode(frame));
        Console.WriteLine($"png {frame.Width}x{frame.Height} saved to {Path.GetFullPath(path)}");
        return 0;
    }
}
#endif
