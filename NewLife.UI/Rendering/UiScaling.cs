namespace NewLife.UI.Rendering;

/// <summary>屏幕缩放相关的尺寸换算。
/// 各平台对"窗口尺寸"的表述不同：Windows/iOS 给逻辑像素（点、DIP），Android 的 Surface 给物理像素。
/// 这里集中处理换算，避免各宿主各写一遍除法/乘法出错，也方便单元测试</summary>
public static class UiScaling
{
    /// <summary>把逻辑像素换算成物理像素，用于创建渲染帧。
    /// 缩放非正或结果为负时返回 0，调用方据此跳过渲染</summary>
    /// <param name="logical">逻辑像素尺寸</param>
    /// <param name="scaling">缩放比例，1.0 表示非 Retina</param>
    /// <returns>物理像素尺寸，四舍五入取整；非法输入返回 0</returns>
    public static Int32 ToPhysical(Double logical, Double scaling)
    {
        if (logical <= 0 || scaling <= 0) return 0;
        if (Double.IsNaN(logical) || Double.IsNaN(scaling) || Double.IsInfinity(logical) || Double.IsInfinity(scaling)) return 0;

        var value = logical * scaling;
        if (value <= 0 || value > Int32.MaxValue) return 0;

        return (Int32)Math.Round(value, MidpointRounding.AwayFromZero);
    }

    /// <summary>把物理像素换算成逻辑像素，用于 Android 一类以物理像素上报尺寸的宿主</summary>
    /// <param name="physical">物理像素尺寸</param>
    /// <param name="scaling">缩放比例，1.0 表示非 Retina</param>
    /// <returns>逻辑像素尺寸；非法输入返回 0</returns>
    public static Double ToLogical(Int32 physical, Double scaling)
    {
        if (physical <= 0 || scaling <= 0) return 0;
        if (Double.IsNaN(scaling) || Double.IsInfinity(scaling)) return 0;

        return physical / scaling;
    }

    /// <summary>判断缩放值是否可用，不可用时宿主应回退到 1</summary>
    /// <param name="scaling">待检查的缩放比例</param>
    /// <returns>有限且大于 0 时为真</returns>
    public static Boolean IsValid(Double scaling) => scaling > 0 && !Double.IsNaN(scaling) && !Double.IsInfinity(scaling);
}
