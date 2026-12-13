using System.ComponentModel;
using NewLife.UI.Rendering;
using Xunit;

namespace XUnitTest;

/// <summary>像素格式转换测试</summary>
public class UiPixelConvertTests
{
    [Fact]
    [DisplayName("交换红蓝后 R 与 B 互换、G 与 A 不变")]
    public void SwapRedBlue_ExchangesRedAndBlue()
    {
        Byte[] pixels = [1, 2, 3, 4];

        UiPixelConvert.SwapRedBlue(pixels);

        Assert.Equal(3, pixels[0]);
        Assert.Equal(2, pixels[1]);
        Assert.Equal(1, pixels[2]);
        Assert.Equal(4, pixels[3]);
    }

    [Fact]
    [DisplayName("多个像素逐个交换互不影响")]
    public void SwapRedBlue_MultiplePixels_Independent()
    {
        Byte[] pixels = [10, 20, 30, 40, 50, 60, 70, 80];

        UiPixelConvert.SwapRedBlue(pixels);

        Assert.Equal([30, 20, 10, 40, 70, 60, 50, 80], pixels);
    }

    [Fact]
    [DisplayName("交换两次回到原始数据")]
    public void SwapRedBlue_Twice_RestoresOriginal()
    {
        Byte[] pixels = [11, 22, 33, 44, 55, 66, 77, 88];
        var copy = pixels.ToArray();

        UiPixelConvert.SwapRedBlue(UiPixelConvert.SwapRedBlue(pixels));

        Assert.Equal(copy, pixels);
    }

    [Fact]
    [DisplayName("末尾不足四字节的残部保持原样")]
    public void SwapRedBlue_TrailingBytes_Untouched()
    {
        Byte[] pixels = [1, 2, 3, 4, 9, 9];

        UiPixelConvert.SwapRedBlue(pixels);

        Assert.Equal([3, 2, 1, 4, 9, 9], pixels);
    }

    [Fact]
    [DisplayName("空数组不报错")]
    public void SwapRedBlue_Empty_NoThrow()
    {
        var pixels = Array.Empty<Byte>();

        UiPixelConvert.SwapRedBlue(pixels);

        Assert.Empty(pixels);
    }

    [Fact]
    [DisplayName("传入 null 抛出参数异常")]
    public void SwapRedBlue_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => UiPixelConvert.SwapRedBlue(null!));
    }

    [Fact]
    [DisplayName("按宽高与坐标算出像素字节下标")]
    public void IndexOf_ValidCoordinates_ReturnsOffset()
    {
        Assert.Equal(0, UiPixelConvert.IndexOf(10, 0, 0));
        Assert.Equal(4, UiPixelConvert.IndexOf(10, 1, 0));
        Assert.Equal(40, UiPixelConvert.IndexOf(10, 0, 1));
        Assert.Equal(44, UiPixelConvert.IndexOf(10, 1, 1));
    }

    [Fact]
    [DisplayName("宽度或坐标非法时抛出参数异常")]
    public void IndexOf_InvalidArguments_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => UiPixelConvert.IndexOf(0, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => UiPixelConvert.IndexOf(-1, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => UiPixelConvert.IndexOf(10, -1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => UiPixelConvert.IndexOf(10, 0, -1));
    }
}
