#if !WINDOWS
using NewLife.Imaging;
using NewLife.Imaging.Codecs;
using NewLife.UI.Hosting;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using NewLife.UI.Linux;

namespace NewLife.UI.Samples;

/// <summary>Linux 统一样例：优先原生 Wayland 窗口，其次 X11（含 XWayland）；没有图形会话时退化为单帧截图。
/// 界面树、事件转发与重绘逻辑与 Windows 完全相同，窗口后端只负责建窗、转发事件与贴图</summary>
internal static class LinuxDemo
{
    /// <summary>运行样例</summary>
    /// <param name="showcase">统一样例界面</param>
    /// <param name="size">客户区尺寸</param>
    /// <param name="once">是否只渲染一帧后退出</param>
    /// <param name="pngPath">截图输出路径，可为空</param>
    /// <returns>退出码</returns>
    public static Int32 Run(Showcase showcase, UiSize size, Boolean once, String? pngPath)
    {
        var theme = showcase.CreateTheme();

        // 纯截图模式与无图形会话都走同一帧渲染，CI 据此校验"界面树 → 像素"
        if (once) return RenderFrame(showcase, size, theme, pngPath);

        var server = DisplayServerProbe.Detect();
        Console.WriteLine($"display-server={server}");
        if (server == DisplayServer.Wayland && RunWayland(showcase, size, theme)) return 0;
        if (server is DisplayServer.Wayland or DisplayServer.X11 && RunX11(showcase, size, theme)) return 0;

        Console.WriteLine("no usable window back-end, rendering one frame");
        return RenderFrame(showcase, size, theme, pngPath);
    }

    private static Boolean RunWayland(Showcase showcase, UiSize size, Rendering.UiTheme theme)
    {
        // 没有 Wayland 会话时连接失败属预期情况，不抛异常
        using var window = new WaylandWindow("NewLife.UI 统一样例", (Int32)size.Width, (Int32)size.Height);
        if (!window.Create()) return false;

        using var host = new InteractiveUiHost(showcase.Root, window.ClientSize, theme);
        WireTheme(host, showcase);
        host.SetScaling(1);

        // 合成器改尺寸时重排并重绘
        window.ClientSizeChanged += (s, e) =>
        {
            host.Resize(e);
            Present(host, window);
        };

        // 每类输入都整窗重绘：回调可能改动其他控件（计数、选中、换肤），局部脏区容易漏
        window.Pointer += (s, e) =>
        {
            var type = e.Message switch
            {
                WaylandWindow.Messages.MouseDown => UiInputEventType.PointerDown,
                WaylandWindow.Messages.MouseUp => UiInputEventType.PointerUp,
                _ => UiInputEventType.PointerMove,
            };
            host.Dispatch(UiInputEvent.Pointer(type, e.X, e.Y, UiPointerButton.Left));
            host.RequestLayout();
            Present(host, window);
        };
        window.Wheel += (s, e) =>
        {
            host.Dispatch(UiInputEvent.Pointer(UiInputEventType.Wheel, e.X, e.Y, UiPointerButton.None, e.Delta));
            host.RequestLayout();
            Present(host, window);
        };
        window.Keyboard += (s, e) =>
        {
            var key = e.KeyCode;
            var text = e.Message == WaylandWindow.Messages.Char ? ((Char)e.KeyCode).ToString() : null;
            var type = e.Message switch
            {
                WaylandWindow.Messages.KeyDown => UiInputEventType.KeyDown,
                WaylandWindow.Messages.Char => UiInputEventType.TextInput,
                _ => UiInputEventType.KeyUp,
            };
            host.Dispatch(UiInputEvent.Key(type, key, text, e.Shift, e.Control));
            host.RequestLayout();
            Present(host, window);
        };

        // 首帧在输入设备挂好之后提交，合成器收到带缓冲的 commit 才会真正显示窗口
        Present(host, window);
        Console.WriteLine($"wayland window ready, {window.ClientSize.Width}x{window.ClientSize.Height}");
        window.Run();
        Console.WriteLine($"clicks={showcase.Clicks} dark={showcase.IsDark}");
        return true;
    }

