using NewLife.UI.Layout;

namespace NewLife.UI.Linux;

/// <summary>Linux 窗口抽象：按探测到的显示服务器选择具体实现。
/// 本轮只有 X11 骨架可用；Wayland 仅保留探测与分流，真实实现列在功能清单待办</summary>
public sealed class LinuxWindow : IDisposable
{
    private IntPtr _display;
    private UInt64 _window;
    private Boolean _disposed;

    /// <summary>窗口标题</summary>
    public String Title { get; }

    /// <summary>客户区尺寸</summary>
    public UiSize ClientSize { get; private set; }

    /// <summary>显示服务器类型</summary>
    public DisplayServer Server { get; private set; }

    /// <summary>X11 是否就绪</summary>
    public Boolean IsReady => _display != IntPtr.Zero && _window != 0;

    /// <summary>实例化 Linux 窗口</summary>
    /// <param name="title">窗口标题</param>
    /// <param name="width">宽度</param>
    /// <param name="height">高度</param>
    public LinuxWindow(String title, Int32 width = 800, Int32 height = 600)
    {
        Title = title;
        ClientSize = new UiSize(width, height);
        Server = DisplayServerProbe.Detect();
    }

    /// <summary>尝试创建窗口；环境缺少显示服务器或库时返回 false，不抛异常</summary>
    /// <returns>成功为真</returns>
    public Boolean Create()
    {
        if (Server != DisplayServer.X11 && Server != DisplayServer.Wayland) return false;
        if (!X11Native.IsAvailable) return false;

        // Wayland 会话下先走 XWayland；原生 Wayland 实现尚未提供
        _display = X11Native.XOpenDisplay(null);
        if (_display == IntPtr.Zero) return false;

        var screen = X11Native.XDefaultScreen(_display);
        var root = X11Native.XRootWindow(_display, screen);
        _window = X11Native.XCreateSimpleWindow(_display, root, 0, 0, (UInt32)ClientSize.Width, (UInt32)ClientSize.Height,
            0, 0, 0xFFFFFF);
        if (_window == 0) return false;

        X11Native.XStoreName(_display, _window, Title);
        X11Native.XMapWindow(_display, _window);
        X11Native.XFlush(_display);
        return true;
    }

    /// <summary>释放显示连接与窗口</summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (_display != IntPtr.Zero)
        {
            if (_window != 0) X11Native.XDestroyWindow(_display, _window);
            X11Native.XCloseDisplay(_display);
            _display = IntPtr.Zero;
            _window = 0;
        }
    }
}
