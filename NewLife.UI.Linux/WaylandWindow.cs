using NewLife.UI.Layout;

namespace NewLife.UI.Linux;

/// <summary>Wayland 原生窗口：用 xdg-shell 建顶层窗口，通过 wl_shm 共享内存提交像素。
/// 仅支持整数缩放，合成器先显示上一帧内容，适合嵌到无 XWayland 的纯 Wayland 会话</summary>
public sealed class WaylandWindow : IDisposable
{
    private IntPtr _display;
    private IntPtr _registry;
    private IntPtr _compositor;
    private IntPtr _shm;
    private IntPtr _wmBase;
    private IntPtr _surface;
    private IntPtr _xdgSurface;
    private IntPtr _toplevel;
    private IntPtr _frameCallback;
    private IntPtr _buffer;
    private IntPtr _pool;
    private IntPtr _poolData;
    private Int32 _poolSize;
    private Int32 _configured;
    private Boolean _closed;
    private Boolean _disposed;

    /// <summary>xdg-shell 接口版本，取主流合成器都支持的稳定版本</summary>
    private const UInt32 ShellVersion = 1;

    /// <summary>窗口标题</summary>
    public String Title { get; }

    /// <summary>客户区尺寸（逻辑像素）</summary>
    public UiSize ClientSize { get; private set; }

    /// <summary>显示服务器类型，恒为 Wayland</summary>
    public DisplayServer Server => DisplayServer.Wayland;

    /// <summary>是否已拿到合成器下发的尺寸配置，拿到后才可提交缓冲</summary>
    public Boolean IsReady => _display != IntPtr.Zero && _xdgSurface != IntPtr.Zero && _configured > 0;

    /// <summary>合成器是否要求关闭窗口</summary>
    public Boolean IsClosed => _closed;

    /// <summary>实例化 Wayland 窗口</summary>
    /// <param name="title">窗口标题</param>
    /// <param name="width">宽度</param>
    /// <param name="height">高度</param>
    public WaylandWindow(String title, Int32 width = 800, Int32 height = 600)
    {
        Title = title;
        ClientSize = new UiSize(width, height);
    }

    /// <summary>尝试创建窗口；环境缺少 Wayland 会话或合成器不支持 xdg-shell 时返回 false，不抛异常</summary>
    /// <returns>成功为真</returns>
    public Boolean Create()
    {
        if (!WaylandNative.IsAvailable) return false;
        if (DisplayServerProbe.Detect() != DisplayServer.Wayland) return false;

        try
        {
            return CreateCore();
        }
        catch
        {
            Dispose();
            return false;
        }
    }

    private unsafe Boolean CreateCore()
    {
        _display = WaylandNative.Connect();
        if (_display == IntPtr.Zero) return false;

        _registry = WaylandNative.GetRegistry(_display);
        if (_registry == IntPtr.Zero) return false;

        // 注册表枚举必须与 GetRegistry 同一个连接，才能收到 global 事件
        var globals = WaylandRegistry.Bind(_registry, _display, ["wl_compositor", "wl_shm", "xdg_wm_base"]);
        if (!globals.TryGetValue("wl_compositor", out var compositorGlobal)) return false;
        if (!globals.TryGetValue("wl_shm", out var shmGlobal)) return false;
        if (!globals.TryGetValue("xdg_wm_base", out var wmBaseGlobal)) return false;

        // 注册表绑定：wl_compositor / wl_shm 由 libwayland 导出描述符，xdg_wm_base 用自建描述符
        _compositor = WaylandNative.Bind(_registry, compositorGlobal.Name, "wl_compositor", Math.Min(compositorGlobal.Version, 4));

        _shm = WaylandNative.Bind(_registry, shmGlobal.Name, "wl_shm", Math.Min(shmGlobal.Version, 1));

        _wmBase = WaylandNative.Bind(_registry, wmBaseGlobal.Name, "xdg_wm_base", Math.Min(wmBaseGlobal.Version, ShellVersion));

        if (_compositor == IntPtr.Zero || _shm == IntPtr.Zero || _wmBase == IntPtr.Zero) return false;

        // 注册表代理在用完后仍可能收到 late global 事件，先挂一个空监听器，避免库按空 types 解析出错
        WaylandNative.SetListener(_registry, WaylandNative.ListenerKind.RegistryGlobal);



        WaylandNative.SetListener(_wmBase, WaylandNative.ListenerKind.WmBasePing);
        WaylandNative.Roundtrip(_display);

        _surface = WaylandNative.CreateSurface(_compositor);
        if (_surface == IntPtr.Zero) return false;

        _xdgSurface = WaylandNative.Marshal(_wmBase, 2, "xdg_surface", ShellVersion, _surface);
        if (_xdgSurface == IntPtr.Zero) return false;

        _toplevel = WaylandNative.Marshal(_xdgSurface, 1, "xdg_toplevel", ShellVersion, IntPtr.Zero);
        if (_toplevel == IntPtr.Zero) return false;

        WaylandNative.SetListener(_xdgSurface, WaylandNative.ListenerKind.XdgSurfaceConfigure);
        WaylandNative.SetListener(_toplevel, WaylandNative.ListenerKind.ToplevelConfigure);

        WaylandNative.SetTitle(_toplevel, Title);
        WaylandNative.CommitSurface(_surface);

        // create 阶段只等一次配置：合成器下发首帧尺寸后才能分配缓冲
        WaitConfigure(1000);
        if (_configured == 0) return false;

        AllocateBuffer((Int32)ClientSize.Width, (Int32)ClientSize.Height);
        return IsReady;
    }

