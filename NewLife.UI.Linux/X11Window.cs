using NewLife.Imaging;
using NewLife.UI.Layout;

namespace NewLife.UI.Linux;

/// <summary>X11 窗口：建窗、接收指针与键盘事件、把合成好的帧贴到窗口。
/// 只依赖 libX11，不引入 XCB/工具包；Wayland 会话下经 XWayland 同样可用</summary>
public sealed class X11Window : IDisposable
{
    private IntPtr _display;
    private UInt64 _window;
    private IntPtr _gc;
    private IntPtr _image;
    private IntPtr _imageData;
    private Int32 _imageWidth;
    private Int32 _imageHeight;

    /// <summary>窗口标题</summary>
    public String Title { get; }

    /// <summary>客户区尺寸，逻辑像素</summary>
    public UiSize ClientSize { get; private set; }

    /// <summary>窗口是否已建好</summary>
    public Boolean IsReady => _display != IntPtr.Zero && _window != 0;

    /// <summary>是否收到关闭请求</summary>
    public Boolean IsClosed { get; private set; }

    /// <summary>客户区尺寸变化事件，参数为新尺寸</summary>
    public event EventHandler<UiSize>? ClientSizeChanged;

    /// <summary>鼠标事件，参数为（逻辑坐标，事件类型）</summary>
    public event EventHandler<(Double X, Double Y, Int32 Message)>? Pointer;

    /// <summary>滚轮事件，参数为（逻辑坐标，滚动增量），正数向下</summary>
    public event EventHandler<(Double X, Double Y, Double Delta)>? Wheel;

    /// <summary>键盘事件，参数为（消息号，键码，Shift，Ctrl）</summary>
    public event EventHandler<(Int32 Message, Int32 KeyCode, Boolean Shift, Boolean Control)>? Keyboard;
    /// <summary>需要重绘事件，窗口暴露后或内容失效时触发</summary>
    public event EventHandler? RedrawRequested;

    /// <summary>与 Windows 后端保持同一消息编号，便于示例共用同一套转发代码</summary>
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

        /// <summary>键盘按键（ASCII 可打印字符）</summary>
        public const Int32 KeyUp = 0x0101;

        /// <summary>字符输入</summary>
        public const Int32 Char = 0x0102;

        /// <summary>窗口尺寸变化</summary>
        public const Int32 Resize = 0x0005;

