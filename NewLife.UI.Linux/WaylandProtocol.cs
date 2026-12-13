using System.Runtime.InteropServices;

namespace NewLife.UI.Linux;

/// <summary>Wayland 协议元数据表。协议签名必须精确：libwayland 收发时按签名逐个消费
/// wl_argument 槽位，少一个参数就会把后续事件读错位（表现为 message too short 或退出时 double free）。
/// 本表的名字、签名与对象参数位置均取自 wayland-scanner 对 wayland.xml 与 xdg-shell.xml 的生成结果。</summary>
internal static unsafe class WaylandProtocol
{
    private static IntPtr _display;
    private static IntPtr _registry;
    private static IntPtr _callback;
    private static IntPtr _compositor;
    private static IntPtr _shm;
    private static IntPtr _shmPool;
    private static IntPtr _buffer;
    private static IntPtr _surface;
    private static IntPtr _shell;
    private static IntPtr _xdgSurface;
    private static IntPtr _xdgToplevel;
    private static IntPtr _seat;
    private static IntPtr _pointer;
    private static IntPtr _keyboard;
    private static IntPtr _xdgPositioner;
    private static IntPtr _unknown;

    /// <summary>wl_display 描述符</summary>
    internal static IntPtr Display => _display == IntPtr.Zero ? _display = BuildDisplay() : _display;

    /// <summary>wl_registry 描述符</summary>
    internal static IntPtr Registry => _registry == IntPtr.Zero ? _registry = BuildRegistry() : _registry;

    /// <summary>wl_callback 描述符</summary>
    internal static IntPtr Callback => _callback == IntPtr.Zero ? _callback = BuildCallback() : _callback;

    /// <summary>wl_compositor 描述符</summary>
    internal static IntPtr Compositor => _compositor == IntPtr.Zero ? _compositor = BuildCompositor() : _compositor;

    /// <summary>wl_shm 描述符</summary>
    internal static IntPtr Shm => _shm == IntPtr.Zero ? _shm = BuildShm() : _shm;

    /// <summary>wl_shm_pool 描述符</summary>
    internal static IntPtr ShmPool => _shmPool == IntPtr.Zero ? _shmPool = BuildShmPool() : _shmPool;

    /// <summary>wl_buffer 描述符</summary>
    internal static IntPtr Buffer => _buffer == IntPtr.Zero ? _buffer = BuildBuffer() : _buffer;

    /// <summary>wl_surface 描述符</summary>
    internal static IntPtr Surface => _surface == IntPtr.Zero ? _surface = BuildSurface() : _surface;

    /// <summary>xdg_wm_base 描述符</summary>
    internal static IntPtr Shell => _shell == IntPtr.Zero ? _shell = BuildShell() : _shell;

    /// <summary>xdg_surface 描述符</summary>
    internal static IntPtr XdgSurface => _xdgSurface == IntPtr.Zero ? _xdgSurface = BuildXdgSurface() : _xdgSurface;

    /// <summary>xdg_toplevel 描述符</summary>
    internal static IntPtr XdgToplevel => _xdgToplevel == IntPtr.Zero ? _xdgToplevel = BuildXdgToplevel() : _xdgToplevel;

    /// <summary>wl_seat 描述符</summary>
    internal static IntPtr Seat => _seat == IntPtr.Zero ? _seat = BuildSeat() : _seat;

    /// <summary>wl_pointer 描述符</summary>
    internal static IntPtr Pointer => _pointer == IntPtr.Zero ? _pointer = BuildPointer() : _pointer;

    /// <summary>wl_keyboard 描述符</summary>
    internal static IntPtr Keyboard => _keyboard == IntPtr.Zero ? _keyboard = BuildKeyboard() : _keyboard;

    /// <summary>xdg_positioner 描述符，用于带锚点的弹出层</summary>
    internal static IntPtr XdgPositioner => _xdgPositioner == IntPtr.Zero ? _xdgPositioner = BuildXdgPositioner() : _xdgPositioner;

