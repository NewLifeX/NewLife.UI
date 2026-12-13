using NewLife.Imaging;

namespace NewLife.UI.Windows;

/// <summary>Windows 窗口：注册窗口类、创建窗口、运行消息循环，并把客户的第 ⑨ 环节（呈现）接到 GDI。
/// 界面树本身不在这里，窗口只负责"告诉界面单来了什么、把算好的像素贴上去"</summary>
public sealed class Win32Window : IDisposable
{
    private const String ClassName = "NewLife.UI.Window";

    private static NativeMethods.WindowProc? _wndProc;
    private static Boolean _classRegistered;
    private static Win32Window? _mainWindow;

    private static IntPtr SelfProc(IntPtr hWnd, Int32 msg, IntPtr wParam, IntPtr lParam) => _mainWindow?.HandleMessage(hWnd, msg, wParam, lParam) ?? NativeMethods.DefWindowProcW(hWnd, msg, wParam, lParam);

    private readonly String _title;
    private IntPtr _handle;
    private GdiPresenter? _presenter;
    private Direct2DPresenter? _d2dPresenter;
    private ImageFrame? _frame;
    private Boolean _disposed;

    /// <summary>本次重绘需要回贴的像素区域；为空表示回贴整帧</summary>
    public (ImageFrame Frame, Int32 Left, Int32 Top, Int32 Right, Int32 Bottom)? PaintTile { get; set; }

    /// <summary>客户区尺寸变化事件，参数为新尺寸（逻辑像素）</summary>
    public event EventHandler<Layout.UiSize>? ClientSizeChanged;

    /// <summary>需要重绘事件，参数为图像帧，界面在这里把新画面画进去</summary>
    public event EventHandler<ImageFrame>? Paint;

    /// <summary>鼠标事件，参数为（逻辑坐标，事件类型）</summary>
    public event EventHandler<(Double X, Double Y, Int32 Message)>? Pointer;

    /// <summary>滚轮事件，参数为（逻辑坐标，滚动增量，正数向下）</summary>
    public event EventHandler<(Double X, Double Y, Double Delta)>? Wheel;

    /// <summary>键盘事件，参数为（原始消息号，虚拟键码/字符码，修饰键状态）</summary>
    public event EventHandler<(Int32 Message, Int32 KeyCode, Boolean Shift, Boolean Control)>? Keyboard;

    /// <summary>是否优先使用 Direct2D 呈现；系统不可用时自动回落到 GDI</summary>
    public Boolean UseDirect2D { get; set; } = true;

    /// <summary>背景是否由界面自行铺满；为真时跳过系统擦除，避免闪烁</summary>
    public Boolean SuppressEraseBackground { get; set; } = true;

    /// <summary>当前实际使用的呈现后端，供冒烟与诊断输出</summary>
    public String PresenterName => _d2dPresenter?.IsReady == true ? "Direct2D" : "GDI";

    /// <summary>窗口句柄，创建前为 0</summary>
    public IntPtr Handle => _handle;

    /// <summary>当前设备缩放比例</summary>
    public Double Scaling { get; private set; } = 1;

    /// <summary>当前窗口所在显示器的 DPI（96 为 100% 缩放），未建窗时取系统 DPI</summary>
    public Int32 Dpi => _handle != IntPtr.Zero ? (Int32)NativeMethods.GetDpiForWindow(_handle) : (Int32)NativeMethods.GetDpiForSystem();

    /// <summary>DPI 变化通知，参数为新旧 DPI。多屏混合缩放下由 WM_DPICHANGED 触发</summary>
    public event EventHandler<(Int32 OldDpi, Int32 NewDpi)>? DpiChanged;

    /// <summary>当前客户区逻辑尺寸</summary>
    public Layout.UiSize ClientSize { get; private set; }

    /// <summary>实例化窗口</summary>
    /// <param name="title">窗口标题</param>
    /// <param name="width">客户区宽度，逻辑像素</param>
    /// <param name="height">客户区高度，逻辑像素</param>
    public Win32Window(String title, Int32 width = 800, Int32 height = 600)
    {
        _title = title;
        ClientSize = new Layout.UiSize(width, height);
        Resize(width, height);
    }

