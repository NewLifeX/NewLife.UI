namespace NewLife.UI.Linux;

/// <summary>Linux 显示服务器类型</summary>
public enum DisplayServer
{
    /// <summary>未能识别或没有图形会话</summary>
    Unknown,

    /// <summary>X11（含 XWayland 兼容层）</summary>
    X11,

    /// <summary>Wayland</summary>
    Wayland,
}

/// <summary>Linux 图形会话探测：按环境变量与套接字位置判断当前会话类型。
/// Linux 桌面普遍 X11 与 Wayland 并存，国内统信 UOS 与银河麒麟新版本默认 Wayland，现场仍有大量 X11 与 XWayland 会话</summary>
public static class DisplayServerProbe
{
    /// <summary>探测当前会话使用的显示服务器</summary>
    /// <returns>显示服务器类型</returns>
    public static DisplayServer Detect()
    {
        var wayland = !String.IsNullOrEmpty(Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));
        var display = !String.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY"));
        var runtime = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");

        return Resolve(wayland, display, runtime == null ? null : Path.Combine(runtime, "wayland-0"));
    }

    /// <summary>按给定环境条件判定显示服务器，便于无显示会话时做单元测试</summary>
    /// <param name="hasWaylandDisplay">是否存在 WAYLAND_DISPLAY</param>
    /// <param name="hasX11Display">是否存在 DISPLAY</param>
    /// <param name="waylandSocket">可能的 Wayland 套接字路径，可为空</param>
    /// <returns>显示服务器类型</returns>
    public static DisplayServer Resolve(Boolean hasWaylandDisplay, Boolean hasX11Display, String? waylandSocket)
    {
        // 同时存在时优先 Wayland，与主流桌面环境的默认选择一致
        if (hasWaylandDisplay) return DisplayServer.Wayland;
        if (hasX11Display) return DisplayServer.X11;

        // 部分容器或服务环境只有套接字没有环境变量
        if (!String.IsNullOrEmpty(waylandSocket) && File.Exists(waylandSocket)) return DisplayServer.Wayland;

        return DisplayServer.Unknown;
    }

    /// <summary>取当前会话的 X11 显示串，如 ":0"</summary>
    public static String? X11Display => Environment.GetEnvironmentVariable("DISPLAY");

    /// <summary>取当前会话的 Wayland 显示名，如 "wayland-0"</summary>
    public static String? WaylandDisplay => Environment.GetEnvironmentVariable("WAYLAND_DISPLAY");

    /// <summary>取当前会话通过 XWayland 使用的 X11 显示串</summary>
    public static String? XWaylandDisplay => Environment.GetEnvironmentVariable("DISPLAY");
}
