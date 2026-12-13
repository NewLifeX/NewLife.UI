using System.Runtime.InteropServices;

namespace NewLife.UI.Linux;

/// <summary>wl_registry 全局接口枚举：用监听器收集合成器广播的接口名，
/// 用于判断会话是否具备 xdg-shell 等关键能力</summary>
public static class WaylandRegistry
{
    /// <summary>枚举注册表中的全局接口名</summary>
    /// <param name="registry">wl_registry 指针</param>
    /// <returns>接口名集合</returns>
    public static IReadOnlyList<String> List(IntPtr registry, IntPtr display = default)
    {
        if (registry == IntPtr.Zero) return [];

        var names = new List<String>();
        try
        {
            WaylandNative.EnumerateGlobals(registry, names, display);
        }
        catch
        {
            // 枚举失败时返回已收集到的部分
        }

        return names;
    }

    /// <summary>判断注册表是否包含指定接口</summary>
    /// <param name="registry">wl_registry 指针</param>
    /// <param name="interfaceName">接口名</param>
    /// <returns>包含为真</returns>
    public static Boolean Contains(IntPtr registry, String interfaceName, IntPtr display = default) => List(registry, display).Contains(interfaceName);
}