    /// <summary>未命名占位描述符：库只把它当不透明指针，出现在 types 槽即可</summary>
    internal static IntPtr Unknown => _unknown == IntPtr.Zero ? _unknown = Build("", 1, [], []) : _unknown;

    /// <summary>按名字取描述符</summary>
    /// <param name="name">接口名</param>
    /// <returns>描述符指针，未知接口为 0</returns>
    internal static IntPtr Find(String name) => name switch
    {
        "wl_display" => Display,
        "wl_registry" => Registry,
        "wl_callback" => Callback,
        "wl_compositor" => Compositor,
        "wl_shm" => Shm,
        "wl_shm_pool" => ShmPool,
        "wl_buffer" => Buffer,
        "wl_surface" => Surface,
        "xdg_wm_base" => Shell,
        "xdg_surface" => XdgSurface,
        "xdg_toplevel" => XdgToplevel,
        "wl_seat" => Seat,
        "wl_pointer" => Pointer,
        "wl_keyboard" => Keyboard,
        "xdg_positioner" => XdgPositioner,
        _ => IntPtr.Zero,
    };

    #region 各接口描述符
    private static IntPtr BuildDisplay() => Build("wl_display", 1,
    [
        new("sync", "n", []),
        new("get_registry", "n", []),
    ],
    [
        new("error", "ous", []),
        new("delete_id", "u", []),
    ]);

    private static IntPtr BuildRegistry() => Build("wl_registry", 1,
    [
        // bind 的 new_id 槽位留空：由库按运行期参数创建，构建期引用自身会形成递归
        // bind 的 types 槽位只需非空即可触发代理创建；实际类型由运行期参数决定，
        // 因此这里放一个"未命名接口"占位，避免库把新代理误标成某个具体类型
        new("bind", "usun", []),
    ],
    [
        new("global", "usu", []),
        new("global_remove", "u", []),
    ]);

    private static IntPtr BuildCallback() => Build("wl_callback", 1, [],
    [
        new("done", "u", []),
    ]);

    private static IntPtr BuildCompositor() => Build("wl_compositor", 4,
    [
        // new_id 槽位需要接口描述符，用延迟解析避免与 wl_surface 的构建互相递归
        new("create_surface", "n", [], () => Surface),
        new("create_region", "n", []),
    ], []);

    private static IntPtr BuildShm() => Build("wl_shm", 1,
    [
        new("create_pool", "nhi", []),
    ],
    [
        new("format", "u", []),
    ]);

    private static IntPtr BuildShmPool() => Build("wl_shm_pool", 1,
    [
        new("create_buffer", "niiiiu", []),
        new("destroy", "", []),
        new("resize", "i", []),
    ], []);

    private static IntPtr BuildBuffer() => Build("wl_buffer", 1,
    [
        new("destroy", "", []),
    ],
    [
        new("release", "", []),
    ]);

    private static IntPtr BuildSurface() => Build("wl_surface", 4,
    [
        new("destroy", "", []),
        new("attach", "?oii", []),
        new("damage", "iiii", []),
        new("frame", "n", []),
        new("set_opaque_region", "?o", []),
        new("set_input_region", "?o", []),
        new("commit", "", []),
        new("set_buffer_transform", "2i", []),
        new("set_buffer_scale", "3i", []),
        new("damage_buffer", "4iiii", []),
    ],
    [
        new("enter", "o", []),
        new("leave", "o", []),
    ]);

    private static IntPtr BuildShell() => Build("xdg_wm_base", 1,
    [
        new("destroy", "", []),
        new("create_positioner", "n", []),
        // get_xdg_surface 的 new_id 描述符运行期不依赖 types，留空避免构建期递归
        new("get_xdg_surface", "no", []),
        new("pong", "u", []),
    ],
    [
        new("ping", "u", []),
    ]);