    private static Boolean RunX11(Showcase showcase, UiSize size, Rendering.UiTheme theme)
    {
        // X11 只能在有 X 服务器时建窗；Wayland 会话里的 XWayland 同样可用
        using var window = new X11Window("NewLife.UI 统一样例", (Int32)size.Width, (Int32)size.Height);
        if (!window.Create()) return false;

        using var host = new InteractiveUiHost(showcase.Root, window.ClientSize, theme);
        WireTheme(host, showcase);

        window.ClientSizeChanged += (s, e) =>
        {
            host.Resize(e);
            Present(host, window);
        };
        window.Pointer += (s, e) =>
        {
            var type = e.Message switch
            {
                X11Window.Messages.MouseDown => UiInputEventType.PointerDown,
                X11Window.Messages.MouseUp => UiInputEventType.PointerUp,
                _ => UiInputEventType.PointerMove,
            };
            host.Dispatch(UiInputEvent.Pointer(type, e.X, e.Y, UiPointerButton.Left));
            host.RequestLayout();
            Present(host, window);
        };
        window.Wheel += (s, e) =>
        {
            host.Dispatch(UiInputEvent.Pointer(UiInputEventType.Wheel, e.X, e.Y, UiPointerButton.None, e.Delta));
            host.RequestLayout();
            Present(host, window);
        };
        window.Keyboard += (s, e) =>
        {
            // 窗口已把按键与字符拆成两条消息：按键给控件做退格/方向导航，字符给输入框落文本
            var type = e.Message switch
            {
                X11Window.Messages.KeyDown => UiInputEventType.KeyDown,
                X11Window.Messages.Char => UiInputEventType.TextInput,
                _ => UiInputEventType.KeyUp,
            };
            var text = e.Message == X11Window.Messages.Char ? ((Char)e.KeyCode).ToString() : null;
            host.Dispatch(UiInputEvent.Key(type, e.KeyCode, text, e.Shift, e.Control));
            host.RequestLayout();
            Present(host, window);
        };

        // 曝光事件表示窗口需要重画，指针与键盘只触发界面响应；两者都走同一条"重排 + 重绘 + 贴图"路径
        window.RedrawRequested += (s, e) =>
        {
            host.RequestLayout();
            Present(host, window);
        };

        Present(host, window);
        Console.WriteLine($"x11 window ready, {window.ClientSize.Width}x{window.ClientSize.Height}");
        window.Run();
        Console.WriteLine($"clicks={showcase.Clicks} dark={showcase.IsDark}");
        return true;
    }

    private static void WireTheme(InteractiveUiHost host, Showcase showcase) =>
        showcase.ThemeButton.Click += (s, e) =>
        {
            host.Theme = showcase.ToggleTheme();
            host.RequestLayout();
        };

    private static void Present(InteractiveUiHost host, WaylandWindow window)
    {
        var frame = host.Update();
        if (frame != null) window.Present(frame);
    }

    private static void Present(InteractiveUiHost host, X11Window window)
    {
        var frame = host.Update();
        if (frame != null) window.Present(frame);
    }

    private static Int32 RenderFrame(Showcase showcase, UiSize size, Rendering.UiTheme theme, String? pngPath)
    {
        using var host = new InteractiveUiHost(showcase.Root, size, theme);
        var frame = host.Update();
        if (frame == null) return 1;

        if (pngPath != null)
        {
            var dir = Path.GetDirectoryName(Path.GetFullPath(pngPath));
            if (dir != null) Directory.CreateDirectory(dir);
            File.WriteAllBytes(pngPath, new PngCodec().Encode(frame));
            Console.WriteLine($"png {frame.Width}x{frame.Height} saved to {Path.GetFullPath(pngPath)}");
        }

        Console.WriteLine($"offscreen {frame.Width}x{frame.Height}");
        return 0;
    }
}
#endif
