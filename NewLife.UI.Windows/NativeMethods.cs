using System.Runtime.InteropServices;

namespace NewLife.UI.Windows;

/// <summary>窗口消息常量</summary>
public static class WindowMessages
{
    /// <summary>窗口重绘</summary>
    public const Int32 WM_PAINT = 0x000F;

    /// <summary>窗口尺寸改变</summary>
    public const Int32 WM_SIZE = 0x0005;

    /// <summary>窗口关闭</summary>
    public const Int32 WM_CLOSE = 0x0010;

    /// <summary>窗口销毁</summary>
    public const Int32 WM_DESTROY = 0x0002;

    /// <summary>DPI 改变</summary>
    public const Int32 WM_DPICHANGED = 0x02E0;

    /// <summary>鼠标移动</summary>
    public const Int32 WM_MOUSEMOVE = 0x0200;

    /// <summary>鼠标左键按下</summary>
    public const Int32 WM_LBUTTONDOWN = 0x0201;

    /// <summary>鼠标左键抬起</summary>
    public const Int32 WM_LBUTTONUP = 0x0202;

    /// <summary>鼠标滚轮</summary>
    public const Int32 WM_MOUSEWHEEL = 0x020A;

    /// <summary>按键按下</summary>
    public const Int32 WM_KEYDOWN = 0x0100;

    /// <summary>按键抬起</summary>
    public const Int32 WM_KEYUP = 0x0101;

    /// <summary>字符输入</summary>
    public const Int32 WM_CHAR = 0x0102;

    /// <summary>鼠标右键按下</summary>
    public const Int32 WM_RBUTTONDOWN = 0x0204;

    /// <summary>鼠标右键抬起</summary>
    public const Int32 WM_RBUTTONUP = 0x0205;

    /// <summary>背景擦除</summary>
    public const Int32 WM_ERASEBKGND = 0x0014;

    /// <summary>查询窗口最小/最大尺寸</summary>
    public const Int32 WM_GETMINMAXINFO = 0x0024;

    /// <summary>窗口位置或尺寸已变化</summary>
    public const Int32 WM_WINDOWPOSCHANGED = 0x0047;
}

/// <summary>窗口尺寸限制（MINMAXINFO），只需关心最小跟踪尺寸</summary>
[StructLayout(LayoutKind.Sequential)]
public struct MINMAXINFO
{
    /// <summary>保留位置</summary>
    public POINT ptReserved;

    /// <summary>最大化时占用的最大尺寸</summary>
    public POINT ptMaxSize;

    /// <summary>最大化时的位置</summary>
    public POINT ptMaxPosition;

    /// <summary>最小跟踪尺寸（窗口外形，设备像素）</summary>
    public POINT ptMinTrackSize;

    /// <summary>最大跟踪尺寸（窗口外形，设备像素）</summary>
    public POINT ptMaxTrackSize;
}

/// <summary>窗口样式与消息处理委托</summary>
public static class WindowStyles
{
    /// <summary>WS_OVERLAPPEDWINDOW：标题栏 + 边框 + 最小化/最大化按钮</summary>
    public const UInt32 WS_OVERLAPPEDWINDOW = 0x00CF0000;

    /// <summary>CW_USEDEFAULT 默认窗口位置</summary>
    public const Int32 CW_USEDEFAULT = unchecked((Int32)0x80000000);

    /// <summary>SW_SHOW</summary>
    public const Int32 SW_SHOW = 5;

    /// <summary>客户区重绘区域标志</summary>
    public const UInt32 RDW_INVALIDATE = 0x0001;

    /// <summary>重绘区域立即擦除标志</summary>
    public const UInt32 RDW_ERASE = 0x0004;

    /// <summary>重绘区域允许跨窗口标志</summary>
    public const UInt32 RDW_ALLCHILDREN = 0x0080;

    /// <summary>重绘区域立即更新标志</summary>
    public const UInt32 RDW_UPDATENOW = 0x0100;

    /// <summary>SetWindowPos：保持位置不变</summary>
    public const UInt32 SWP_NOMOVE = 0x0002;

    /// <summary>SetWindowPos：不改变 Z 序号</summary>
    public const UInt32 SWP_NOZORDER = 0x0004;

    /// <summary>SetWindowPos：不激活窗口</summary>
    public const UInt32 SWP_NOACTIVATE = 0x0010;
}

