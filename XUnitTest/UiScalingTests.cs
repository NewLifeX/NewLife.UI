using System.ComponentModel;
using NewLife.UI.Rendering;
using Xunit;

namespace XUnitTest;

/// <summary>屏幕缩放尺寸换算测试。三个平台宿主共用这里的换算：
/// Windows/iOS 给逻辑像素需乘缩放，Android 的 Surface 给物理像素需除缩放，方向相反最容易出错</summary>
public class UiScalingTests
{
    [Fact]
    [DisplayName("非 Retina 下逻辑像素等于物理像素")]
    public void ToPhysical_UnitScaling_Unchanged()
    {
        Assert.Equal(320, UiScaling.ToPhysical(320, 1));
        Assert.Equal(240, UiScaling.ToPhysical(240, 1));
    }

    [Fact]
    [DisplayName("Retina 双倍缩放把逻辑像素翻倍")]
    public void ToPhysical_Retina2x_Doubles()
    {
        Assert.Equal(640, UiScaling.ToPhysical(320, 2));
        Assert.Equal(480, UiScaling.ToPhysical(240, 2));
    }

    [Fact]
    [DisplayName("Windows 150% 缩放按比例换算并四舍五入")]
    public void ToPhysical_HalfScale_RoundsAwayFromZero()
    {
        Assert.Equal(150, UiScaling.ToPhysical(100, 1.5));
        Assert.Equal(225, UiScaling.ToPhysical(150, 1.5));

        // 101 * 1.5 = 151.5，应进位到 152
        Assert.Equal(152, UiScaling.ToPhysical(101, 1.5));
    }

    [Fact]
    [DisplayName("逻辑尺寸或缩放非正时返回零，宿主据此跳过渲染")]
    public void ToPhysical_NonPositive_ReturnsZero()
    {
        Assert.Equal(0, UiScaling.ToPhysical(0, 2));
        Assert.Equal(0, UiScaling.ToPhysical(-10, 2));
        Assert.Equal(0, UiScaling.ToPhysical(100, 0));
        Assert.Equal(0, UiScaling.ToPhysical(100, -1));
    }

    [Fact]
    [DisplayName("NaN 与无穷缩放返回零而非抛异常")]
    public void ToPhysical_NaNOrInfinity_ReturnsZero()
    {
        Assert.Equal(0, UiScaling.ToPhysical(Double.NaN, 2));
        Assert.Equal(0, UiScaling.ToPhysical(100, Double.NaN));
        Assert.Equal(0, UiScaling.ToPhysical(Double.PositiveInfinity, 2));
        Assert.Equal(0, UiScaling.ToPhysical(100, Double.PositiveInfinity));
    }

    [Fact]
    [DisplayName("超出 Int32 范围的物理尺寸返回零，避免溢出成负数")]
    public void ToPhysical_Overflow_ReturnsZero()
    {
        Assert.Equal(0, UiScaling.ToPhysical(Int32.MaxValue, 4));
    }

    [Fact]
    [DisplayName("物理像素除缩放得到逻辑像素，与乘法互逆")]
    public void ToLogical_DividesByScaling()
    {
        Assert.Equal(320d, UiScaling.ToLogical(640, 2));
        Assert.Equal(100d, UiScaling.ToLogical(150, 1.5));
    }

    [Fact]
    [DisplayName("物理与逻辑换算往返后回到原值")]
    public void PhysicalLogical_RoundTrip_RestoresValue()
    {
        var logical = UiScaling.ToLogical(640, 2);
        Assert.Equal(640, UiScaling.ToPhysical(logical, 2));
    }

    [Fact]
    [DisplayName("物理尺寸或缩放非法时逻辑换算返回零")]
    public void ToLogical_Invalid_ReturnsZero()
    {
        Assert.Equal(0d, UiScaling.ToLogical(0, 2));
        Assert.Equal(0d, UiScaling.ToLogical(-5, 2));
        Assert.Equal(0d, UiScaling.ToLogical(100, 0));
        Assert.Equal(0d, UiScaling.ToLogical(100, Double.NaN));
        Assert.Equal(0d, UiScaling.ToLogical(100, Double.PositiveInfinity));
    }

    [Theory]
    [DisplayName("缩放有效性判断：仅有限正数可用")]
    [InlineData(1, true)]
    [InlineData(1.5, true)]
    [InlineData(3, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(Double.NaN, false)]
    [InlineData(Double.PositiveInfinity, false)]
    public void IsValid_ChecksFinitePositive(Double scaling, Boolean expected)
    {
        Assert.Equal(expected, UiScaling.IsValid(scaling));
    }
}
