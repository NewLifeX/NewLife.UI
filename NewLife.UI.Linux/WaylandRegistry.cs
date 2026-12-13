using System.Runtime.InteropServices;

namespace NewLife.UI.Linux;

/// <summary>wl_registry 全局接口枚举：用监听器收集合成器广播的接口名，
/// 用于判断会话是否具备 xdg-shell 等关键能力</summary>
public static class WaylandRegistry
{
    /// <summary>枚举注册表中的全局接口名</summary>
    /// <param name="registry">wl_registry 指针</param>
    /// <param name="display">显示连接</param>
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

    /// <summary>枚举注册表中的全局接口名，并按需筛选出关心接口的位序与广播版本</summary>
    /// <param name="registry">wl_registry 指针</param>
    /// <param name="display">显示连接</param>
    /// <param name="interfaceNames">需要筛选的接口名；为空时返回全部</param>
    /// <returns>接口名到位序与版本的映射</returns>
    public static Dictionary<String, (UInt32 Name, UInt32 Version)> Bind(IntPtr registry, IntPtr display, String[] interfaceNames)
    {
        var result = new Dictionary<String, (UInt32, UInt32)>();
        if (registry == IntPtr.Zero) return result;

        // wl_registry_listener 的 global 回调：(data, registry, name, interface*, version)
        var globals = WaylandNative.EnumerateGlobalsDetailed(registry, display);
        // 全局接口表已取到，立即注销监听器，避免后续事件落到默认处理而触发协议错误
        WaylandNative.RemoveListener(registry);
        foreach (var item in globals)
        {
            if (interfaceNames.Length > 0 && !interfaceNames.Contains(item.Key)) continue;
            result[item.Key] = item.Value;
        }

        return result;
    }

    /// <summary>判断注册表是否包含指定接口</summary>
    /// <param name="registry">wl_registry 指针</param>
    /// <param name="interfaceName">接口名</param>
    /// <param name="display">显示连接</param>
    /// <returns>包含为真</returns>
    public static Boolean Contains(IntPtr registry, String interfaceName, IntPtr display = default) => List(registry, display).Contains(interfaceName);
}
