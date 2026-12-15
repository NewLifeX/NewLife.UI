namespace NewLife.UI.Bridging;

/// <summary>平台能力查询结果：记录当前宿主与平台可用的桥接能力</summary>
public sealed class UiPlatformCapabilities
{
    /// <summary>当前可用能力集合</summary>
    public UiPlatformCapability Capabilities { get; init; }

    /// <summary>平台名称，如 Windows、Linux、Android、macOS、iOS 或 Unknown</summary>
    public String Platform { get; init; } = "Unknown";

    /// <summary>设备缩放比例，1.0 表示 96 DPI</summary>
    public Double Scaling { get; init; } = 1;

    /// <summary>额外诊断信息，可为空</summary>
    public String? Diagnostic { get; init; }

    /// <summary>创建全能力的默认结果</summary>
    public static UiPlatformCapabilities All { get; } = new() { Capabilities = UiPlatformCapability.All };

    /// <summary>按能力标志创建查询结果；null 视为无能力</summary>
    /// <param name="capabilities">能力标志</param>
    /// <returns>新的查询结果</returns>
    public static UiPlatformCapabilities FromFlags(UiPlatformCapability capabilities) =>
        new() { Capabilities = capabilities };

    /// <summary>按当前运行环境探测可用能力</summary>
    /// <returns>能力查询结果</returns>
    public static UiPlatformCapabilities Detect()
    {
        var platform = OperatingSystem.IsWindows() ? "Windows"
            : OperatingSystem.IsLinux() ? "Linux"
            : OperatingSystem.IsMacOS() ? "macOS"
            : OperatingSystem.IsAndroid() ? "Android"
            : OperatingSystem.IsIOS() ? "iOS"
            : "Unknown";

        var capabilities = UiPlatformCapability.Window | UiPlatformCapability.Dpi
            | UiPlatformCapability.SystemTheme | UiPlatformCapability.Lifecycle;

        // 桌面平台通常提供原生控件、文件对话框与剪贴板；移动平台以活动/视图宿主为主
        if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux() || OperatingSystem.IsMacOS() || OperatingSystem.IsMacCatalyst())
            capabilities |= UiPlatformCapability.NativeControl | UiPlatformCapability.FileDialog | UiPlatformCapability.Clipboard | UiPlatformCapability.Ime | UiPlatformCapability.Accessibility;

        return new() { Capabilities = capabilities, Platform = platform, Scaling = 1 };
    }

    /// <summary>判断指定能力是否可用</summary>
    /// <param name="capability">待判断能力</param>
    /// <returns>全部位都可用时为真</returns>
    public Boolean IsAvailable(UiPlatformCapability capability) => (Capabilities & capability) == capability;
}