    /// <summary>创建并显示窗口；必须在 Windows 与 STA 线程调用</summary>
    /// <returns>成功为真</returns>
    public Boolean Create()
    {
        if (!WindowsCapabilities.IsWindows) return false;
        if (_handle != IntPtr.Zero) return true;

        // Per-Monitor V2：DPI 变化时收到 WM_DPICHANGED，由界面按新缩放重新布局。
        // 进程感知级别必须在建窗前定下，晚设会静默无效，界面被系统位图拉伸而发虚
        WindowsCapabilities.EnsureDpiAwareness();

        var instance = NativeMethods.GetModuleHandleW(null);
        _mainWindow = this;
        if (!_classRegistered)
        {
            _wndProc = SelfProc;
            var wc = new WNDCLASSEX
            {
                cbSize = (UInt32)System.Runtime.InteropServices.Marshal.SizeOf<WNDCLASSEX>(),
                hInstance = instance,
                lpszClassName = ClassName,
                hbrBackground = (IntPtr)6,
                lpfnWndProc = _wndProc,
            };
            NativeMethods.RegisterClassEx(ref wc);
            _classRegistered = true;
        }
        // 传进去的是设备像素：先按当前系统 DPI 把逻辑尺寸换算过去，
        // 否则在 150% 缩放下窗口会实际只有逻辑尺寸的 2/3 大
        var dpi = (Int32)NativeMethods.GetDpiForSystem();
        var initialScaling = dpi <= 0 ? 1 : dpi / 96d;
        _handle = NativeMethods.CreateWindowExW(0, ClassName, _title, WindowStyles.WS_OVERLAPPEDWINDOW,
            WindowStyles.CW_USEDEFAULT, WindowStyles.CW_USEDEFAULT,
            Math.Max(1, (Int32)Math.Round(ClientSize.Width * initialScaling)),
            Math.Max(1, (Int32)Math.Round(ClientSize.Height * initialScaling)),
            IntPtr.Zero, IntPtr.Zero, instance, IntPtr.Zero);
        if (_handle == IntPtr.Zero) return false;

        // 窗口级 DPI 才是准的：系统 DPI 在无窗口上下文里可能仍是 96。
        // 按窗口缩放重新校正一次客户区，保证逻辑尺寸就是调用方要求的尺寸
        var logical = ClientSize;
        UpdateScaling();
        var clientWidth = (Int32)Math.Round(logical.Width * Scaling);
        var clientHeight = (Int32)Math.Round(logical.Height * Scaling);
        var style = NativeMethods.GetWindowLongPtrW(_handle, -16);
        var rect = new RECT { Right = clientWidth, Bottom = clientHeight };
        if (NativeMethods.AdjustWindowRectEx(ref rect, (UInt32)style.ToInt64(), false, 0))
            NativeMethods.SetWindowPos(_handle, IntPtr.Zero, 0, 0, rect.Width, rect.Height, 0x0002 | 0x0004);
        ClientSize = logical;

        _presenter = new GdiPresenter(_handle);
        _d2dPresenter = UseDirect2D ? Direct2DPresenter.TryCreate(_handle) : null;
        UpdateScaling();
        NativeMethods.ShowWindow(_handle, WindowStyles.SW_SHOW);
        return true;
    }

    /// <summary>窗口过程入口，供宿主线程把原生消息转交进来</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="msg">消息号</param>
    /// <param name="wParam">附加参数</param>
    /// <param name="lParam">附加参数</param>
    /// <returns>处理结果</returns>
    public IntPtr HandleMessage(IntPtr hWnd, Int32 msg, IntPtr wParam, IntPtr lParam) => WndProc(hWnd, msg, wParam, lParam);

    /// <summary>运行消息循环，窗口关闭后返回</summary>

    /// <summary>运行消息循环</summary>
    public void Run()
    {
        while (NativeMethods.GetMessageW(out var msg, IntPtr.Zero, 0, 0) > 0)
        {
            NativeMethods.TranslateMessage(ref msg);
            NativeMethods.DispatchMessageW(ref msg);
        }
    }

    /// <summary>请求窗口重绘</summary>
    public void Invalidate() => NativeMethods.InvalidateRect(_handle, IntPtr.Zero, false);

    /// <summary>修改窗口客户区尺寸</summary>
    /// <param name="width">宽度，逻辑像素</param>
    /// <param name="height">高度，逻辑像素</param>
    public void Resize(Int32 width, Int32 height)
    {
        ClientSize = new Layout.UiSize(width, height);
        _frame = null;
    }

    /// <summary>释放窗口与呈现资源</summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _d2dPresenter?.Dispose();
        _d2dPresenter = null;
        _presenter?.Dispose();
        _presenter = null;
        _frame = null;

