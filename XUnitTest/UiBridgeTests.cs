using System.ComponentModel;
using NewLife.UI.Bridging;
using Xunit;

namespace XUnitTest;

[DisplayName("平台桥接能力查询")]
public class UiPlatformCapabilitiesTests
{
    [Fact]
    [DisplayName("能力查询_全能力_所有项均可用")]
    public void All_HasEveryCapability()
    {
        Assert.True(UiPlatformCapabilities.All.IsAvailable(UiPlatformCapability.All));
    }

    [Fact]
    [DisplayName("能力查询_指定标志_只匹配对应能力")]
    public void FromFlags_OnlyReportsRequested()
    {
        var result = UiPlatformCapabilities.FromFlags(UiPlatformCapability.Window | UiPlatformCapability.Clipboard);

        Assert.True(result.IsAvailable(UiPlatformCapability.Window));
        Assert.True(result.IsAvailable(UiPlatformCapability.Clipboard));
        Assert.False(result.IsAvailable(UiPlatformCapability.Ime));
        Assert.Equal(UiPlatformCapability.Window | UiPlatformCapability.Clipboard, result.Capabilities);
    }

    [Fact]
    [DisplayName("能力查询_无能力_全部判断为不可用")]
    public void None_IsUnavailable()
    {
        var result = UiPlatformCapabilities.FromFlags(UiPlatformCapability.None);

        Assert.False(result.IsAvailable(UiPlatformCapability.Window));
        Assert.False(result.IsAvailable(UiPlatformCapability.All));
    }

    [Fact]
    [DisplayName("能力查询_探测当前平台_至少返回窗口与 DPI")]
    public void Detect_ReturnsCurrentPlatform()
    {
        var result = UiPlatformCapabilities.Detect();

        Assert.True(result.IsAvailable(UiPlatformCapability.Window));
        Assert.True(result.IsAvailable(UiPlatformCapability.Dpi));
        Assert.Equal(1, result.Scaling);
        Assert.NotEqual("Unknown", result.Platform);
    }
}