/// <summary>Windows 平台后端：消息循环、窗口过程与常用 P/Invoke 声明。
/// 样式遵循 Windows.Win32 直接调用方式，不使用 WinRT 投影，避免 NativeAOT 下的 COM 互操作限制</summary>
public static class NativeMethods
{
    /// <summary>窗口过程委托</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="msg">消息编号</param>
    /// <param name="wParam">附加参数</param>
    /// <param name="lParam">附加参数</param>
    /// <returns>消息处理结果</returns>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    public delegate IntPtr WindowProc(IntPtr hWnd, Int32 msg, IntPtr wParam, IntPtr lParam);

    /// <summary>注册窗口类，使用显式 ANSI 变体避免 AnyCPU 下 Unicode 入口选择错误</summary>
    /// <param name="lpWndClass">窗口类结构</param>
    /// <returns>注册结果，0 表示失败</returns>
    [DllImport("user32.dll", EntryPoint = "RegisterClassExW", ExactSpelling = true, SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern UInt16 RegisterClassEx(ref WNDCLASSEX lpWndClass);

    /// <summary>创建窗口</summary>
    /// <param name="dwExStyle">扩展样式</param>
    /// <param name="lpClassName">窗口类名</param>
    /// <param name="lpWindowName">窗口标题</param>
    /// <param name="dwStyle">窗口样式</param>
    /// <param name="x">横坐标</param>
    /// <param name="y">纵坐标</param>
    /// <param name="nWidth">宽度</param>
    /// <param name="nHeight">高度</param>
    /// <param name="hWndParent">父窗口</param>
    /// <param name="hMenu">菜单</param>
    /// <param name="hInstance">实例</param>
    /// <param name="lpParam">附加参数</param>
    /// <returns>窗口句柄</returns>
    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern IntPtr CreateWindowExW(UInt32 dwExStyle, String lpClassName, String lpWindowName, UInt32 dwStyle,
        Int32 x, Int32 y, Int32 nWidth, Int32 nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

    /// <summary>销毁窗口</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean DestroyWindow(IntPtr hWnd);

    /// <summary>显示窗口</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="nCmdShow">显示方式</param>
    /// <returns>原可见状态</returns>
    [DllImport("user32.dll")]
    public static extern Boolean ShowWindow(IntPtr hWnd, Int32 nCmdShow);

    /// <summary>取窗口样式或扩展样式</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="nIndex">样式索引，-16 为样式、-20 为扩展样式</param>
    /// <returns>样式值</returns>
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    public static extern IntPtr GetWindowLongPtrW(IntPtr hWnd, Int32 nIndex);

    /// <summary>按客户区尺寸推算窗口外框尺寸</summary>
    /// <param name="lpRect">输入客户区、输出外框的矩形</param>
    /// <param name="dwStyle">窗口样式</param>
    /// <param name="bMenu">是否含菜单</param>
    /// <param name="dwExStyle">扩展样式</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll", SetLastError = true)]
    public static extern Boolean AdjustWindowRectEx(ref RECT lpRect, UInt32 dwStyle, Boolean bMenu, UInt32 dwExStyle);

    /// <summary>设置窗口位置与大小</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="hWndInsertAfter">层叠顺序</param>
    /// <param name="x">横坐标</param>
    /// <param name="y">纵坐标</param>
    /// <param name="cx">宽度</param>
    /// <param name="cy">高度</param>
    /// <param name="flags">标志</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll", SetLastError = true)]
    public static extern Boolean SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, Int32 x, Int32 y, Int32 cx, Int32 cy, UInt32 flags);

    /// <summary>从消息队列取消息</summary>
    /// <param name="lpMsg">消息结构</param>
    /// <param name="hWnd">窗口过滤，0 表示全部</param>
    /// <param name="wMsgFilterMin">最小消息号</param>
    /// <param name="wMsgFilterMax">最大消息号</param>
    /// <returns>取到消息为真，WM_QUIT 时为假</returns>
    [DllImport("user32.dll")]
    public static extern Int32 GetMessageW(out MSG lpMsg, IntPtr hWnd, UInt32 wMsgFilterMin, UInt32 wMsgFilterMax);

    /// <summary>翻译消息</summary>
    /// <param name="lpMsg">消息结构</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean TranslateMessage(ref MSG lpMsg);

    /// <summary>派发消息</summary>
    /// <param name="lpMsg">消息结构</param>
    /// <returns>窗口过程返回值</returns>
    [DllImport("user32.dll")]
    public static extern IntPtr DispatchMessageW(ref MSG lpMsg);

    /// <summary>投递退出消息</summary>
    /// <param name="nExitCode">退出码</param>
    [DllImport("user32.dll")]
    public static extern void PostQuitMessage(Int32 nExitCode);

    /// <summary>默认窗口过程</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="msg">消息编号</param>
    /// <param name="wParam">附加参数</param>
    /// <param name="lParam">附加参数</param>
    /// <returns>处理结果</returns>
    [DllImport("user32.dll")]
    public static extern IntPtr DefWindowProcW(IntPtr hWnd, Int32 msg, IntPtr wParam, IntPtr lParam);

    /// <summary>使窗口区域无效并触发重绘</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="lpRect">区域，空表示整窗</param>
    /// <param name="bErase">是否擦除背景</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean InvalidateRect(IntPtr hWnd, IntPtr lpRect, Boolean bErase);

    /// <summary>使窗口的矩形区域无效并触发重绘</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="lpRect">区域（逻辑客户区坐标）</param>
    /// <param name="bErase">是否擦除背景</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean InvalidateRect(IntPtr hWnd, ref RECT lpRect, Boolean bErase);

    /// <summary>把屏幕坐标换算成客户区坐标</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="lpPoint">输入屏幕坐标，输出客户区坐标</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean ScreenToClient(IntPtr hWnd, ref POINT lpPoint);

    /// <summary>取指定虚拟键的当前状态</summary>
    /// <param name="nVirtKey">虚拟键码</param>
    /// <returns>高位为按下标志</returns>
    [DllImport("user32.dll")]
    public static extern Int16 GetKeyState(Int32 nVirtKey);

    /// <summary>更新窗口区域</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean UpdateWindow(IntPtr hWnd);

    /// <summary>取客户区矩形</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="lpRect">输出矩形</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean GetClientRect(IntPtr hWnd, out RECT lpRect);

    /// <summary>取窗口外形矩形（屏幕坐标，含非客户区）</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="lpRect">输出矩形</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean GetWindowRect(IntPtr hWnd, out RECT lpRect);

    /// <summary>开始绘制</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="lpPaint">绘制结构</param>
    /// <returns>设备上下文</returns>
    [DllImport("user32.dll")]
    public static extern IntPtr BeginPaint(IntPtr hWnd, out PAINTSTRUCT lpPaint);

    /// <summary>结束绘制</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="lpPaint">绘制结构</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean EndPaint(IntPtr hWnd, ref PAINTSTRUCT lpPaint);

    /// <summary>把矩形标记为有效，清除残留的绘制区域</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <param name="lpRect">矩形，传 IntPtr.Zero 表示整个客户区</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean ValidateRect(IntPtr hWnd, IntPtr lpRect);

    /// <summary>以设备独立像素设置 DPI 感知，失败回退系统 DPI 感知</summary>
    /// <param name="value">DPI 感知上下文</param>
    /// <returns>成功为真</returns>
    [DllImport("user32.dll", SetLastError = true)]
    public static extern Boolean SetProcessDpiAwarenessContext(IntPtr value);

    /// <summary>按线程设置 DPI 感知上下文</summary>
    /// <param name="value">DPI 感知上下文</param>
    /// <returns>原来的上下文</returns>
    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr value);

    /// <summary>按线程设置 DPI 感知上下文（供宿主切换到 Per-Monitor V2）</summary>
    /// <param name="value">-4 表示 Per-Monitor V2</param>
    /// <returns>成功为真</returns>
    public static Boolean SetThreadDpiAwarenessContextEx(Int32 value) => SetThreadDpiAwarenessContext((IntPtr)value) != IntPtr.Zero;

    /// <summary>读取设备上下文上的像素颜色</summary>
    /// <param name="hdc">设备上下文</param>
    /// <param name="x">横坐标</param>
    /// <param name="y">纵坐标</param>
    /// <returns>COLORREF</returns>
    [DllImport("gdi32.dll")]
    public static extern UInt32 GetPixel(IntPtr hdc, Int32 x, Int32 y);

    /// <summary>取窗口 DPI</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <returns>DPI 值，96 为 100%</returns>
    [DllImport("user32.dll")]
    public static extern UInt32 GetDpiForWindow(IntPtr hWnd);

    /// <summary>取系统 DPI</summary>
    /// <returns>DPI 值，96 为 100%</returns>
    [DllImport("user32.dll")]
    public static extern UInt32 GetDpiForSystem();

    /// <summary>取当前线程的 DPI 感知上下文</summary>
    /// <returns>感知上下文句柄</returns>
    [DllImport("user32.dll")]
    public static extern IntPtr GetThreadDpiAwarenessContext();

    /// <summary>比较两个 DPI 感知上下文是否等价</summary>
    /// <param name="a">上下文 A</param>
    /// <param name="b">上下文 B</param>
    /// <returns>等价时为真</returns>
    [DllImport("user32.dll")]
    public static extern Boolean AreDpiAwarenessContextsEqual(IntPtr a, IntPtr b);

    /// <summary>创建与窗口兼容的内存设备上下文</summary>
    /// <param name="hWnd">窗口句柄</param>
    /// <returns>设备上下文</returns>
    [DllImport("gdi32.dll")]
    public static extern IntPtr CreateCompatibleDC(IntPtr hWnd);

    /// <summary>创建 DIBSection 位图</summary>
    /// <param name="hdc">设备上下文</param>
    /// <param name="pbmi">位图信息头</param>
    /// <param name="usage">使用方式</param>
    /// <param name="ppvBits">像素缓冲指针</param>
    /// <param name="hSection">节句柄</param>
    /// <param name="offset">偏移</param>
    /// <returns>位图句柄</returns>
    [DllImport("gdi32.dll")]
    public static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO pbmi, UInt32 usage, out IntPtr ppvBits, IntPtr hSection, UInt32 offset);