        if (_handle != IntPtr.Zero)
        {
            NativeMethods.DestroyWindow(_handle);
            _handle = IntPtr.Zero;
        }
    }

    private IntPtr WndProc(IntPtr hWnd, Int32 msg, IntPtr wParam, IntPtr lParam)
    {
        switch (msg)
        {
            case WindowMessages.WM_SIZE:
                {
                    var width = unchecked((Int32)(lParam.ToInt64() & 0xFFFF));
                    var height = unchecked((Int32)((lParam.ToInt64() >> 16) & 0xFFFF));
                    if (width > 0 && height > 0)
                    {
                        ClientSize = new Layout.UiSize(width / Scaling, height / Scaling);
                        _frame = null;
                        ClientSizeChanged?.Invoke(this, ClientSize);
                    }
                    return IntPtr.Zero;
                }
            case WindowMessages.WM_PAINT:
                {
                    var hdc = NativeMethods.BeginPaint(hWnd, out var ps);
                    try
                    {
                        EnsureFrame();
                        PaintTile = null;
                        if (_frame != null)
                        {
                            // Paint 回调里由界面自行完成布局与坏点区域重绘，窗口只负责把帧贴上去；
                            // 界面在回调里会顺带记录本次实际重绘区域，供截屏与诊断
                            Paint?.Invoke(this, _frame);

                            // 优先用 Direct2D 贴图，不可用或失败时退回 GDI；
                            // PaintTile 非空表示界面只重绘了局部，按该区域回贴即可
                            var tile = PaintTile;
                            if (_d2dPresenter?.IsReady == true)
                            {
                                try
                                {
                                    if (tile is { } t) _d2dPresenter.Present(t.Frame, t.Left, t.Top, t.Right, t.Bottom);
                                    else _d2dPresenter.Present(_frame);
                                }
                                catch
                                {
                                    _d2dPresenter = null;
                                    if (tile is { } g) _presenter?.Present(g.Frame, hdc, g.Left, g.Top, g.Right, g.Bottom);
                                    else _presenter?.Present(_frame, hdc);
                                }
                            }
                            else
                            {
                                if (tile is { } t) _presenter?.Present(t.Frame, hdc, t.Left, t.Top, t.Right, t.Bottom);
                                else _presenter?.Present(_frame, hdc);
                            }
                        }
                    }
                    finally
                    {
                        NativeMethods.EndPaint(hWnd, ref ps);
                    }
                    return IntPtr.Zero;
                }
            case WindowMessages.WM_DPICHANGED:
                {
                    var oldDpi = Dpi;
                    UpdateScaling();
                    DpiChanged?.Invoke(this, (oldDpi, Dpi));
                }
                Resize((Int32)ClientSize.Width, (Int32)ClientSize.Height);
                Invalidate();
                return IntPtr.Zero;
            case WindowMessages.WM_LBUTTONDOWN:
            case WindowMessages.WM_LBUTTONUP:
            case WindowMessages.WM_MOUSEMOVE:
            case WindowMessages.WM_RBUTTONDOWN:
            case WindowMessages.WM_RBUTTONUP:
                {
                    var x = unchecked((Int16)(lParam.ToInt32() & 0xFFFF)) / Scaling;
                    var y = unchecked((Int16)((lParam.ToInt32() >> 16) & 0xFFFF)) / Scaling;
                    Pointer?.Invoke(this, (x, y, msg));
                    return IntPtr.Zero;
                }
            case WindowMessages.WM_MOUSEWHEEL:
                {
                    // 滚轮消息附带的是屏幕坐标，先换算到客户区再除以缩放
                    var screenX = unchecked((Int16)(lParam.ToInt32() & 0xFFFF));
                    var screenY = unchecked((Int16)((lParam.ToInt32() >> 16) & 0xFFFF));
                    var point = new POINT { X = screenX, Y = screenY };
                    NativeMethods.ScreenToClient(hWnd, ref point);
                    var delta = unchecked((Int16)((wParam.ToInt64() >> 16) & 0xFFFF));

                    // Windows 正数表示远离用户（向上），界面约定正数向下，这里取反
                    Wheel?.Invoke(this, (point.X / Scaling, point.Y / Scaling, -delta / 120d));
                    return IntPtr.Zero;
                }
            case WindowMessages.WM_KEYDOWN:
            case WindowMessages.WM_KEYUP:
            case WindowMessages.WM_CHAR:
                {
                    var shift = (NativeMethods.GetKeyState(VK_SHIFT) & 0x8000) != 0;
                    var control = (NativeMethods.GetKeyState(VK_CONTROL) & 0x8000) != 0;
                    Keyboard?.Invoke(this, (msg, unchecked((Int32)wParam.ToInt64()), shift, control));
                    return IntPtr.Zero;
                }
            case WindowMessages.WM_ERASEBKGND:
                // 由界面自行铺满整窗，跳过系统擦除，避免闪烁
                if (SuppressEraseBackground) return (IntPtr)1;
                break;
            case WindowMessages.WM_CLOSE:
                NativeMethods.DestroyWindow(hWnd);
                return IntPtr.Zero;
            case WindowMessages.WM_DESTROY:
                NativeMethods.PostQuitMessage(0);
                return IntPtr.Zero;
        }

        return NativeMethods.DefWindowProcW(hWnd, msg, wParam, lParam);
    }

    private void UpdateScaling()
    {
        var dpi = _handle != IntPtr.Zero ? (Int32)NativeMethods.GetDpiForWindow(_handle) : (Int32)NativeMethods.GetDpiForSystem();
        Scaling = dpi <= 0 ? 1 : dpi / 96d;
    }

    private const Int32 VK_SHIFT = 0x10;
    private const Int32 VK_CONTROL = 0x11;

    private void EnsureFrame()
    {
        if (_frame != null) return;

        var width = Math.Max(1, (Int32)(ClientSize.Width * Scaling));
        var height = Math.Max(1, (Int32)(ClientSize.Height * Scaling));
        _frame = ImageFrame.Create(width, height, PixelFormat.Bgra32);
    }
}
