using System.ComponentModel;
using NewLife.UI.Bridging;
using NewLife.UI.Controls;
using Xunit;

namespace XUnitTest;

[DisplayName("控件桥接适配边界")]
public class UiControlBridgeTests
{
    private static UiFactoryControlBridge Native() => new("Button", UiControlBackend.Native, () => new Button { Content = "native" });
    private static UiFactoryControlBridge Fallback() => new("Button", UiControlBackend.Imaging, () => new Button { Content = "imaging" });

    [Fact]
    [DisplayName("平台支持原生控件时选择原生桥接")]
    public void Select_NativeSupported_ReturnsNative()
    {
        var bridge = new UiControlBridge(UiPlatformCapabilities.FromFlags(UiPlatformCapability.NativeControl));

        Assert.Equal(UiControlBackend.Native, bridge.Select(Native(), Fallback()).Backend);
    }

    [Fact]
    [DisplayName("平台缺少原生能力时回退到 Imaging")]
    public void Select_NativeUnsupported_ReturnsFallback()
    {
        var bridge = new UiControlBridge(UiPlatformCapabilities.FromFlags(UiPlatformCapability.Window));

        Assert.Equal(UiControlBackend.Imaging, bridge.Select(Native(), Fallback()).Backend);
    }

    [Fact]
    [DisplayName("原生桥接不可用时回退到 Imaging")]
    public void Select_NativeUnavailable_ReturnsFallback()
    {
        var native = new UiFactoryControlBridge("Button", UiControlBackend.Native, () => new Button(), isAvailable: false);
        var bridge = new UiControlBridge();

        Assert.Equal(UiControlBackend.Imaging, bridge.Select(native, Fallback()).Backend);
    }

    [Fact]
    [DisplayName("创建控件时传递桥接结果，空类型抛出异常")]
    public void Create_ValidAndInvalidType()
    {
        var bridge = new UiControlBridge(UiPlatformCapabilities.FromFlags(UiPlatformCapability.NativeControl));
        var element = bridge.Create("Button", Native(), Fallback());

        Assert.IsType<Button>(element);
        Assert.Throws<ArgumentException>(() => bridge.Create("", Native(), Fallback()));
    }

    [Fact]
    [DisplayName("原生桥接缺失或创建失败时回退并记录诊断")]
    public void Create_NativeFailure_FallsBackWithDiagnostics()
    {
        var bridge = new UiControlBridge(UiPlatformCapabilities.FromFlags(UiPlatformCapability.NativeControl));
        var missing = bridge.Create("Button", null, Fallback());
        Assert.IsType<Button>(missing);
        Assert.True(bridge.Diagnostics.HasFallback);

        var brokenNative = new UiFactoryControlBridge("Button", UiControlBackend.Native, () => throw new InvalidOperationException("boom"));
        var broken = bridge.Create("Button", brokenNative, Fallback());
        Assert.Equal("imaging", ((Button)broken).Content);
        Assert.Contains(bridge.Diagnostics.Messages, m => m.Contains("boom"));
    }

    [Fact]
    [DisplayName("外部桥接注册表可按类型与来源解析并移除")]
    public void Registry_RegisterAndFind()
    {
        var registry = new UiBridgeRegistry();
        var external = new UiFactoryControlBridge("GtkEntry", UiControlBackend.Native, () => new TextBox());

        registry.Register(external);
        Assert.Same(external, registry.Find("GtkEntry", UiControlBackend.Native));
        Assert.Null(registry.Find("GtkEntry", UiControlBackend.Imaging));
        Assert.Equal(1, registry.Remove("GtkEntry"));
        Assert.Empty(registry.FindAll("GtkEntry"));
    }
}