    /// <summary>选择 GDI 对象</summary>
    /// <param name="hdc">设备上下文</param>
    /// <param name="h">对象句柄</param>
    /// <returns>原对象句柄</returns>
    [DllImport("gdi32.dll")]
    public static extern IntPtr SelectObject(IntPtr hdc, IntPtr h);

    /// <summary>删除 GDI 对象</summary>
    /// <param name="ho">对象句柄</param>
    /// <returns>成功为真</returns>
    [DllImport("gdi32.dll")]
    public static extern Boolean DeleteObject(IntPtr ho);

    /// <summary>删除设备上下文</summary>
    /// <param name="hdc">设备上下文</param>
    /// <returns>成功为真</returns>
    [DllImport("gdi32.dll")]
    public static extern Boolean DeleteDC(IntPtr hdc);

    /// <summary>把位图像素拷到目标设备上下文</summary>
    /// <param name="hdcDest">目标设备上下文</param>
    /// <param name="xDest">目标横坐标</param>
    /// <param name="yDest">目标纵坐标</param>
    /// <param name="wDest">宽度</param>
    /// <param name="hDest">高度</param>
    /// <param name="hdcSrc">源设备上下文</param>
    /// <param name="xSrc">源横坐标</param>
    /// <param name="ySrc">源纵坐标</param>
    /// <param name="rop">光栅操作</param>
    /// <returns>成功为真</returns>
    [DllImport("gdi32.dll")]
    public static extern Boolean BitBlt(IntPtr hdcDest, Int32 xDest, Int32 yDest, Int32 wDest, Int32 hDest,
        IntPtr hdcSrc, Int32 xSrc, Int32 ySrc, UInt32 rop);