        /// <summary>需要重绘</summary>
        public const Int32 Expose = 0x000F;
    }

    /// <summary>实例化 X11 窗口</summary>
    /// <param name="title">窗口标题</param>
    /// <param name="width">客户区宽度</param>
    /// <param name="height">客户区高度</param>
    public X11Window(String title, Int32 width = 800, Int32 height = 600)
    {
        Title = title;
        ClientSize = new UiSize(width, height);
    }

    /// <summary>尝试创建并显示窗口；没有 X 服务器或缺少 libX11 时返回 false</summary>
    /// <returns>成功为真</returns>
    public Boolean Create()
    {
        if (!X11Native.IsAvailable) return false;

        _display = X11Native.XOpenDisplay(null);
        if (_display == IntPtr.Zero) return false;

        var screen = X11Native.XDefaultScreen(_display);
        var root = X11Native.XRootWindow(_display, screen);
        _window = X11Native.XCreateSimpleWindow(_display, root, 0, 0, (UInt32)ClientSize.Width, (UInt32)ClientSize.Height, 0, 0, 0xFFFFFF);
        if (_window == 0) return false;

        X11Native.XStoreName(_display, _window, Title);


        // 必须在 map 之前订阅：map 产生的曝光事件不会补发，订阅晚了首帧永远不画
        var mask = X11Native.ExposureMask | X11Native.StructureNotifyMask | X11Native.ButtonPressMask |
                   X11Native.ButtonReleaseMask | X11Native.PointerMotionMask | X11Native.KeyPressMask |
                   X11Native.KeyReleaseMask | X11Native.FocusChangeMask;
        X11Native.XSelectInput(_display, _window, mask);

        _gc = X11Native.XCreateGC(_display, _window, 0, IntPtr.Zero);
        X11Native.XMapWindow(_display, _window);
        X11Native.XFlush(_display);

        // 窗口映射完成后再订阅焦点事件：映射前设焦点会丢，键盘输入要靠这一条才收得到
        X11Native.XSetInputFocus(_display, _window, X11Native.RevertToParent, X11Native.CurrentTime);
        X11Native.XFlush(_display);
        return IsReady;
    }

    /// <summary>把整帧贴到窗口；尺寸变化时重建本地图像</summary>
    /// <param name="frame">BGRA 帧，尺寸为物理像素</param>
    /// <returns>成功为真</returns>
    public unsafe Boolean Present(ImageFrame frame)
    {
        if (frame == null || !IsReady || _gc == IntPtr.Zero) return false;
        if (frame.Format is not (PixelFormat.Bgra32 or PixelFormat.Rgba32)) return false;

        // XImage 借调像素缓冲，生命周期由本窗口管理；像素格式按本机默认视觉的 ZPixmap 解释
        if (_image == IntPtr.Zero || _imageWidth != frame.Width || _imageHeight != frame.Height)
        {
            ReleaseImage();

            _imageWidth = frame.Width;
            _imageHeight = frame.Height;
            _imageData = System.Runtime.InteropServices.Marshal.AllocHGlobal(frame.Width * 4 * frame.Height);
            _image = X11Native.XCreateImage(_display, X11Native.XDefaultVisual(_display, X11Native.XDefaultScreen(_display)),
                (UInt32)X11Native.XDefaultDepth(_display, X11Native.XDefaultScreen(_display)),
                X11Native.ZPixmap, 0, _imageData, (UInt32)frame.Width, (UInt32)frame.Height, 32, 0);
            if (_image == IntPtr.Zero) return false;
        }

        // XImage 的 data 是句柄自有指针，按 XCreateImage 计算出的每行字节数逐行拷贝
        var target = (Byte*)X11Native.XImageData(_image);
        var stride = X11Native.XImageStride(_image, frame.Width);
        var span = frame.Data.Span;
        for (var y = 0; y < frame.Height; y++)
        {
            span.Slice(y * frame.Stride, frame.Width * 4).CopyTo(new Span<Byte>(target + y * stride, frame.Width * 4));
        }

        X11Native.XPutImage(_display, _window, _gc, _image, 0, 0, 0, 0, (UInt32)frame.Width, (UInt32)frame.Height);
        X11Native.XFlush(_display);
        return true;
    }

    /// <summary>运行事件循环，直到窗口关闭</summary>
    public void Run()
    {
        if (_display == IntPtr.Zero) return;

        var evt = System.Runtime.InteropServices.Marshal.AllocHGlobal(X11Native.EventSize);
        try
        {
            while (!IsClosed && _display != IntPtr.Zero)
            {
                // 用带超时的等待，让外部置 IsClosed 时能及时退出
                if (X11Native.XPending(_display) == 0)
                {
                    Thread.Sleep(8);
                    continue;
                }

                X11Native.XNextEvent(_display, evt);
                Handle(evt);
            }
        }
        finally
        {
            // XEvent 是 Xlib 内部结构，必须交给 XFree 释放；混用 Marshal.FreeHGlobal 会破坏堆
            X11Native.XFree(evt);
        }
    }

    /// <summary>处理单个 X 事件</summary>
    private void Handle(IntPtr evt)
    {
        var type = X11Native.EventType(evt);
        var shift = (X11Native.EventState(evt) & X11Native.ShiftMask) != 0;
        var control = (X11Native.EventState(evt) & X11Native.ControlMask) != 0;

        switch (type)
        {
            case X11Native.Expose:
                // 曝光表示窗口内容需要重画，由上层监听重绘事件统一处理
                RedrawRequested?.Invoke(this, EventArgs.Empty);
                break;
            case X11Native.ConfigureNotify:
                {
                    var size = new UiSize(X11Native.EventWidth(evt), X11Native.EventHeight(evt));
                    if (Math.Abs(size.Width - ClientSize.Width) > 0.5 || Math.Abs(size.Height - ClientSize.Height) > 0.5)
                    {
                        ClientSize = size;
                        ClientSizeChanged?.Invoke(this, size);
                    }
                    break;
                }
            case X11Native.ButtonPress:
                {
                    if (Environment.GetEnvironmentVariable("NLUI_VERBOSE") == "1") Console.WriteLine($"[x11] button={X11Native.EventButton(evt)} x={X11Native.EventX(evt)} y={X11Native.EventY(evt)}");
                    var button = X11Native.EventButton(evt);
                    var x = X11Native.EventX(evt);
                    var y = X11Native.EventY(evt);
                    if (button is 4 or 5)
                    {
                        // 按钮 4/5 是纵向滚轮，正数向下
                        Wheel?.Invoke(this, (x, y, button == 4 ? -1d : 1d));
                    }
                    else
                    {
                        Pointer?.Invoke(this, (x, y, Messages.MouseDown));
                    }
                    break;
                }
            case X11Native.ButtonRelease:
                Pointer?.Invoke(this, (X11Native.EventX(evt), X11Native.EventY(evt), Messages.MouseUp));
                break;
            case X11Native.MotionNotify:
                Pointer?.Invoke(this, (X11Native.EventX(evt), X11Native.EventY(evt), Messages.MouseMove));
                break;
            case X11Native.KeyPress:
            case X11Native.KeyRelease:
                {
                    var keysym = X11Native.LookupKeysym(_display, X11Native.EventKeyCode(evt));
                    var key = X11Native.ToVirtualKey(keysym, out var text);
                    if (Environment.GetEnvironmentVariable("NLUI_VERBOSE") == "1") Console.WriteLine($"[x11] key type={type} keysym={keysym:X} keycode={X11Native.EventKeyCode(evt)}");

                    // 按键与字符分开送：控件既要知道按了哪个键（退格、方向键），也要拿到可打印字符
                    if (type == X11Native.KeyPress)
                    {
                        Keyboard?.Invoke(this, (Messages.KeyDown, key, shift, control));
                        if (!String.IsNullOrEmpty(text)) Keyboard?.Invoke(this, (Messages.Char, text[0], shift, control));
                    }
                    else
                    {
                        Keyboard?.Invoke(this, (Messages.KeyUp, key, shift, control));
                    }
                    break;
                }
            case X11Native.DestroyNotify:
                IsClosed = true;
                break;
        }
    }


    private void ReleaseImage()
    {
        if (_image != IntPtr.Zero)
        {
            X11Native.XDestroyImage(_image);
            _image = IntPtr.Zero;
        }
        if (_imageData != IntPtr.Zero)
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(_imageData);
            _imageData = IntPtr.Zero;
        }
        _imageWidth = 0;
        _imageHeight = 0;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        ReleaseImage();

        if (_display != IntPtr.Zero)
        {
            if (_gc != IntPtr.Zero) X11Native.XFreeGC(_display, _gc);
            if (_window != 0) X11Native.XDestroyWindow(_display, _window);
            X11Native.XCloseDisplay(_display);
        }

        _gc = IntPtr.Zero;
        _window = 0;
        _display = IntPtr.Zero;
    }
}
