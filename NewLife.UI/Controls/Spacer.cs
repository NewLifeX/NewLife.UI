using NewLife.UI.Layout;

namespace NewLife.UI.Controls;

/// <summary>占用剩余空间的布局占位元素。测量返回 0，排布时在任何方向都可被拉伸，
/// 用于把左右两组控件推向两端</summary>
public class Spacer : Control
{
    /// <summary>实例化占位块，默认参与主轴剩余空间分配；不设 Grow 的 Spacer 只占 0 尺寸</summary>
    public Spacer() => Grow = 1;

    /// <summary>测量结果为零，不占用内容尺寸</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>0×0</returns>
    protected override UiSize MeasureCore(UiSize available) => UiSize.Zero;
}