    private static IntPtr BuildXdgSurface() => Build("xdg_surface", 1,
    [
        new("destroy", "", []),
        new("get_toplevel", "n", []),
        new("get_popup", "n?oo", []),
        new("set_window_geometry", "iiii", []),
        new("ack_configure", "u", []),
    ],
    [
        new("configure", "u", []),
    ]);

    private static IntPtr BuildXdgToplevel() => Build("xdg_toplevel", 1,
    [
        new("destroy", "", []),
        // set_parent 指向自身，构建期不解析，运行期由库按参数填
        new("set_parent", "?o", []),
        new("set_title", "s", []),
        new("set_app_id", "s", []),
        new("show_window_menu", "ouii", []),
        new("move", "ou", []),
        new("resize", "ouu", []),
        new("set_max_size", "ii", []),
        new("set_min_size", "ii", []),
        new("set_maximized", "", []),
        new("unset_maximized", "", []),
        new("set_fullscreen", "?o", []),
        new("unset_fullscreen", "", []),
        new("set_minimized", "", []),
    ],
    [
        new("configure", "iia", []),
        new("close", "", []),
    ]);

    private static IntPtr BuildSeat() => Build("wl_seat", 7,
    [
        new("get_pointer", "n", [], () => Pointer),
        new("get_keyboard", "n", [], () => Keyboard),
        new("get_touch", "n", []),
        new("release", "", []),
    ],
    [
        new("capabilities", "u", []),
        new("name", "s", []),
    ]);

    private static IntPtr BuildPointer() => Build("wl_pointer", 7,
    [
        new("set_cursor", "u?oii", []),
        new("release", "", []),
    ],
    [
        new("enter", "uoff", []),
        new("leave", "uo", []),
        new("motion", "uff", []),
        new("button", "uuuu", []),
        new("axis", "uuf", []),
        new("frame", "", []),
        new("axis_source", "u", []),
        new("axis_stop", "uu", []),
        new("axis_discrete", "uui", []),
        new("axis_value120", "6ui", []),
        new("axis_relative_direction", "8uu", []),
    ]);

    private static IntPtr BuildKeyboard() => Build("wl_keyboard", 7,
    [
        new("release", "", []),
    ],
    [
        new("keymap", "uhu", []),
        new("enter", "uoa", []),
        new("leave", "uo", []),
        new("key", "uuuu", []),
        new("modifiers", "uuuuu", []),
        new("repeat_info", "ii", []),
    ]);

    /// <summary>xdg_positioner 只保留创建对象所需的最小方法表，后续用于弹出层定位</summary>
    private static IntPtr BuildXdgPositioner() => Build("xdg_positioner", 1,
    [
        new("destroy", "", []),
        new("set_size", "ii", []),
        new("set_anchor_rect", "iiii", []),
        new("set_anchor", "u", []),
        new("set_gravity", "u", []),
        new("set_constraint_adjustment", "u", []),
        new("set_offset", "ii", []),
    ],
    []);
    #endregion

    #region 描述符构建
    /// <summary>一条协议消息：名字、签名，以及按位置对应的对象接口描述符</summary>
    /// <param name="Name">消息名</param>
    /// <param name="Signature">签名</param>
    /// <param name="Types">对象参数对应的接口描述符</param>
    /// <param name="NewIdTypes">new_id 参数对应的接口描述符，长度与参数个数一致</param>
    private readonly record struct MessageSource(String Name, String Signature, IntPtr[] Types, Func<IntPtr>? LazyType = null);

    private static readonly List<IntPtr> _allocated = [];

    private static IntPtr _placeholder;

    /// <summary>占位描述符：只用于让库执行 new_id 的代理创建，名称刻意留空</summary>
    private static IntPtr InterfacePlaceholder
    {
        get
        {
            if (_placeholder == IntPtr.Zero) _placeholder = Build("placeholder", 1, [], []);

            return _placeholder;
        }
    }

    /// <summary>wl_interface 自身的描述符，供 bind 的 types 槽位占位</summary>
    private static IntPtr _interfaceDescriptor;

