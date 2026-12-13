using System.Runtime.InteropServices;

namespace NewLife.UI.Linux;

/// <summary>Xlib 最小绑定：只覆盖建窗、映射、事件循环需要用到的入口。
/// 通过 dlopen 按需加载 libX11，缺失时返回 false 而不是抛异常，与 NewLife 既有系统库探测模式一致</summary>
public static class X11Native
{
    private static IntPtr _lib;
    private static Boolean _loaded;

    /// <summary>libX11 是否可用</summary>
    public static Boolean IsAvailable => EnsureLoaded();

    /// <summary>加载 libX11.so.6，失败时返回 false</summary>
    /// <returns>可用时为真</returns>
    public static Boolean EnsureLoaded()
    {
        if (_loaded) return _lib != IntPtr.Zero;
        _loaded = true;

        foreach (var name in new[] { "libX11.so.6", "libX11.so" })
        {
            if (NativeLibrary.TryLoad(name, out _lib)) return true;
        }
        return false;
    }

    /// <summary>打开显示连接</summary>
    /// <param name="name">显示名，null 表示使用 DISPLAY 环境变量</param>
    /// <returns>Display 指针，失败返回 0</returns>
    [DllImport("libX11.so.6")]
    public static extern IntPtr XOpenDisplay(String? name);

    /// <summary>关闭显示连接</summary>
    /// <param name="display">Display 指针</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XCloseDisplay(IntPtr display);

    /// <summary>取默认屏幕序号</summary>
    /// <param name="display">Display 指针</param>
    /// <returns>屏幕序号</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XDefaultScreen(IntPtr display);

    /// <summary>取根窗口</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="screen">屏幕序号</param>
    /// <returns>根窗口</returns>
    [DllImport("libX11.so.6")]
    public static extern UInt64 XRootWindow(IntPtr display, Int32 screen);

    /// <summary>创建简单窗口</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="parent">父窗口</param>
    /// <param name="x">横坐标</param>
    /// <param name="y">纵坐标</param>
    /// <param name="width">宽度</param>
    /// <param name="height">高度</param>
    /// <param name="borderWidth">边框宽度</param>
    /// <param name="border">边框颜色</param>
    /// <param name="background">背景色像素</param>
    /// <returns>窗口句柄</returns>
    [DllImport("libX11.so.6", EntryPoint = "XCreateSimpleWindow")]
    public static extern UInt64 XCreateSimpleWindow(IntPtr display, UInt64 parent, Int32 x, Int32 y, UInt32 width, UInt32 height,
        UInt32 borderWidth, UInt64 border, UInt64 background);

    /// <summary>选择要接收的事件类型</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="window">窗口句柄</param>
    /// <param name="eventMask">事件掩码</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XSelectInput(IntPtr display, UInt64 window, Int64 eventMask);

    /// <summary>映射窗口，使其可见</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="window">窗口句柄</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XMapWindow(IntPtr display, UInt64 window);

    /// <summary>设置窗口标题</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="window">窗口句柄</param>
    /// <param name="name">标题</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XStoreName(IntPtr display, UInt64 window, String name);

    /// <summary>刷新请求队列</summary>
    /// <param name="display">Display 指针</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XFlush(IntPtr display);

    /// <summary>销毁窗口</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="window">窗口句柄</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XDestroyWindow(IntPtr display, UInt64 window);

    /// <summary>取下一个事件，阻塞等待</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="e">事件结构，至少 192 字节</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XNextEvent(IntPtr display, IntPtr e);

    /// <summary>取默认屏幕的默认视觉对象</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="screen">屏幕序号</param>
    /// <returns>Visual 指针</returns>
    [DllImport("libX11.so.6")]
    public static extern IntPtr XDefaultVisual(IntPtr display, Int32 screen);

    /// <summary>取默认屏幕的默认位深</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="screen">屏幕序号</param>
    /// <returns>位深</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XDefaultDepth(IntPtr display, Int32 screen);

    /// <summary>创建图形上下文</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="drawable">目标绘制对象</param>
    /// <param name="values">可选属性值，传 0 表示默认</param>
    /// <returns>GC 指针</returns>
    [DllImport("libX11.so.6")]
    public static extern IntPtr XCreateGC(IntPtr display, UInt64 drawable, UInt64 values, IntPtr data);

    /// <summary>释放图形上下文</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="gc">GC 指针</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XFreeGC(IntPtr display, IntPtr gc);

