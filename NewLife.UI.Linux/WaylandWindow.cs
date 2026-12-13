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
    private IntPtr _seat;
    private IntPtr _pointer;
    private IntPtr _keyboard;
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

    /// <summary>客户区尺寸变化事件，参数为新尺寸（逻辑像素）</summary>
    public event EventHandler<UiSize>? ClientSizeChanged;

    /// <summary>鼠标事件，参数为（逻辑坐标，事件类型）</summary>
    public event EventHandler<(Double X, Double Y, Int32 Message)>? Pointer;

    /// <summary>滚轮事件，参数为（逻辑坐标，滚动增量）；正数向下</summary>
    public event EventHandler<(Double X, Double Y, Double Delta)>? Wheel;

    /// <summary>键盘事件，参数为（消息号，键码，Shift，Ctrl）</summary>
    public event EventHandler<(Int32 Message, Int32 KeyCode, Boolean Shift, Boolean Control)>? Keyboard;

    /// <summary>平台窗口消息常量，与 Windows 后端保持同一编号，便于示例共用同一套转发代码</summary>
    public static class Messages
    {
        /// <summary>鼠标左键按下</summary>
        public const Int32 MouseDown = 0x0201;

        /// <summary>鼠标左键抬起</summary>
        public const Int32 MouseUp = 0x0202;

        /// <summary>鼠标移动</summary>
        public const Int32 MouseMove = 0x0200;

        /// <summary>按键按下</summary>
        public const Int32 KeyDown = 0x0100;

        /// <summary>字符输入</summary>
        public const Int32 Char = 0x0102;

        /// <summary>键盘按键（ASCII 可打印字符）</summary>
        public const Int32 KeyUp = 0x0101;
    }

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

        // 事件回调通过静态引用回传，必须先挂上当前窗口实例
        WaylandNative.Window = this;

        _registry = WaylandNative.GetRegistry(_display);
        if (_registry == IntPtr.Zero) return false;

        // 注册表枚举必须与 GetRegistry 同一个连接，才能收到 global 事件
        var globals = WaylandRegistry.Bind(_registry, _display, ["wl_compositor", "wl_shm", "xdg_wm_base", "wl_seat"]);
        if (!globals.TryGetValue("wl_compositor", out var compositorGlobal)) return false;
        if (!globals.TryGetValue("wl_shm", out var shmGlobal)) return false;
        if (!globals.TryGetValue("xdg_wm_base", out var wmBaseGlobal)) return false;

        // 注册表绑定：三个接口都由自建元数据描述，版本取合成器广播值与客户端支持值的较小者
        _compositor = WaylandNative.Bind(_registry, compositorGlobal.Name, "wl_compositor", Math.Min(compositorGlobal.Version, 4));
        _shm = WaylandNative.Bind(_registry, shmGlobal.Name, "wl_shm", Math.Min(shmGlobal.Version, 1));
        _wmBase = WaylandNative.Bind(_registry, wmBaseGlobal.Name, "xdg_wm_base", Math.Min(wmBaseGlobal.Version, ShellVersion));
        if (_compositor == IntPtr.Zero || _shm == IntPtr.Zero || _wmBase == IntPtr.Zero) return false;

        // bind 只写入连接缓冲，必须往返一次让合成器登记新对象；否则后续请求会被判为未知对象
        WaylandNative.Flush(_display);
        WaylandNative.Roundtrip(_display);

        WaylandNative.SetListener(_wmBase, WaylandNative.ListenerKind.WmBasePing);

        _surface = WaylandNative.CreateSurface(_compositor);
        if (_surface == IntPtr.Zero) return false;

        _xdgSurface = WaylandNative.CreateXdgSurface(_wmBase, _surface, ShellVersion);
        if (_xdgSurface == IntPtr.Zero) return false;

        // listener 必须在 get_toplevel 之前挂上：合成器的 configure 可能在对象创建后立刻到达
        WaylandNative.SetListener(_xdgSurface, WaylandNative.ListenerKind.XdgSurfaceConfigure);

        _toplevel = WaylandNative.CreateXdgToplevel(_xdgSurface, ShellVersion);
        if (_toplevel == IntPtr.Zero) return false;

        WaylandNative.SetListener(_toplevel, WaylandNative.ListenerKind.ToplevelConfigure);

        // 先不设标题，最小化验证 commit 是否触发 configure

        // 合成器只在收到 commit 后回 configure；轮询 dispatch 需要连接处于可读状态
        WaylandNative.CommitSurface(_surface);
        WaylandNative.Flush(_display);

        // create 阶段只等一次配置：合成器下发首帧尺寸后才能分配缓冲
        WaitConfigure(1000);
        if (_configured == 0) return false;

        AllocateBuffer((Int32)ClientSize.Width, (Int32)ClientSize.Height);

        // 鼠标与键盘：有 seat 就绑定输入设备，没有也不影响建窗
        WaylandNative.Input = new InputSink(this);
        if (globals.TryGetValue("wl_seat", out var seatGlobal))
        {
            _seat = WaylandNative.BindSeat(_registry, seatGlobal.Name, seatGlobal.Version);
            if (_seat != IntPtr.Zero)
            {
                _pointer = WaylandNative.GetPointer(_seat);
                _keyboard = WaylandNative.GetKeyboard(_seat);
                WaylandNative.Flush(_display);
                WaylandNative.Roundtrip(_display);

                // seat 能力在 roundtrip 中已到达；指针与键盘在能力事件后才会创建，
                // 这里再取一次，拿不到说明该会话没有对应设备
                if (_pointer == IntPtr.Zero) _pointer = WaylandNative.GetPointer(_seat);
                if (_keyboard == IntPtr.Zero) _keyboard = WaylandNative.GetKeyboard(_seat);
                WaylandNative.Flush(_display);
            }
        }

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
            // 窗口尺寸由合成器决定，帧必须按当前逻辑尺寸缩放，不能反过来改窗口尺寸
            AllocateBuffer((Int32)ClientSize.Width, (Int32)ClientSize.Height);
        }

        if (_buffer == IntPtr.Zero || _poolData == IntPtr.Zero) return false;

        // 缓冲按窗口逻辑尺寸分配，帧可能是缩放后的物理像素；只搬能放下的部分，
        // 按窗口尺寸（而不是帧尺寸）声明脏区，避免越界丢像素
        var width = Math.Min(frame.Width, (Int32)ClientSize.Width);
        var height = Math.Min(frame.Height, (Int32)ClientSize.Height);
        var source = frame.ToArray();
        var target = new Span<Byte>((void*)_poolData, _poolSize);
        for (var y = 0; y < height; y++)
        {
            var offset = y * frame.Stride;
            var count = Math.Min(width * 4, source.Length - offset);
            if (count <= 0) break;

            source.AsSpan(offset, count).CopyTo(target.Slice(y * (Int32)ClientSize.Width * 4, count));
        }

        WaylandNative.DamageBuffer(_surface, 0, 0, width, height);
        WaylandNative.AttachBuffer(_surface, _buffer, 0, 0);
        WaylandNative.CommitSurface(_surface);
        return true;
    }

    /// <summary>派发已就绪事件，不阻塞；返回派发到的事件数</summary>
    /// <returns>事件数</returns>
    public Int32 Dispatch() => _display == IntPtr.Zero ? 0 : WaylandNative.DispatchPending(_display);

    /// <summary>运行事件循环：读取输入并转发为指针、滚轮与键盘事件，直到窗口关闭</summary>
    public void Run()
    {
        if (_display == IntPtr.Zero) return;

        WaylandNative.Flush(_display);
        while (!_closed && _display != IntPtr.Zero)
        {
            // 先用 16ms 超时等可读，再读取并派发；没有事件时继续下一轮，保证窗口不卡死
            Thread.Sleep(16);
            var events = WaylandNative.ReadEvents(_display);
            if (events > 0) Drain();
        }
    }

    /// <summary>处理已经到达的事件并刷新界面</summary>
    private void Drain() => WaylandNative.DispatchPending(_display);

    /// <summary>输入设备事件入口，由 <see cref="WaylandNative.Input"/> 调回</summary>
    private sealed class InputSink : WaylandNative.IWaylandInputSink
    {
        private readonly WaylandWindow _window;

        public InputSink(WaylandWindow window) => _window = window;

        public void PointerEnter(Double x, Double y) => _window.Pointer?.Invoke(_window, (x, y, Messages.MouseMove));

        public void PointerLeave() { }

        public void PointerMove(Double x, Double y) => _window.Pointer?.Invoke(_window, (x, y, Messages.MouseMove));

        public void PointerButton(Int32 button, Boolean pressed)
        {
            // 按下与抬起成对派发，界面按左键抬起判定点击
            if (button != EvdevLeft) return;

            var message = pressed ? Messages.MouseDown : Messages.MouseUp;
            _window.Pointer?.Invoke(_window, (WaylandNative.PointerX, WaylandNative.PointerY, message));
        }

        public void PointerAxis(Int32 axis, Double value)
        {
            if (axis != 0) return;

            _window.Wheel?.Invoke(_window, (WaylandNative.PointerX, WaylandNative.PointerY, value));
        }

        public void KeyboardKey(Int32 key, Boolean pressed)
        {
            // 键码是 evdev 编号，先换成可打印字符；修饰键单独以按键事件送出
            var shift = (WaylandNative.Modifiers & ShiftMask) != 0;
            var control = (WaylandNative.Modifiers & ControlMask) != 0;
            if (pressed) _window.Keyboard?.Invoke(_window, (Messages.KeyDown, key, shift, control));
            else
            {
                _window.Keyboard?.Invoke(_window, (Messages.KeyUp, key, shift, control));
            }
        }

        public void KeyboardModifiers(Int32 modifiers) { }
    }

    private const Int32 EvdevLeft = 0x110;
    private const Int32 ShiftMask = 1;
    private const Int32 ControlMask = 4;

    private void WaitConfigure(Int32 milliseconds)
    {
        var limit = Environment.TickCount64 + milliseconds;
        while (_configured == 0 && Environment.TickCount64 < limit && _display != IntPtr.Zero)
        {
            // roundtrip 内含 flush + dispatch，与原生参考实现一致；
            // 额外的 dispatch_pending 会打乱事件与 serial 的对应关系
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
