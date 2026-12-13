namespace NewLife.UI.Controls;

/// <summary>排列方向</summary>
public enum UiOrientation
{
    /// <summary>水平排列</summary>
    Horizontal,

    /// <summary>垂直排列</summary>
    Vertical,
}

/// <summary>纵向或横向堆叠容器</summary>
public class StackPanel : Panel
{
    /// <summary>排列方向，默认纵向</summary>
    public UiOrientation Orientation { get; set; } = UiOrientation.Vertical;

    /// <summary>子元素之间的间距，单位逻辑像素</summary>
    public Double Spacing { get; set; }

    /// <summary>按排列方向累加子元素尺寸</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var horizontal = Orientation == UiOrientation.Horizontal;
        var width = 0d;
        var height = 0d;
        var count = 0;

        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            var size = control.Measure(available);
            if (horizontal)
            {
                width += size.Width;
                height = Math.Max(height, size.Height);
            }
            else
            {
                width = Math.Max(width, size.Width);
                height += size.Height;
            }
            count++;
        }

        if (count > 1)
        {
            if (horizontal) width += Spacing * (count - 1);
            else height += Spacing * (count - 1);
        }

        return new Layout.UiSize(width, height);
    }

    /// <summary>沿排列方向依次排布子元素</summary>
    /// <param name="rect">可用矩形</param>
    protected override void ArrangeCore(Layout.UiRect rect)
    {
        var horizontal = Orientation == UiOrientation.Horizontal;
        var offset = 0d;

        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            if (horizontal)
            {
                control.Arrange(new Layout.UiRect(rect.X + offset, rect.Y, control.DesiredSize.Width, rect.Height));
                offset += control.DesiredSize.Width + Spacing;
            }
            else
            {
                control.Arrange(new Layout.UiRect(rect.X, rect.Y + offset, rect.Width, control.DesiredSize.Height));
                offset += control.DesiredSize.Height + Spacing;
            }
        }
    }
}
