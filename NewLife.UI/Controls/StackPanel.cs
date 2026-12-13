namespace NewLife.UI.Controls;

/// <summary>纵向或横向堆叠容器</summary>
public class StackPanel : Panel
{
    /// <summary>排列方向，默认纵向</summary>
    public Layout.UiOrientation Orientation { get; set; } = Layout.UiOrientation.Vertical;

    /// <summary>子元素之间的间距，单位逻辑像素</summary>
    public Double Spacing { get; set; }

    /// <summary>横向拉伸权重；大于 0 时按权重瓜分主轴剩余空间</summary>
    public Double Grow { get; set; }

    /// <summary>按排列方向累加子元素尺寸</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var horizontal = Orientation == Layout.UiOrientation.Horizontal;
        var width = 0d;
        var height = 0d;
        var count = 0;

        // 横排时把剩余主轴宽度传给子元素，否则子元素永远拿不到有限宽度，
        // 按内容撑开的容器会把整行顶出可视区，末尾按钮也被撑成整行
        var remain = horizontal && !available.IsWidthInfinite ? available.Width : Double.PositiveInfinity;

        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            var slot = horizontal && Double.IsFinite(remain)
                ? new Layout.UiSize(Math.Max(0, remain), available.Height)
                : available;
            var size = control.Measure(slot);
            if (horizontal)
            {
                width += size.Width;
                height = Math.Max(height, size.Height);
                if (Double.IsFinite(remain)) remain = Math.Max(0, remain - size.Width - (count > 0 ? Spacing : 0));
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

        // 主轴上有可用空间时不超过它：横排容器按剩余宽度收窄，不会把父级顶宽
        if (horizontal && !available.IsWidthInfinite) width = Math.Min(width, Math.Max(0, available.Width));
        if (!horizontal && !available.IsHeightInfinite) height = Math.Min(height, Math.Max(0, available.Height));

        // 主轴上存在拉伸子元素时铺满可用空间，否则按内容自适应
        if (Grow > 0)
        {
            if (horizontal && !available.IsWidthInfinite) width = Math.Max(width, available.Width);
            if (!horizontal && !available.IsHeightInfinite) height = Math.Max(height, available.Height);
        }

        return new Layout.UiSize(width, height);
    }

    /// <summary>沿排列方向依次排布子元素，多余主轴空间按 Grow 权重分配</summary>
    /// <param name="rect">可用矩形</param>
    protected override void ArrangeCore(Layout.UiRect rect)
    {
        var horizontal = Orientation == Layout.UiOrientation.Horizontal;
        var extent = horizontal ? rect.Width : rect.Height;

        // 进来的 rect 是窗口绝对坐标，子元素的 Bounds 相对父级，减去本元素的绝对原点做平移
        var baseX = rect.X - LayoutSlot.X;
        var baseY = rect.Y - LayoutSlot.Y;

        // 先把本轮测量的期望尺寸缓存下来：Arrange 内部会重新测量子元素并覆盖 DesiredSize
        var sizes = new List<(Control Control, Double Size)>(Children.Count);
        var used = 0d;
        var grow = 0d;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            var size = horizontal ? control.DesiredSize.Width : control.DesiredSize.Height;
            sizes.Add((control, size));
            used += size;
            grow += Math.Max(0, control.Grow);
        }
        if (sizes.Count > 1) used += Spacing * (sizes.Count - 1);

        var spare = grow > 0 ? Math.Max(0, extent - used) : 0;
        var offset = 0d;

        foreach (var (control, size) in sizes)
        {
            var extra = grow > 0 ? spare * Math.Max(0, control.Grow) / grow : 0;
            var length = size + extra;

            // 交叉轴不强制拉伸，保留子元素在 Measure 阶段确定的尺寸；
            // 否则标签等按内容定高的控件会被撑满整行，行高被内容撑开时文字看起来像被压扁
            if (horizontal)
            {
                var height = control.DesiredSize.Height > 0 ? control.DesiredSize.Height : rect.Height;
                control.Arrange(new Layout.UiRect(baseX + offset, baseY + (rect.Height - height) / 2, length, height));
                offset += length + Spacing;
            }
            else
            {
                var width = control.DesiredSize.Width > 0 ? control.DesiredSize.Width : rect.Width;
                control.Arrange(new Layout.UiRect(baseX, baseY + offset, width, length));
                offset += length + Spacing;
            }
        }
    }
}
