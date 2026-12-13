using System.Runtime.InteropServices;

namespace NewLife.UI.Linux;

/// <summary>协议描述符索引：全部接口统一取自 <see cref="WaylandProtocol"/> 的完整元数据表。
/// libwayland 只在私有符号表里带这些描述符，无法按名导出，因此必须自建</summary>
internal static class WlInterface
{
    /// <summary>按接口名查找协议描述符</summary>
    /// <param name="name">接口名，如 "wl_compositor"、"xdg_wm_base"</param>
    /// <returns>描述符指针，未找到时为 0</returns>
    internal static IntPtr Find(String name) => name == null ? IntPtr.Zero : WaylandProtocol.Find(name);
}
