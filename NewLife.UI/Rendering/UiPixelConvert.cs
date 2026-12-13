namespace NewLife.UI.Rendering;

/// <summary>像素格式转换：把渲染器产出的帧整理成各平台位图 API 需要的字节序。
/// 纯托管逻辑，不依赖任何平台绘图库，便于单元测试</summary>
public static class UiPixelConvert
{
    /// <summary>交换每个像素的红色与蓝色通道，把 BGRA 就地转成 RGBA。
    /// 用于 CoreGraphics 这类按 RGBA 解读字节流的平台</summary>
    /// <param name="pixels">像素字节，每像素 4 字节，长度不足 4 的部分保持原样</param>
    /// <returns>传入的同一个数组，便于链式调用</returns>
    public static Byte[] SwapRedBlue(Byte[] pixels)
    {
        if (pixels == null) throw new ArgumentNullException(nameof(pixels));

        for (var i = 0; i + 3 < pixels.Length; i += 4)
        {
            (pixels[i], pixels[i + 2]) = (pixels[i + 2], pixels[i]);
        }

        return pixels;
    }

    /// <summary>计算指定位置像素在字节数组中的下标</summary>
    /// <param name="width">图像宽度（像素）</param>
    /// <param name="x">横坐标，从 0 开始</param>
    /// <param name="y">纵坐标，从 0 开始</param>
    /// <returns>该像素第一个字节的下标</returns>
    /// <exception cref="ArgumentOutOfRangeException">宽高或坐标非法时抛出</exception>
    public static Int32 IndexOf(Int32 width, Int32 x, Int32 y)
    {
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width), "Width must be greater than zero.");
        if (x < 0) throw new ArgumentOutOfRangeException(nameof(x), "X must not be negative.");
        if (y < 0) throw new ArgumentOutOfRangeException(nameof(y), "Y must not be negative.");

        return (y * width + x) * 4;
    }
}