    /// <summary>把整帧像素提交给合成器；尺寸变化会自动重建共享内存缓冲</summary>
    /// <param name="frame">BGRA 帧</param>
    /// <returns>提交成功为真</returns>
    public unsafe Boolean Present(NewLife.Imaging.ImageFrame frame)
    {
        if (frame == null || _display == IntPtr.Zero || _xdgSurface == IntPtr.Zero || _configured == 0) return false;

        if (frame.Width != (Int32)ClientSize.Width || frame.Height != (Int32)ClientSize.Height)
        {
            ClientSize = new UiSize(frame.Width, frame.Height);
            AllocateBuffer(frame.Width, frame.Height);
        }

        if (_buffer == IntPtr.Zero || _poolData == IntPtr.Zero) return false;

        var source = frame.ToArray();
        var target = new Span<Byte>((void*)_poolData, System.Math.Min(_poolSize, frame.Width * frame.Height * 4));
        var bytes = System.Math.Min(source.Length, target.Length);
        source.AsSpan(0, bytes).CopyTo(target);

        WaylandNative.DamageBuffer(_surface, 0, 0, frame.Width, frame.Height);
        WaylandNative.AttachBuffer(_surface, _buffer, 0, 0);
        WaylandNative.CommitSurface(_surface);
        WaylandNative.Roundtrip(_display);
        return true;
    }

    /// <summary>派发待处理事件，用于让点击/关闭等交互得到响应</summary>
    /// <returns>派发到的消息数</returns>
    public Int32 Dispatch() => _display == IntPtr.Zero ? 0 : WaylandNative.DispatchPending(_display);

    private void WaitConfigure(Int32 milliseconds)
    {
        var limit = Environment.TickCount64 + milliseconds;
        while (_configured == 0 && Environment.TickCount64 < limit && _display != IntPtr.Zero)
        {
            WaylandNative.DispatchPending(_display);
            if (!WaylandNative.Roundtrip(_display)) break;
        }
    }

    private void AllocateBuffer(Int32 width, Int32 height)
    {
        if (_shm == IntPtr.Zero || width <= 0 || height <= 0) return;

        ReleaseBuffer();

        var stride = width * 4;
        _poolSize = stride * height;
        _poolData = WaylandNative.CreateShmBuffer(_display, _shm, width, height, stride, out _pool, out _buffer);
    }

    private void ReleaseBuffer()
    {
        if (_buffer != IntPtr.Zero) WaylandNative.DestroyProxy(_buffer);
        if (_pool != IntPtr.Zero) WaylandNative.DestroyProxy(_pool);
        _buffer = IntPtr.Zero;
        _pool = IntPtr.Zero;
        _poolData = IntPtr.Zero;
        _poolSize = 0;
    }

    /// <summary>推送一次合成器事件，返回是否有关闭请求</summary>
    internal void NotifyConfigured() => _configured++;

    /// <summary>标记合成器请求关闭</summary>
    internal void NotifyClosed() => _closed = true;

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        ReleaseBuffer();
        if (_frameCallback != IntPtr.Zero) WaylandNative.DestroyProxy(_frameCallback);
        if (_toplevel != IntPtr.Zero) WaylandNative.DestroyProxy(_toplevel);
        if (_xdgSurface != IntPtr.Zero) WaylandNative.DestroyProxy(_xdgSurface);
        if (_surface != IntPtr.Zero) WaylandNative.DestroySurface(_surface);
        if (_wmBase != IntPtr.Zero) WaylandNative.DestroyProxy(_wmBase);
        if (_shm != IntPtr.Zero) WaylandNative.DestroyProxy(_shm);
        if (_compositor != IntPtr.Zero) WaylandNative.DestroyProxy(_compositor);
        if (_registry != IntPtr.Zero) WaylandNative.DestroyProxy(_registry);
        if (_display != IntPtr.Zero) WaylandNative.Disconnect(_display);

        _frameCallback = _toplevel = _xdgSurface = _surface = IntPtr.Zero;
        _wmBase = _shm = _compositor = _registry = IntPtr.Zero;
        _display = IntPtr.Zero;
    }
}
