using System.Runtime.InteropServices;

namespace NewLife.UI.Linux;

/// <summary>wl_interface 结构索引：按接口名从 libwayland-client 中取到协议描述符，
/// 供 wl_registry_bind 与 wl_proxy_marshal_flags 使用，避免手写整份 xdg-shell 协议代码</summary>
internal static unsafe class WlInterface
{
    private const String Lib = "libwayland-client.so.0";

    /// <summary>按接口名查找协议描述符</summary>
    /// <param name="name">接口名，如 "wl_compositor"、"xdg_wm_base"</param>
    /// <returns>描述符指针，未找到时为 0</returns>
    internal static IntPtr Find(String name)
    {
        if (name == null) return IntPtr.Zero;
        // xdg-shell 系列描述符由 WaylandProtocol 手写，不走库导出符号
        if (name.StartsWith("xdg_")) return WaylandProtocol.Find(name);

        try
        {
            // libwayland 没有导出的按名查找接口，这里用 wl_compositor_interface 等已知符号；
            // 未知接口直接返回 0，由调用方降级
            var symbol = name switch
            {
                "wl_interface" => "wl_interface",
                "wl_registry" => "wl_registry_interface",
                "wl_compositor" => "wl_compositor_interface",
                "wl_shm" => "wl_shm_interface",
                "wl_seat" => "wl_seat_interface",
                "wl_output" => "wl_output_interface",
                "wl_surface" => "wl_surface_interface",
                "wl_buffer" => "wl_buffer_interface",
                "wl_shm_pool" => "wl_shm_pool_interface",
                _ => null,
            };
            if (symbol == null) return IntPtr.Zero;

            return NativeLibrary.TryGetExport(NativeLibrary.Load(Lib), symbol, out var address) ? address : IntPtr.Zero;
        }
        catch
        {
            return IntPtr.Zero;
        }
    }
}
