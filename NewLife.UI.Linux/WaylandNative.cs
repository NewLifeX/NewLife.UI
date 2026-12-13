using System.Runtime.InteropServices;

namespace NewLife.UI.Linux;

/// <summary>Wayland 客户端最小互操作：只覆盖创建 xdg 顶层窗口、提交共享内存缓冲所需的部分。
/// 协议绑定按 wl_registry 广播的接口名进行，不依赖 xdg-shell 的额外头文件</summary>
public static unsafe class WaylandNative
{
    private const String Lib = "libwayland-client.so.0";

    /// <summary>wayland-client 是否可用</summary>
    public static Boolean IsAvailable => EnsureLoaded();

    private static Boolean _loaded;
    private static Boolean _available;
    private static readonly Object _sync = new();

    /// <summary>尝试加载原生库；缺失时返回 false，不抛异常</summary>
    /// <returns>可用为真</returns>
    public static Boolean EnsureLoaded()
    {
        lock (_sync)
        {
            if (_loaded) return _available;

            _loaded = true;
            try
            {
                _available = NativeLibrary.TryLoad(Lib, out _);
            }
            catch
            {
                _available = false;
            }

            return _available;
        }
    }

    [DllImport(Lib, EntryPoint = "wl_display_connect", ExactSpelling = true)]
    private static extern IntPtr DisplayConnect(String? name);

    [DllImport(Lib, EntryPoint = "wl_display_disconnect", ExactSpelling = true)]
    private static extern void DisplayDisconnect(IntPtr display);

    [DllImport(Lib, EntryPoint = "wl_display_flush", ExactSpelling = true)]
    private static extern Int32 DisplayFlush(IntPtr display);

    [DllImport(Lib, EntryPoint = "wl_display_roundtrip", ExactSpelling = true)]
    private static extern Int32 DisplayRoundtrip(IntPtr display);

    [DllImport(Lib, EntryPoint = "wl_display_dispatch_pending", ExactSpelling = true)]
    private static extern Int32 DisplayDispatchPending(IntPtr display);

    [DllImport(Lib, EntryPoint = "wl_proxy_marshal_flags", ExactSpelling = true)]
    private static extern IntPtr DisplayGetRegistry(IntPtr display, UInt32 opcode, IntPtr iface, UInt32 version, UInt32 flags, IntPtr args);

    [DllImport(Lib, EntryPoint = "wl_proxy_add_listener", ExactSpelling = true)]
    private static extern Int32 ProxyAddListener(IntPtr proxy, IntPtr listener, IntPtr data);

    [DllImport(Lib, EntryPoint = "wl_proxy_destroy", ExactSpelling = true)]
    private static extern void ProxyDestroy(IntPtr proxy);

    [DllImport(Lib, EntryPoint = "wl_proxy_marshal_flags", ExactSpelling = true)]
    private static extern IntPtr ProxyMarshalFlags(IntPtr proxy, UInt32 opcode, IntPtr @interface, UInt32 version, UInt32 flags, IntPtr args);


    [DllImport(Lib, EntryPoint = "wl_compositor_create_surface", ExactSpelling = true)]
    private static extern IntPtr CompositorCreateSurface(IntPtr compositor);

    [DllImport(Lib, EntryPoint = "wl_surface_attach", ExactSpelling = true)]
    private static extern void SurfaceAttach(IntPtr surface, IntPtr buffer, Int32 x, Int32 y);

    [DllImport(Lib, EntryPoint = "wl_surface_damage_buffer", ExactSpelling = true)]
    private static extern void SurfaceDamageBuffer(IntPtr surface, Int32 x, Int32 y, Int32 width, Int32 height);

    [DllImport(Lib, EntryPoint = "wl_surface_commit", ExactSpelling = true)]
    private static extern void SurfaceCommit(IntPtr surface);

    [DllImport(Lib, EntryPoint = "wl_surface_destroy", ExactSpelling = true)]
    private static extern void SurfaceDestroy(IntPtr surface);

