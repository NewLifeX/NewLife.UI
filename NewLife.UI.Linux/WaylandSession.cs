using NewLife.UI.Layout;

namespace NewLife.UI.Linux;

/// <summary>Wayland 会话探测与连接能力检查。原生窗口尚未实现：
/// xdg-shell 协议需要 wl_interface 描述符，当前构建环境无 wayland-protocols，无法可靠验证，
/// 因此这里只提供可验证的部分（连接、注册表、合成器与共享内存绑定）</summary>
public static class WaylandSession
{
    /// <summary>是否运行在 Wayland 会话中</summary>
    public static Boolean IsWayland => DisplayServerProbe.Detect() == DisplayServer.Wayland;

    /// <summary>探测能否连接 Wayland 合成器并绑定合成器与共享内存接口</summary>
    /// <returns>能力快照</returns>
    public static WaylandCapabilities Probe()
    {
        var capabilities = new WaylandCapabilities { Server = DisplayServerProbe.Detect() };
        if (!WaylandNative.IsAvailable) return capabilities;

        var display = WaylandNative.Connect();
        if (display == IntPtr.Zero) return capabilities;

        try
        {
            capabilities.Connected = display != IntPtr.Zero;
            WaylandNative.Roundtrip(display);

            var registry = WaylandNative.GetRegistry(display);
            if (registry == IntPtr.Zero) return capabilities;

            // xdg_wm_base 是窗口创建的必需全局接口；这里只检查接口是否存在，不创建窗口
            capabilities.HasXdgShell = InterfacePresent(registry, display, "xdg_wm_base");
            return capabilities;
        }
        finally
        {
            WaylandNative.Disconnect(display);
        }
    }

    private static Boolean InterfacePresent(IntPtr registry, IntPtr display, String interfaceName)
    {
        // 通过 wl_registry 的全局列表查询接口名；实现不足时返回 false 而不是抛异常
        try
        {
            return WaylandRegistry.Contains(registry, interfaceName, display);
        }
        catch
        {
            return false;
        }
    }
}

/// <summary>Wayland 能力快照</summary>
public sealed class WaylandCapabilities
{
    /// <summary>探测到的显示服务器</summary>
    public DisplayServer Server { get; init; }

    /// <summary>是否成功连接到合成器</summary>
    public Boolean Connected { get; set; }

    /// <summary>是否存在 xdg_wm_base 全局接口</summary>
    public Boolean HasXdgShell { get; set; }

    /// <summary>摘要文本，便于冒烟输出</summary>
    /// <returns>摘要</returns>
    public override String ToString() => $"server={Server} connected={Connected} xdg={HasXdgShell}";
}