    /// <summary>SRCCOPY 光栅操作</summary>
    public const UInt32 SRCCOPY = 0x00CC0020;

    /// <summary>当前进程可执行文件句柄</summary>
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr GetModuleHandleW(String? lpModuleName);
}

/// <summary>窗口消息结构</summary>
[StructLayout(LayoutKind.Sequential)]
public struct MSG
{
    /// <summary>窗口句柄</summary>
    public IntPtr hwnd;
    /// <summary>消息号</summary>
    public UInt32 message;
    /// <summary>附加参数</summary>
    public IntPtr wParam;
    /// <summary>附加参数</summary>
    public IntPtr lParam;
    /// <summary>消息时间</summary>
    public UInt32 time;
    /// <summary>屏幕坐标</summary>
    public POINT pt;
}

/// <summary>坐标点</summary>
[StructLayout(LayoutKind.Sequential)]
public struct POINT
{
    /// <summary>横坐标</summary>
    public Int32 X;
    /// <summary>纵坐标</summary>
    public Int32 Y;
}

/// <summary>矩形</summary>
[StructLayout(LayoutKind.Sequential)]
public struct RECT
{
    /// <summary>左</summary>
    public Int32 Left;
    /// <summary>上</summary>
    public Int32 Top;
    /// <summary>右</summary>
    public Int32 Right;
    /// <summary>下</summary>
    public Int32 Bottom;