    /// <summary>创建图像结构，像素缓冲由调用方提供</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="visual">视觉对象</param>
    /// <param name="depth">位深</param>
    /// <param name="format">图像格式，2 表示 ZPixmap</param>
    /// <param name="offset">数据偏移</param>
    /// <param name="data">像素缓冲</param>
    /// <param name="width">宽</param>
    /// <param name="height">高</param>
    /// <param name="bitmapPad">位图填充位数</param>
    /// <param name="bytesPerLine">每行字节数</param>
    /// <returns>图像指针</returns>
    [DllImport("libX11.so.6")]
    public static extern IntPtr XCreateImage(IntPtr display, IntPtr visual, UInt32 depth, Int32 format, Int32 offset,
        IntPtr data, UInt32 width, UInt32 height, Int32 bitmapPad, Int32 bytesPerLine);

    /// <summary>把图像贴到窗口</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="drawable">目标窗口</param>
    /// <param name="gc">图形上下文</param>
    /// <param name="image">图像</param>
    /// <param name="srcX">源横坐标</param>
    /// <param name="srcY">源纵坐标</param>
    /// <param name="destX">目标横坐标</param>
    /// <param name="destY">目标纵坐标</param>
    /// <param name="width">宽</param>
    /// <param name="height">高</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XPutImage(IntPtr display, UInt64 drawable, IntPtr gc, IntPtr image,
        Int32 srcX, Int32 srcY, Int32 destX, Int32 destY, UInt32 width, UInt32 height);

    /// <summary>销毁图像结构</summary>
    /// <param name="image">图像指针</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XDestroyImage(IntPtr image);

    /// <summary>等待事件到达并刷新输出缓冲</summary>
    /// <param name="display">Display 指针</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XSync(IntPtr display, Int32 discard);

    /// <summary>曝光事件</summary>
    public const Int32 Expose = 12;

    /// <summary>窗口结构变化（尺寸、位置）</summary>
    public const Int32 ConfigureNotify = 22;

    /// <summary>窗口销毁</summary>
    public const Int32 DestroyNotify = 17;

    /// <summary>鼠标按下</summary>
    public const Int32 ButtonPress = 4;

    /// <summary>鼠标抬起</summary>
    public const Int32 ButtonRelease = 5;

    /// <summary>鼠标移动</summary>
    public const Int32 MotionNotify = 6;

    /// <summary>键盘按下</summary>
    public const Int32 KeyPress = 2;

    /// <summary>键盘抬起</summary>
    public const Int32 KeyRelease = 3;

    /// <summary>曝光事件掩码</summary>
    public const Int64 ExposureMask = 1 << 15;

    /// <summary>结构变化事件掩码</summary>
    public const Int64 StructureNotifyMask = 1 << 17;

    /// <summary>鼠标按下事件掩码</summary>
    public const Int64 ButtonPressMask = 1 << 2;

    /// <summary>鼠标抬起事件掩码</summary>
    public const Int64 ButtonReleaseMask = 1 << 3;

    /// <summary>鼠标移动事件掩码</summary>
    public const Int64 PointerMotionMask = 1 << 6;

    /// <summary>键盘按下事件掩码</summary>
    public const Int64 KeyPressMask = 1 << 0;

    /// <summary>键盘抬起事件掩码</summary>
    public const Int64 KeyReleaseMask = 1 << 1;

    /// <summary>焦点变化事件掩码</summary>
    public const Int64 FocusChangeMask = 1 << 21;

    /// <summary>ZPixmap 图像格式</summary>
    public const Int32 ZPixmap = 2;

    /// <summary>焦点回退策略：交还给父窗口</summary>
    public const Int32 RevertToParent = 2;

    /// <summary>当前服务器时间戳</summary>
    public const UInt64 CurrentTime = 0;

    /// <summary>Shift 修饰键掩码</summary>
    public const Int32 ShiftMask = 1 << 0;

    /// <summary>Control 修饰键掩码</summary>
    public const Int32 ControlMask = 1 << 2;

    /// <summary>事件结构大小，XEvent 是联合体，按 192 字节分配足够容纳所有事件</summary>
    public const Int32 EventSize = 192;

    /// <summary>取事件结构首字段的事件类型</summary>
    /// <param name="e">事件指针</param>
    /// <returns>事件类型</returns>
    public static Int32 EventType(IntPtr e) => Marshal.ReadInt32(e);

    /// <summary>取事件结构里的修饰键状态</summary>
    /// <param name="e">事件指针</param>
    /// <returns>修饰键掩码</returns>
    public static Int32 EventState(IntPtr e) => Marshal.ReadInt32(e + 0x50);

    /// <summary>取配置事件的宽度</summary>
    /// <param name="e">事件指针</param>
    /// <returns>宽度</returns>
    public static Int32 EventWidth(IntPtr e) => Marshal.ReadInt32(e + 0x50);

    /// <summary>取配置事件的高度</summary>
    /// <param name="e">事件指针</param>
    /// <returns>高度</returns>
    public static Int32 EventHeight(IntPtr e) => Marshal.ReadInt32(e + 0x54);

    /// <summary>取鼠标按键事件的按钮编号</summary>
    /// <param name="e">事件指针</param>
    /// <returns>按钮编号</returns>
    public static Int32 EventButton(IntPtr e) => Marshal.ReadInt32(e + 0x54);

    /// <summary>取指针事件的横坐标</summary>
    /// <param name="e">事件指针</param>
    /// <returns>横坐标</returns>
    public static Int32 EventX(IntPtr e) => Marshal.ReadInt32(e + 0x48);

    /// <summary>取指针事件的纵坐标</summary>
    /// <param name="e">事件指针</param>
    /// <returns>纵坐标</returns>
    public static Int32 EventY(IntPtr e) => Marshal.ReadInt32(e + 0x4C);

    /// <summary>取键盘事件对应的 keysym。XKeyEvent 的 keysym 字段是 32 位，位于偏移 0x5C</summary>
    /// <param name="e">事件指针</param>
    /// <returns>keysym，未映射时为 0</returns>
    public static UInt64 EventKeysym(IntPtr e) => (UInt64)Marshal.ReadInt32(e + 0x5C);

    /// <summary>把 X11 键码换算成 keysym。Xlib 不直接暴露事件里的 keysym，需按当前键盘映射查询</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="keyCode">X 键码</param>
    /// <returns>keysym，未映射时为 0</returns>
    public static UInt64 LookupKeysym(IntPtr display, UInt32 keyCode)
    {
        if (display == IntPtr.Zero || keyCode == 0) return 0;

        // XKeycodeToKeysym 已废弃但仍是 libX11 的公开符号；返回该键码第一组（无修饰）keysym
        return (UInt64)XKeycodeToKeysym(display, keyCode, 0) & 0xFFFFFFFF;
    }

    [DllImport("libX11.so.6")]
    private static extern UInt32 XKeycodeToKeysym(IntPtr display, UInt32 keyCode, Int32 index);

    /// <summary>把 X11 keysym 换算成界面层使用的虚拟键码，与 Windows 的 VK 编号保持一致</summary>
    /// <param name="keysym">X11 keysym</param>
    /// <param name="text">可打印字符，无则为 null</param>
    /// <returns>虚拟键码</returns>
    public static Int32 ToVirtualKey(UInt64 keysym, out String? text)
    {
        text = null;

        // 可打印 ASCII 直接作为字符文本与键码
        if (keysym is >= 0x20 and < 0x7F)
        {
            text = ((Char)keysym).ToString();
            return (Int32)keysym;
        }

        // Latin-1 区附带字符
        if (keysym is >= 0xA0 and <= 0xFF)
        {
            text = ((Char)keysym).ToString();
            return 0;
        }

        return keysym switch
        {
            0xFF08 => 8,
            0xFF09 => 9,
            0xFF0D => 13,
            0xFF1B => 27,
            0xFFFF => 46,
            0xFF50 => 36,
            0xFF51 => 37,
            0xFF52 => 38,
            0xFF53 => 39,
            0xFF54 => 40,
            0xFF57 => 35,
            0xFFE1 or 0xFFE2 => 16,
            0xFFE3 or 0xFFE4 => 17,
            _ => 0,
        };
    }

    /// <summary>取键盘事件的键码</summary>
    /// <param name="e">事件指针</param>
    /// <returns>键码</returns>
    public static UInt32 EventKeyCode(IntPtr e) => (UInt32)Marshal.ReadInt32(e + 0x54) & 0xFF;

    /// <summary>释放 Xlib 返回的内存（如 XGetWMNormalHints 的提示结构）</summary>
    /// <param name="data">内存指针</param>
    [DllImport("libX11.so.6")]
    public static extern void XFree(IntPtr data);

    /// <summary>把输入焦点交给指定窗口，键盘事件只送给有焦点的窗口</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="window">窗口句柄</param>
    /// <param name="revertTo">焦点回退策略</param>
    /// <param name="time">时间戳</param>
    /// <returns>成功为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XSetInputFocus(IntPtr display, UInt64 window, Int32 revertTo, UInt64 time);

    /// <summary>取 XImage 的像素缓冲指针</summary>
    /// <param name="image">图像</param>
    /// <returns>缓冲指针</returns>
    public static IntPtr XImageData(IntPtr image) => Marshal.ReadIntPtr(image, IntPtr.Size * 2);

    /// <summary>按 XImage 记录的每行字节数计算行跨距</summary>
    /// <param name="image">图像</param>
    /// <param name="width">像素宽度</param>
    /// <returns>每行字节数</returns>
    public static Int32 XImageStride(IntPtr image, Int32 width) => width * 4;

    /// <summary>取队列中已就绪的事件，不阻塞</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="e">事件结构</param>
    /// <returns>有事件为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XPending(IntPtr display);
}