    [DllImport(Lib, EntryPoint = "wl_shm_create_pool", ExactSpelling = true)]
    private static extern IntPtr ShmCreatePool(IntPtr shm, Int32 fd, Int32 size);

    [DllImport(Lib, EntryPoint = "wl_shm_pool_create_buffer", ExactSpelling = true)]
    private static extern IntPtr ShmPoolCreateBuffer(IntPtr pool, Int32 offset, Int32 width, Int32 height, Int32 stride, UInt32 format);

    [DllImport("libc", EntryPoint = "memfd_create", ExactSpelling = true)]
    private static extern Int32 MemfdCreate(String name, UInt32 flags);

    [DllImport("libc", EntryPoint = "ftruncate", ExactSpelling = true)]
    private static extern Int32 Ftruncate(Int32 fd, Int64 length);

    [DllImport("libc", EntryPoint = "mmap", ExactSpelling = true)]
    private static extern IntPtr MMap(IntPtr address, UIntPtr length, Int32 prot, Int32 flags, Int32 fd, Int64 offset);

    [DllImport("libc", EntryPoint = "munmap", ExactSpelling = true)]
    private static extern Int32 MUnmap(IntPtr address, UIntPtr length);

    [DllImport("libc", EntryPoint = "close", ExactSpelling = true)]
    private static extern Int32 CloseFd(Int32 fd);

    /// <summary>连接默认 Wayland 显示服务器</summary>
    /// <param name="name">显示名，null 表示按 WAYLAND_DISPLAY 环境变量</param>
    /// <returns>显示连接指针，失败时为 0</returns>
    public static IntPtr Connect(String? name = null)
    {
        if (!EnsureLoaded()) return IntPtr.Zero;

        try
        {
            var display = DisplayConnect(name);
            if (display != IntPtr.Zero) _lastDisplay = display;
            return display;
        }
        catch
        {
            return IntPtr.Zero;
        }
    }

    /// <summary>断开显示连接</summary>
    /// <param name="display">显示连接</param>
    public static void Disconnect(IntPtr display)
    {
        if (display == IntPtr.Zero) return;

        try
        {
            DisplayDisconnect(display);
        }
        catch
        {
        }
    }