    /// <summary>宽度</summary>
    public Int32 Width => Right - Left;

    /// <summary>高度</summary>
    public Int32 Height => Bottom - Top;
}

/// <summary>绘制结构</summary>
[StructLayout(LayoutKind.Sequential)]
public struct PAINTSTRUCT
{
    /// <summary>设备上下文</summary>
    public IntPtr hdc;
    /// <summary>是否擦除背景</summary>
    public Boolean fErase;
    /// <summary>无效矩形</summary>
    public RECT rcPaint;
    /// <summary>保留</summary>
    public Boolean fRestore;
    /// <summary>保留</summary>
    public Boolean fIncUpdate;
    /// <summary>保留</summary>
    public Byte Reserved1;
    /// <summary>保留</summary>
    public Byte Reserved2;
    /// <summary>保留</summary>
    public Byte Reserved3;
    /// <summary>保留</summary>
    public Byte Reserved4;
    /// <summary>保留</summary>
    public Byte Reserved5;
    /// <summary>保留</summary>
    public Byte Reserved6;
    /// <summary>保留</summary>
    public Byte Reserved7;
    /// <summary>保留</summary>
    public Byte Reserved8;
}

/// <summary>位图信息头</summary>
[StructLayout(LayoutKind.Sequential)]
public struct BITMAPINFOHEADER
{
    /// <summary>结构大小</summary>
    public UInt32 biSize;
    /// <summary>宽度</summary>
    public Int32 biWidth;
    /// <summary>高度，负数表示自上而下</summary>
    public Int32 biHeight;
    /// <summary>平面数</summary>
    public UInt16 biPlanes;
    /// <summary>位深</summary>
    public UInt16 biBitCount;
    /// <summary>压缩方式</summary>
    public UInt32 biCompression;
    /// <summary>图像大小</summary>
    public UInt32 biSizeImage;
    /// <summary>水平分辨率</summary>
    public Int32 biXPelsPerMeter;
    /// <summary>垂直分辨率</summary>
    public Int32 biYPelsPerMeter;
    /// <summary>调色板颜色数</summary>
    public UInt32 biClrUsed;
    /// <summary>重要颜色数</summary>
    public UInt32 biClrImportant;
}

/// <summary>位图信息</summary>
[StructLayout(LayoutKind.Sequential)]
public struct BITMAPINFO
{
    /// <summary>信息头</summary>
    public BITMAPINFOHEADER bmiHeader;
    /// <summary>调色板首色</summary>
    public UInt32 bmiColors;
}

/// <summary>窗口类结构，按 Windows 64 位布局声明</summary>
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct WNDCLASSEX
{
    /// <summary>结构大小</summary>
    public UInt32 cbSize;
    /// <summary>类样式</summary>
    public UInt32 style;
    /// <summary>窗口过程</summary>
    public NativeMethods.WindowProc lpfnWndProc;
    /// <summary>类附加字节</summary>
    public Int32 cbClsExtra;
    /// <summary>窗口附加字节</summary>
    public Int32 cbWndExtra;
    /// <summary>实例句柄</summary>
    public IntPtr hInstance;
    /// <summary>图标</summary>
    public IntPtr hIcon;
    /// <summary>光标</summary>
    public IntPtr hCursor;
    /// <summary>背景画刷</summary>
    public IntPtr hbrBackground;
    /// <summary>菜单名</summary>
    public String? lpszMenuName;
    /// <summary>类名</summary>
    public String lpszClassName;
    /// <summary>小图标</summary>
    public IntPtr hIconSm;
}
