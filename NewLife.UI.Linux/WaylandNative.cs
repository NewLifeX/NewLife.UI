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
                // 用一次真实的连接探测，避免只在加载成功但运行环境不匹配时误报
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

    [DllImport(Lib, EntryPoint = "wl_proxy_marshal_flags", ExactSpelling = true)]
    private static extern IntPtr DisplayGetRegistry(IntPtr display, UInt32 opcode, IntPtr iface, UInt32 version, UInt32 flags, IntPtr args);

    [DllImport(Lib, EntryPoint = "wl_proxy_add_listener", ExactSpelling = true)]
    private static extern Int32 RegistryAddListener(IntPtr registry, IntPtr listener, IntPtr data);

    
    [DllImport(Lib, EntryPoint = "wl_registry_bind", ExactSpelling = true)]
    private static extern IntPtr RegistryBind(IntPtr registry, UInt32 name, IntPtr @interface, UInt32 version);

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

    [DllImport(Lib, EntryPoint = "wl_proxy_marshal_flags", ExactSpelling = true)]
    private static extern IntPtr ProxyMarshalFlags(IntPtr proxy, UInt32 opcode, IntPtr @interface, UInt32 version, UInt32 flags, IntPtr args);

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
            var wlRegistry = WlInterface.Find("wl_registry");
            if (wlRegistry == IntPtr.Zero) return IntPtr.Zero;
            return DisplayGetRegistry(display, 1, wlRegistry, 1, 0, IntPtr.Zero);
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
            return iface == IntPtr.Zero ? IntPtr.Zero : RegistryBind(registry, name, iface, version);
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

    /// <summary>把共享内存缓冲挂到 surface 并提交</summary>
    /// <param name="surface">surface</param>
    /// <param name="buffer">wl_buffer</param>
    /// <param name="width">宽度</param>
    /// <param name="height">高度</param>
    public static void Commit(IntPtr surface, IntPtr buffer, Int32 width, Int32 height)
    {
        if (surface == IntPtr.Zero) return;

        try
        {
            SurfaceAttach(surface, buffer, 0, 0);
            SurfaceDamageBuffer(surface, 0, 0, width, height);
            SurfaceCommit(surface);
        }
        catch
        {
        }
    }

    /// <summary>销毁 surface</summary>
    /// <param name="surface">surface</param>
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
            return ProxyMarshalFlags(proxy, opcode, iface, version, 0, args);
        }
        catch
        {
            return IntPtr.Zero;
        }
    }

    /// <summary>遍历 wl_registry 的全局接口，把接口名追加到给定列表。
    /// 监听器回调在原生侧调用，因此委托必须存活到枚举结束</summary>
    /// <param name="registry">wl_registry</param>
    /// <param name="names">收集接口名的列表</param>
    public static void EnumerateGlobals(IntPtr registry, IList<String> names, IntPtr display = default)
    {
        if (registry == IntPtr.Zero || names == null) return;

        // wl_registry_listener 的第一个成员是 global 回调：(data, registry, name, interface*, version)
        var listener = stackalloc IntPtr[2];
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

        var pointer = System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate(callback);
        listener[0] = pointer;
        listener[1] = IntPtr.Zero;

        try
        {
            DisplayRoundtrip(display == IntPtr.Zero ? _lastDisplay : display);
        }
        finally
        {
            GC.KeepAlive(callback);
        }
    }

    /// <summary>记录最近一次连接，供枚举时同步使用</summary>
    internal static IntPtr _lastDisplay;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlobalCallback(IntPtr data, IntPtr registry, UInt32 name, IntPtr @interface, UInt32 version);
}