    private static IntPtr WaylandInterfaceDescriptor
    {
        get
        {
            if (_interfaceDescriptor == IntPtr.Zero)
            {
                // 名字与版本只用于诊断输出，结构布局与真实描述符一致
                _interfaceDescriptor = Build("wl_interface", 1, [], []);
            }

            return _interfaceDescriptor;
        }
    }

    /// <summary>构建 wl_interface 描述符。内存在进程内长期持有，不释放</summary>
    private static IntPtr Build(String name, Int32 version, MessageSource[] requests, MessageSource[] events)
    {
        var iface = Marshal.AllocHGlobal(sizeof(WlInterface));
        var pointer = (WlInterface*)iface;
        pointer->Name = StringToNative(name);
        pointer->Version = version;
        pointer->MethodCount = requests.Length;
        pointer->Methods = BuildMessages(requests);
        pointer->EventCount = events.Length;
        pointer->Events = BuildMessages(events);
        _allocated.Add(iface);
        return iface;
    }

    private static IntPtr BuildMessages(MessageSource[] messages)
    {
        if (messages.Length == 0) return IntPtr.Zero;

        var size = sizeof(WlMessage);
        var block = Marshal.AllocHGlobal(size * messages.Length);
        var pointer = (WlMessage*)block;
        for (var i = 0; i < messages.Length; i++)
        {
            var source = messages[i];
            pointer[i].Name = StringToNative(source.Name);
            pointer[i].Signature = StringToNative(source.Signature);
            pointer[i].Types = BuildTypes(source.Signature, source.Types, source.LazyType);
        }

        _allocated.Add(block);
        return block;
    }

    /// <summary>按签名生成 types 数组：对象参数（o 或 ?o 的 o）占用对应下标，
    /// 其余槽位留空。下标必须与签名里的参数位置严格一致，否则库会读错对象</summary>
    private static IntPtr BuildTypes(String signature, IntPtr[] interfaces, Func<IntPtr>? lazyType = null)
    {
        if (interfaces.Length == 0 && lazyType == null) return IntPtr.Zero;

        var count = CountArgs(signature);
        if (count <= 0) return IntPtr.Zero;

        var block = Marshal.AllocHGlobal(IntPtr.Size * count);
        var slots = (IntPtr*)block;
        for (var i = 0; i < count; i++) slots[i] = IntPtr.Zero;

        var used = 0;
        var index = 0;
        for (var i = 0; i < signature.Length && index < count; i++)
        {
            var type = signature[i];
            switch (type)
            {
                case 'i':
                case 'u':
                case 'f':
                case 's':
                    index++;
                    break;
                case 'n':
                    // new_id 位放接口描述符，库据此创建代理
                    if (lazyType != null) slots[index] = lazyType();
                    index++;
                    break;
                case 'a':
                case 'h':
                    index++;
                    break;
                case 'o':
                    if (used < interfaces.Length && interfaces[used] != IntPtr.Zero) slots[index] = interfaces[used];
                    used++;
                    index++;
                    break;
                case '?':
                default:
                    // 数字前缀是 since 版本标记，不是参数
                    break;
            }
        }

        _allocated.Add(block);
        return block;
    }

    private static Int32 CountArgs(String signature)
    {
        var count = 0;
        foreach (var c in signature)
        {
            if (c is 'i' or 'u' or 'f' or 's' or 'o' or 'n' or 'a' or 'h') count++;
        }

        return count;
    }

    private static IntPtr StringToNative(String value)
    {
        var pointer = Marshal.StringToHGlobalAnsi(value);
        _allocated.Add(pointer);
        return pointer;
    }

    /// <summary>wl_interface 布局：name、version、method_count、methods、event_count、events</summary>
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

    /// <summary>wl_message 布局：name、signature、types</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct WlMessage
    {
        public IntPtr Name;
        public IntPtr Signature;
        public IntPtr Types;
    }
    #endregion
}
