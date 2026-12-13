using System.Runtime.InteropServices;

namespace NewLife.UI.Linux;

/// <summary>xdg-shell 协议描述符：按 wl_interface 结构手写，供 wl_registry_bind 与
/// wl_proxy_marshal_flags 使用。协议版本取 xdg-shell stable v1，语法与
/// wayland-protocols 的 xdg-shell.xml 一致，避免运行时依赖协议生成器。</summary>
internal static unsafe class WaylandProtocol
{
    private static readonly IntPtr WlSurface = NewLife.UI.Linux.WlInterface.Find("wl_surface");
    private static readonly IntPtr WlOutput = NewLife.UI.Linux.WlInterface.Find("wl_output");
    private static readonly IntPtr WlSeat = NewLife.UI.Linux.WlInterface.Find("wl_seat");

    // 消息表按请求/事件下标排列，名字只用于诊断，签名必须与协议一致
    private static readonly WlMessageSource[] WmBaseRequests =
    [
        new WlMessageSource("destroy", ""),
        new WlMessageSource("create_positioner", "n"),
        new WlMessageSource("get_xdg_surface", "no"),
        new WlMessageSource("pong", "u"),
    ];

    private static readonly WlMessageSource[] WmBaseEvents =
    [
        new WlMessageSource("ping", "u"),
    ];

    private static readonly WlMessageSource[] SurfaceRequests =
    [
        new WlMessageSource("destroy", ""),
        new WlMessageSource("get_toplevel", "n"),
        new WlMessageSource("get_popup", "noo"),
        new WlMessageSource("set_window_geometry", "iiii"),
        new WlMessageSource("ack_configure", "u"),
    ];

    private static readonly WlMessageSource[] SurfaceEvents =
    [
        new WlMessageSource("configure", "u"),
    ];

    private static readonly WlMessageSource[] ToplevelRequests =
    [
        new WlMessageSource("destroy", ""),
        new WlMessageSource("set_parent", "?o"),
        new WlMessageSource("set_title", "s"),
        new WlMessageSource("set_app_id", "s"),
        new WlMessageSource("show_window_menu", "ouii"),
        new WlMessageSource("move", "ou"),
        new WlMessageSource("resize", "ouu"),
        new WlMessageSource("set_max_size", "ii"),
        new WlMessageSource("set_min_size", "ii"),
        new WlMessageSource("set_maximized", ""),
        new WlMessageSource("unset_maximized", ""),
        new WlMessageSource("set_fullscreen", "?o"),
        new WlMessageSource("unset_fullscreen", ""),
        new WlMessageSource("set_minimized", ""),
    ];

    private static readonly WlMessageSource[] ToplevelEvents =
    [
        new WlMessageSource("configure", "iia"),
        new WlMessageSource("close", ""),
        new WlMessageSource("configure_bounds", "ii"),
        new WlMessageSource("wm_capabilities", "a"),
    ];

    private static readonly WlMessageSource[] PositionerRequests =
    [
        new WlMessageSource("destroy", ""),
        new WlMessageSource("set_size", "ii"),
        new WlMessageSource("set_anchor_rect", "iiii"),
        new WlMessageSource("set_anchor", "u"),
        new WlMessageSource("set_gravity", "u"),
        new WlMessageSource("set_constraint_adjustment", "u"),
        new WlMessageSource("set_offset", "ii"),
    ];

    private static readonly WlMessageSource[] PopupRequests =
    [
        new WlMessageSource("destroy", ""),
        new WlMessageSource("grab", "ou"),
        new WlMessageSource("reposition", "ou"),
    ];

    private static readonly WlMessageSource[] PopupEvents =
    [
        new WlMessageSource("configure", "iiii"),
        new WlMessageSource("popup_done", ""),
        new WlMessageSource("repositioned", "u"),
    ];

    private static IntPtr _wmBase;
    private static IntPtr _surface;
    private static IntPtr _toplevel;
    private static IntPtr _positioner;
    private static IntPtr _popup;

    /// <summary>xdg_wm_base 描述符</summary>
    internal static IntPtr WmBase => _wmBase == IntPtr.Zero ? _wmBase = Build("xdg_wm_base", WmBaseRequests, WmBaseEvents) : _wmBase;

    /// <summary>xdg_surface 描述符</summary>
    internal static IntPtr Surface => _surface == IntPtr.Zero ? _surface = Build("xdg_surface", SurfaceRequests, SurfaceEvents) : _surface;

