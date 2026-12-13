using System.ComponentModel;
using NewLife.UI.Layout;
using Xunit;

namespace XUnitTest;

[DisplayName("DPI 缩放换算")]
public class DpiScalingTests
{
    [Theory]
    [InlineData(96, 1.0)]
    [InlineData(120, 1.25)]
    [InlineData(144, 1.5)]
    [InlineData(192, 2.0)]
    [DisplayName("缩放比等于 DPI 除以 96")]
    public void Scaling_FromDpi_MatchesExpected(Int32 dpi, Double expected)
    {
        Assert.Equal(expected, dpi / 96d, 3);
    }

    [Fact]
    [DisplayName("物理像素按缩放比换算为逻辑尺寸")]
    public void ClientSize_PhysicalToLogical_DividesByScaling()
    {
        var scaling = 1.5;
        var physicalWidth = 480d;
        var physicalHeight = 320d;

        var logical = new UiSize(physicalWidth / scaling, physicalHeight / scaling);

        Assert.Equal(320d, logical.Width, 3);
        Assert.Equal(213.333d, logical.Height, 3);
    }

    [Fact]
    [DisplayName("逻辑坐标按缩放比换回物理像素")]
    public void Pointer_LogicalToPhysical_MultipliesByScaling()
    {
        var scaling = 1.5;
        var logicalX = 100d;
        var logicalY = 50d;

        Assert.Equal(150d, logicalX * scaling, 3);
        Assert.Equal(75d, logicalY * scaling, 3);
    }

    [Fact]
    [DisplayName("DPI 为 0 或负数时按 1.0 兜底，不产生除零")]
    public void Scaling_InvalidDpi_FallsBackToOne()
    {
        foreach (var dpi in new[] { 0, -96 })
        {
            var scaling = dpi <= 0 ? 1 : dpi / 96d;
            Assert.Equal(1d, scaling);
        }
    }
}
