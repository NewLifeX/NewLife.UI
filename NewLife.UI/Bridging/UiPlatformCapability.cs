namespace NewLife.UI.Bridging;

/// <summary>平台桥接能力标志，用于探测原生控件、输入、主题和服务是否可用</summary>
[Flags]
public enum UiPlatformCapability
{
    /// <summary>无能力</summary>
    None = 0,

    /// <summary>窗口创建与生命周期</summary>
    Window = 1 << 0,

    /// <summary>DPI 与缩放</summary>
    Dpi = 1 << 1,

    /// <summary>原生控件</summary>
    NativeControl = 1 << 2,

    /// <summary>系统主题</summary>
    SystemTheme = 1 << 3,

    /// <summary>输入法</summary>
    Ime = 1 << 4,

    /// <summary>无障碍语义</summary>
    Accessibility = 1 << 5,

    /// <summary>文件对话框</summary>
    FileDialog = 1 << 6,

    /// <summary>剪贴板</summary>
    Clipboard = 1 << 7,

    /// <summary>生命周期事件</summary>
    Lifecycle = 1 << 8,

    /// <summary>常用能力全集</summary>
    All = Window | Dpi | NativeControl | SystemTheme | Ime | Accessibility | FileDialog | Clipboard | Lifecycle,
}
