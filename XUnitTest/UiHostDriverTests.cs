using System.ComponentModel;
using NewLife.UI;
using NewLife.UI.Controls;
using NewLife.UI.Layout;
using NewLife.UI.Rendering;
using Xunit;

namespace XUnitTest;

/// <summary>宿主布局驱动测试。iOS/Mac Catalyst 宿主的尺寸与缩放同步逻辑集中在这里，
/// 这些分支在无苹果机器的环境无法真机执行，通过共享驱动在桌面覆盖</summary>
public class UiHostDriverTests
{
    private static StackPanel CreateRoot()
    {
        var root = new StackPanel();
        root.Children.Add(new Label { Text = "host" });
        return root;
    }

    [Fact]
    [DisplayName("首次更新创建宿主并完成布局")]
    public void Update_FirstTime_CreatesHostAndLayouts()
    {
        var driver = new UiHostDriver();

        var ok = driver.Update(CreateRoot(), new UiSize(200, 100), 2);

        Assert.True(ok);
        Assert.NotNull(driver.Host);
        Assert.Equal(new UiSize(200, 100), driver.Size);
        Assert.Equal(2, driver.Scaling);
        Assert.False(driver.Host!.LayoutRequested);
    }

    [Fact]
    [DisplayName("相同根元素再次更新复用同一个宿主实例")]
    public void Update_SecondTime_ReusesHost()
    {
        var driver = new UiHostDriver();
        var root = CreateRoot();
        driver.Update(root, new UiSize(200, 100), 1);
        var first = driver.Host;

        driver.Update(root, new UiSize(200, 100), 1);

        Assert.Same(first, driver.Host);
    }

    [Fact]
    [DisplayName("缩放变化同步到宿主，避免帧尺寸停在初值")]
    public void Update_ScalingChanged_SyncsToHost()
    {
        var driver = new UiHostDriver();
        var root = CreateRoot();
        driver.Update(root, new UiSize(100, 80), 1);
        Assert.Equal(1, driver.Host!.Scaling);

        driver.Update(root, new UiSize(100, 80), 3);

        Assert.Equal(3, driver.Host!.Scaling);
        Assert.Equal(3, driver.Scaling);
    }

    [Fact]
    [DisplayName("缩放变化后帧尺寸按新缩放换算")]
    public void Update_ScalingChanged_AffectsFrameSize()
    {
        var driver = new UiHostDriver();
        var root = CreateRoot();
        driver.Update(root, new UiSize(100, 80), 1);
        Assert.True(driver.TryGetFrameSize(out var w1, out var h1));
        Assert.Equal(100, w1);
        Assert.Equal(80, h1);

        driver.Update(root, new UiSize(100, 80), 2);
        Assert.True(driver.TryGetFrameSize(out var w2, out var h2));
        Assert.Equal(200, w2);
        Assert.Equal(160, h2);
    }

    [Fact]
    [DisplayName("根元素为空时不做任何事并返回失败")]
    public void Update_NullRoot_ReturnsFalse()
    {
        var driver = new UiHostDriver();

        Assert.False(driver.Update(null, new UiSize(100, 100), 1));
        Assert.Null(driver.Host);
    }

    [Fact]
    [DisplayName("逻辑尺寸非正时跳过，不创建宿主")]
    public void Update_NonPositiveSize_Skips()
    {
        var driver = new UiHostDriver();

        Assert.False(driver.Update(CreateRoot(), new UiSize(0, 100), 1));
        Assert.False(driver.Update(CreateRoot(), new UiSize(100, 0), 1));
        Assert.False(driver.Update(CreateRoot(), new UiSize(-5, 100), 1));
        Assert.Null(driver.Host);
    }

    [Fact]
    [DisplayName("非法缩放回退为 1 而不是丢弃整次更新")]
    public void Update_InvalidScaling_FallsBackToOne()
    {
        var driver = new UiHostDriver();

        Assert.True(driver.Update(CreateRoot(), new UiSize(100, 100), Double.NaN));
        Assert.Equal(1, driver.Scaling);

        Assert.True(driver.Update(CreateRoot(), new UiSize(100, 100), 0));
        Assert.Equal(1, driver.Scaling);
    }

    [Fact]
    [DisplayName("宿主未创建时取帧尺寸返回失败")]
    public void TryGetFrameSize_NoHost_ReturnsFalse()
    {
        var driver = new UiHostDriver();

        Assert.False(driver.TryGetFrameSize(out var w, out var h));
        Assert.Equal(0, w);
        Assert.Equal(0, h);
    }

    [Fact]
    [DisplayName("取帧尺寸返回逻辑尺寸乘缩放后的物理像素")]
    public void TryGetFrameSize_ReturnsPhysicalSize()
    {
        var driver = new UiHostDriver();
        driver.Update(CreateRoot(), new UiSize(320, 240), 1.5);

        Assert.True(driver.TryGetFrameSize(out var w, out var h));
        Assert.Equal(480, w);
        Assert.Equal(360, h);
    }

    [Fact]
    [DisplayName("尺寸连续变化时每次都重新布局并保持帧尺寸正确")]
    public void Update_RepeatedResize_KeepsConsistent()
    {
        var driver = new UiHostDriver();
        var root = CreateRoot();

        driver.Update(root, new UiSize(100, 100), 1);
        driver.Update(root, new UiSize(150, 120), 1);
        driver.Update(root, new UiSize(60, 40), 2);

        Assert.Equal(new UiSize(60, 40), driver.Size);
        Assert.True(driver.TryGetFrameSize(out var w, out var h));
        Assert.Equal(120, w);
        Assert.Equal(80, h);
    }
}