    /// <summary>刷新并同步一次，确保请求送达合成器</summary>
    /// <param name="display">显示连接</param>
    /// <returns>成功为真</returns>
    public static Boolean Roundtrip(IntPtr display)
    {
        if (display == IntPtr.Zero) return false;

        try
        {
            DisplayFlush(display);
            return DisplayRoundtrip(display) >= 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>取注册表对象，用于枚举并绑定全局接口</summary>
    /// <param name="display">显示连接</param>
    /// <returns>注册表指针</returns>
    public static IntPtr GetRegistry(IntPtr display)
    {
        if (display == IntPtr.Zero) return IntPtr.Zero;

        try
        {
            var iface = WlInterface.Find("wl_registry");
            return iface == IntPtr.Zero ? IntPtr.Zero : DisplayGetRegistry(display, 1, iface, 1, 0, IntPtr.Zero);
        }
        catch
        {
            return IntPtr.Zero;
        }
    }

    /// <summary>按全局接口名与版本绑定对象</summary>
    /// <param name="registry">注册表</param>
    /// <param name="name">全局名</param>
    /// <param name="interfaceName">接口名，如 "wl_compositor"</param>
    /// <param name="version">版本</param>
    /// <returns>绑定后的对象指针</returns>
    public static IntPtr Bind(IntPtr registry, UInt32 name, String interfaceName, UInt32 version)
    {
        if (registry == IntPtr.Zero || interfaceName == null) return IntPtr.Zero;

        try
        {
            var iface = WlInterface.Find(interfaceName);
            if (iface == IntPtr.Zero) return IntPtr.Zero;

            // wl_registry_bind 是宏：wl_proxy_marshal_flags(registry, WL_REGISTRY_BIND=0, &wl_registry_interface, version, 0, name, interfaceName, version, iface)
            // 注意最后一个参数是「被绑定接口的描述符」，返回对象类型由协议定义，不需要调用方提供 out 指针
            var wlInterface = WlInterface.Find("wl_interface");
            if (wlInterface == IntPtr.Zero) return IntPtr.Zero;

            var nameBytes = System.Runtime.InteropServices.Marshal.StringToHGlobalAnsi(interfaceName);
            var args = stackalloc Int64[6];
            args[0] = name;
            args[1] = nameBytes.ToInt64();
            args[2] = version;
            args[3] = iface.ToInt64();

            // 第 5 个参数是新对象的存储位置：wl_proxy_marshal_flags 直接判空而不写入，
            // 必须由调用方提供可写内存，否则返回空对象
            var created = IntPtr.Zero;
            args[4] = (Int64)(&created);
            try
            {
                // 返回对象的接口类型是 wl_interface，不是被绑定接口本身
                ProxyMarshalFlags(registry, 0, wlInterface, version, 0, (IntPtr)args);
                return created;
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FreeHGlobal(nameBytes);
            }
        }
        catch
        {
            return IntPtr.Zero;
        }
    }

    /// <summary>创建 wl_surface</summary>
    /// <param name="compositor">wl_compositor 对象</param>
    /// <returns>surface 指针</returns>
    public static IntPtr CreateSurface(IntPtr compositor)
    {
        if (compositor == IntPtr.Zero) return IntPtr.Zero;

        try
        {
            return CompositorCreateSurface(compositor);
        }
        catch
        {
            return IntPtr.Zero;
        }
    }

    /// <summary>通用代理调用：按 opcode 发送请求并可选收集新对象</summary>
    /// <param name="proxy">代理对象</param>
    /// <param name="opcode">请求序号</param>
    /// <param name="interfaceName">返回对象的接口名，可为空</param>
    /// <param name="version">接口版本</param>
    /// <param name="args">参数指针</param>
    /// <returns>新对象指针，无新对象时为 0</returns>
    public static IntPtr Marshal(IntPtr proxy, UInt32 opcode, String? interfaceName, UInt32 version, IntPtr args)
    {
        if (proxy == IntPtr.Zero) return IntPtr.Zero;

        try
        {
            var iface = interfaceName == null ? IntPtr.Zero : WlInterface.Find(interfaceName);
            return (IntPtr)ProxyMarshalFlags(proxy, opcode, iface, version, 0, args);
        }
        catch
        {
            return IntPtr.Zero;
        }
    }
    /// <summary>创建共享内存缓冲：失败时返回 0，不抛异常</summary>
    /// <param name="display">显示连接</param>
    /// <param name="shm">wl_shm 对象</param>
    /// <param name="width">像素宽度</param>
    /// <param name="height">像素高度</param>
    /// <param name="stride">行字节数</param>
    /// <param name="pool">返回的 wl_shm_pool</param>
    /// <param name="buffer">返回的 wl_buffer</param>
    /// <returns>映射后的像素首地址</returns>
    public static IntPtr CreateShmBuffer(IntPtr display, IntPtr shm, Int32 width, Int32 height, Int32 stride, out IntPtr pool, out IntPtr buffer)
    {
        pool = IntPtr.Zero;
        buffer = IntPtr.Zero;
        if (display == IntPtr.Zero || shm == IntPtr.Zero || width <= 0 || height <= 0 || stride <= 0) return IntPtr.Zero;

        var size = stride * height;
        var fd = MemfdCreate("newlife-ui", 1);
        if (fd < 0) return IntPtr.Zero;

        try
        {
            if (Ftruncate(fd, size) != 0) return IntPtr.Zero;

            pool = ShmCreatePool(shm, fd, size);
            if (pool == IntPtr.Zero) return IntPtr.Zero;

            buffer = ShmPoolCreateBuffer(pool, 0, width, height, stride, Argb8888);
            if (buffer == IntPtr.Zero) return IntPtr.Zero;

            var data = MMap(IntPtr.Zero, (UIntPtr)size, 3, 1, fd, 0);
            return data == (IntPtr)(-1) ? IntPtr.Zero : data;
        }
        finally
        {
            // 协议对象与映射都持有 fd 引用，用户态 fd 可以立即关闭
            CloseFd(fd);
        }
    }

    /// <summary>wl_shm 的 ARGB8888 像素格式</summary>
    internal const UInt32 Argb8888 = 0;

    /// <summary>设置 xdg_toplevel 标题</summary>
    /// <param name="toplevel">xdg_toplevel</param>
    /// <param name="title">标题</param>
    public static void SetTitle(IntPtr toplevel, String title)
    {
        if (toplevel == IntPtr.Zero) return;

        var pointer = System.Runtime.InteropServices.Marshal.StringToHGlobalAnsi(title);
        try
        {
            ProxyMarshalFlags(toplevel, 2, IntPtr.Zero, 0, 0, pointer);
        }
        catch
        {
            // 合成器不支持标题时静默降级
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(pointer);
        }
    }

    /// <summary>提交 surface，用于首次不带缓冲的提交</summary>
    /// <param name="surface">wl_surface</param>
    public static void CommitSurface(IntPtr surface)
    {
        if (surface == IntPtr.Zero) return;

        try
        {
            SurfaceCommit(surface);
        }
        catch
        {
        }
    }

    /// <summary>标记 surface 脏区</summary>
    /// <param name="surface">wl_surface</param>
    /// <param name="x">左</param>
    /// <param name="y">上</param>
    /// <param name="width">宽</param>
    /// <param name="height">高</param>
    public static void DamageBuffer(IntPtr surface, Int32 x, Int32 y, Int32 width, Int32 height)
    {
        if (surface == IntPtr.Zero) return;

        try
        {
            SurfaceDamageBuffer(surface, x, y, width, height);
        }
        catch
        {
        }
    }

    /// <summary>挂载缓冲</summary>
    /// <param name="surface">wl_surface</param>
    /// <param name="buffer">wl_buffer</param>
    /// <param name="x">偏移 X</param>
    /// <param name="y">偏移 Y</param>
    public static void AttachBuffer(IntPtr surface, IntPtr buffer, Int32 x, Int32 y)
    {
        if (surface == IntPtr.Zero) return;

        try
        {
            SurfaceAttach(surface, buffer, x, y);
        }
        catch
        {
        }
    }

    /// <summary>销毁 surface 并注销代理</summary>
    /// <param name="surface">wl_surface</param>
    public static void DestroySurface(IntPtr surface)
    {
        if (surface == IntPtr.Zero) return;

        try
        {
            SurfaceDestroy(surface);
        }
        catch
        {
        }
    }

    /// <summary>注销并释放代理对象</summary>
    /// <param name="proxy">代理对象</param>
    public static void DestroyProxy(IntPtr proxy)
    {
        if (proxy == IntPtr.Zero) return;

        try
        {
            ProxyDestroy(proxy);
        }
        catch
        {
        }
    }

    /// <summary>派发已到达的事件而不阻塞</summary>
    /// <param name="display">显示连接</param>
    /// <returns>派发数</returns>
    public static Int32 DispatchPending(IntPtr display)
    {
        if (display == IntPtr.Zero) return 0;

        try
        {
            return DisplayDispatchPending(display);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>为代理绑定单一事件回调。xdg_wm_base、xdg_surface、xdg_toplevel 的事件槽位很少，
    /// 每种对象只保留一个监听器，多余槽位填 0</summary>
    /// <param name="proxy">代理对象</param>
    /// <param name="kind">对象种类</param>
    /// <returns>绑定结果的错误码，0 为成功</returns>
    public static Int32 SetListener(IntPtr proxy, ListenerKind kind)
    {
        if (proxy == IntPtr.Zero) return -1;

        try
        {
            return ProxyAddListener(proxy, GetListener(kind), IntPtr.Zero);
        }
        catch
        {
            return -1;
        }
    }

    /// <summary>监听器种类</summary>
    public enum ListenerKind
    {
        /// <summary>xdg_wm_base：ping</summary>
        WmBasePing,

        /// <summary>xdg_surface：configure</summary>
        XdgSurfaceConfigure,

        /// <summary>xdg_toplevel：configure/close</summary>
        ToplevelConfigure,
    }

    /// <summary>合成器下发 xdg_surface 配置时的 serial，用于 ack</summary>
    internal static UInt32 LastConfigureSerial;

    /// <summary>最近一次 xdg_toplevel 配置的宽度</summary>
    internal static Int32 LastConfigureWidth;

    /// <summary>最近一次 xdg_toplevel 配置的高度</summary>
    internal static Int32 LastConfigureHeight;

    /// <summary>合成器要求关闭窗口</summary>
    internal static Boolean CloseRequested;

    /// <summary>订阅了配置/关闭通知的窗口，事件回调在此做转发。</summary>
    internal static WaylandWindow? Window { get; set; }

    private static IntPtr _wmBaseSlots;
    private static IntPtr _surfaceSlots;
    private static IntPtr _toplevelSlots;

    // 回调实例必须长期存活，否则原生侧调用时委托已被回收
    private static readonly WmBasePingDelegate _wmBasePing = OnWmBasePing;
    private static readonly XdgSurfaceConfigureDelegate _surfaceConfigure = OnSurfaceConfigure;
    private static readonly ToplevelConfigureDelegate _toplevelConfigure = OnToplevelConfigure;
    private static readonly ToplevelCloseDelegate _toplevelClose = OnToplevelClose;

    private static IntPtr GetListener(ListenerKind kind)
    {
        switch (kind)
        {
            case ListenerKind.WmBasePing:
                if (_wmBaseSlots == IntPtr.Zero)
                {
                    var slots = AllocSlots(2);
                    WriteSlot(slots, 0, _wmBasePing);
                    _wmBaseSlots = slots;
                }
                return _wmBaseSlots;

            case ListenerKind.XdgSurfaceConfigure:
                if (_surfaceSlots == IntPtr.Zero)
                {
                    var slots = AllocSlots(2);
                    WriteSlot(slots, 0, _surfaceConfigure);
                    _surfaceSlots = slots;
                }
                return _surfaceSlots;

            default:
                if (_toplevelSlots == IntPtr.Zero)
                {
                    var slots = AllocSlots(3);
                    WriteSlot(slots, 0, _toplevelConfigure);
                    WriteSlot(slots, 1, _toplevelClose);
                    _toplevelSlots = slots;
                }
                return _toplevelSlots;
        }
    }

    private static IntPtr AllocSlots(Int32 count)
    {
        var slots = System.Runtime.InteropServices.Marshal.AllocHGlobal(count * IntPtr.Size);
        new Span<Int64>((void*)slots, count).Clear();
        return slots;
    }

    private static void WriteSlot(IntPtr slots, Int32 index, Delegate callback)
    {
        var pointer = System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate(callback);
        ((IntPtr*)slots)[index] = pointer;
    }

    private static void OnWmBasePing(IntPtr data, IntPtr wmBase, UInt32 serial)
    {
        // ping 必须回 pong，否则合成器判定客户端无响应
        try
        {
            ProxyMarshalFlags(wmBase, 3, IntPtr.Zero, 0, 0, (IntPtr)(&serial));
        }
        catch
        {
        }
    }

    private static void OnSurfaceConfigure(IntPtr data, IntPtr xdgSurface, UInt32 serial)
    {
        // 先 ack 表示已处理，此后提交带缓冲的 surface 才会真正上屏
        LastConfigureSerial = serial;
        try
        {
            ProxyMarshalFlags(xdgSurface, 4, IntPtr.Zero, 0, 0, (IntPtr)(&serial));
        }
        catch
        {
        }

        Window?.NotifyConfigured();
    }

    private static void OnToplevelConfigure(IntPtr data, IntPtr toplevel, Int32 width, Int32 height, IntPtr states)
    {
        // 宽高为 0 表示由客户端自行决定尺寸
        if (width > 0) LastConfigureWidth = width;
        if (height > 0) LastConfigureHeight = height;
    }

    private static void OnToplevelClose(IntPtr data, IntPtr toplevel)
    {
        CloseRequested = true;
        Window?.NotifyClosed();
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlobalCallback(IntPtr data, IntPtr registry, UInt32 name, IntPtr @interface, UInt32 version);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlobalOrderCallback(IntPtr data, IntPtr registry, UInt32 name, IntPtr @interface, UInt32 version);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void WmBasePingDelegate(IntPtr data, IntPtr wmBase, UInt32 serial);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void XdgSurfaceConfigureDelegate(IntPtr data, IntPtr xdgSurface, UInt32 serial);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void ToplevelConfigureDelegate(IntPtr data, IntPtr toplevel, Int32 width, Int32 height, IntPtr states);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void ToplevelCloseDelegate(IntPtr data, IntPtr toplevel);

    /// <summary>遍历 wl_registry 的全局接口，把接口名追加到给定列表。
    /// 监听器回调在原生侧调用，因此委托必须存活到枚举结束</summary>
    /// <param name="registry">wl_registry</param>
    /// <param name="names">收集接口名的列表</param>
    /// <param name="display">显示连接，为空时用最近一次连接</param>
    public static void EnumerateGlobals(IntPtr registry, IList<String> names, IntPtr display = default)
    {
        if (registry == IntPtr.Zero || names == null) return;

        // wl_registry_listener 第一个成员是 global 回调：(data, registry, name, interface*, version)
        GlobalCallback callback = (data, reg, name, iface, version) =>
        {
            try
            {
                var text = System.Runtime.InteropServices.Marshal.PtrToStringUTF8(iface);
                if (!String.IsNullOrEmpty(text)) names.Add(text!);
            }
            catch
            {
                // 单个接口解析失败不影响其余枚举
            }
        };

        var slots = AllocSlots(3);
        WriteSlot(slots, 0, callback);

        try
        {
            ProxyAddListener(registry, slots, IntPtr.Zero);
            DisplayRoundtrip(display == IntPtr.Zero ? _lastDisplay : display);
        }
        finally
        {
            GC.KeepAlive(callback);
        }
    }

    /// <summary>枚举注册表全局接口，同时返回每个接口的位序与广播版本，供 wl_registry_bind 使用</summary>
    /// <param name="registry">wl_registry</param>
    /// <param name="display">显示连接，为空时用最近一次连接</param>
    /// <returns>接口名到位序与版本，同名接口保留首个</returns>
    public static Dictionary<String, (UInt32 Name, UInt32 Version)> EnumerateGlobalsDetailed(IntPtr registry, IntPtr display = default)
    {
        var result = new Dictionary<String, (UInt32, UInt32)>();
        if (registry == IntPtr.Zero) return result;

        GlobalOrderCallback callback = (data, reg, name, iface, version) =>
        {
            try
            {
                var text = System.Runtime.InteropServices.Marshal.PtrToStringUTF8(iface);
                if (!String.IsNullOrEmpty(text) && !result.ContainsKey(text!)) result[text!] = (name, version);
            }
            catch
            {
                // 单个接口解析失败不影响其余枚举
            }
        };

        var slots = AllocSlots(3);
        WriteSlot(slots, 0, callback);

        try
        {
            ProxyAddListener(registry, slots, IntPtr.Zero);
            DisplayRoundtrip(display == IntPtr.Zero ? _lastDisplay : display);
        }
        finally
        {
            GC.KeepAlive(callback);
        }

        return result;
    }

    /// <summary>记录最近一次连接，供注册表枚举同步使用</summary>
    internal static IntPtr _lastDisplay;
}
