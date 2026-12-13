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

    /// <summary>取队列中已就绪的事件，不阻塞</summary>
    /// <param name="display">Display 指针</param>
    /// <param name="e">事件结构</param>
    /// <returns>有事件为真</returns>
    [DllImport("libX11.so.6")]
    public static extern Int32 XPending(IntPtr display);
}