    /// <summary>xdg_toplevel 描述符</summary>
    internal static IntPtr Toplevel => _toplevel == IntPtr.Zero ? _toplevel = Build("xdg_toplevel", ToplevelRequests, ToplevelEvents) : _toplevel;

    /// <summary>xdg_positioner 描述符</summary>
    internal static IntPtr Positioner => _positioner == IntPtr.Zero ? _positioner = Build("xdg_positioner", PositionerRequests, []) : _positioner;

    /// <summary>xdg_popup 描述符</summary>
    internal static IntPtr Popup => _popup == IntPtr.Zero ? _popup = Build("xdg_popup", PopupRequests, PopupEvents) : _popup;

    /// <summary>按名字取手写的协议描述符</summary>
    /// <param name="name">接口名</param>
    /// <returns>描述符指针，未知接口为 0</returns>
    internal static IntPtr Find(String name) => name switch
    {
        "xdg_wm_base" => WmBase,
        "xdg_surface" => Surface,
        "xdg_toplevel" => Toplevel,
        "xdg_positioner" => Positioner,
        "xdg_popup" => Popup,
        _ => IntPtr.Zero,
    };

    /// <summary>协议版本，取各合成器普遍支持的稳定版本</summary>
    internal const UInt32 Version = 4;

    private static IntPtr Build(String name, WlMessageSource[] requests, WlMessageSource[] events)
    {
        // wl_interface 与 wl_message 均为原生结构，这里一次性分配到非托管堆并长期持有，
        // 描述符只在进程内使用，不释放
        var messageSize = sizeof(WlMessage);
        var requestPtr = Alloc(requests.Length * messageSize);
        for (var i = 0; i < requests.Length; i++)
        {
            WriteMessage(requestPtr + i * messageSize, requests[i]);
        }

        var eventPtr = Alloc(events.Length * messageSize);
        for (var i = 0; i < events.Length; i++)
        {
            WriteMessage(eventPtr + i * messageSize, events[i]);
        }

        // wl_interface 布局（64 位）：name*, version(Int32), method_count(Int32), methods*,
        // event_count(Int32), events*。Int32 字段后各跟 4 字节填充，因此按 Int64 下标写入
        var iface = Alloc(48);
        var span = new Span<Int64>((void*)iface, 6);
        span[0] = StringToHGlobalUtf8(name).ToInt64();
        span[1] = Version | ((Int64)requests.Length << 32);
        span[2] = requestPtr.ToInt64();
        span[3] = events.Length;
        span[4] = eventPtr.ToInt64();
        span[5] = 0;
        return iface;
    }

    /// <summary>取文档级常量：wl_interface 与 wl_message 的字节大小，供分配时使用</summary>
    /// <returns>结构体字节大小</returns>
    internal static (Int32 Interface, Int32 Message) Sizes => (sizeof(WlInterface), sizeof(WlMessage));

    private static void WriteMessage(IntPtr target, WlMessageSource message)
    {
        // wl_message 布局（64 位）：name*, signature*, types**。types 为指向接口指针数组的指针
        var span = new Span<Int64>((void*)target, 3);
        span[0] = StringToHGlobalUtf8(message.Name).ToInt64();
        span[1] = StringToHGlobalUtf8(message.Signature).ToInt64();
        span[2] = IntPtr.Zero;
    }

    private static IntPtr Alloc(Int32 size)
    {
        var pointer = Marshal.AllocHGlobal(size == 0 ? 1 : size);
        new Span<Byte>((void*)pointer, size == 0 ? 1 : size).Clear();
        return pointer;
    }

    // 描述符全在 WlInterface 的静态构造期创建，名字与签名指针在此批量分配并常驻，不再释放
    private static readonly List<IntPtr> _strings = [];

    private static IntPtr StringToHGlobalUtf8(String value)
    {
        var pointer = Marshal.StringToHGlobalAnsi(value);
        _strings.Add(pointer);
        return pointer;
    }


    /// <summary>wl_interface 布局：名称、版本、请求数、请求表、事件数、事件表</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct WlInterface
    {
        public IntPtr Name;
        public Int32 Version;
        public Int32 MethodCount;
        public IntPtr Methods;
        public Int32 EventCount;
        public IntPtr Events;
    }

    /// <summary>wl_message 布局：名称、签名、类型表</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct WlMessage
    {
        public IntPtr Name;
        public IntPtr Signature;
        public IntPtr Types;
    }

    private readonly record struct WlMessageSource(String Name, String Signature);
}
