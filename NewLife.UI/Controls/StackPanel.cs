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

    /// <summary>宽度，逻辑像素；大于 0 时按此宽度测量，用于固定宽度的侧栏</summary>
    public Double Width { get; set; }

    /// <summary>高度，逻辑像素；大于 0 时按此高度测量</summary>
    public Double Height { get; set; }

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
                ? new Layout.UiSize(Math.Max(0, remain), available.IsHeightInfinite ? Double.PositiveInfinity : available.Height)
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

        if (Width > 0) width = Width;
        if (Height > 0) height = Height;

        // 交叉轴不再拉伸：始终按子元素的 Max(内容尺寸, MinWidth/MinHeight) 输出；主轴按可用空间收敛
        if (horizontal && !available.IsWidthInfinite) width = Math.Min(width, Math.Max(0, available.Width));
        if (!horizontal && !available.IsHeightInfinite) height = Math.Min(height, Math.Max(0, available.Height));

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

        // 可增长的子元素再多分一份剩余空间：主轴默认按内容尺寸（Auto），
        // 只有 Grow>0 的元素才瓜分剩余，侧栏竖直方向不再被平均拉高
        var growers = 0;
        foreach (var (control, _) in sizes) if (control.Grow > 0) growers++;

        foreach (var (control, size) in sizes)
        {
            var extra = 0d;
            if (grow > 0 && control.Grow > 0 && growers > 0)
            {
                // 剩余空间按权重分配；额外均分一份，保证 Spacer 能把上下两组内容顶到两端
                extra = spare * (Math.Max(0, control.Grow) / grow + 1) / (growers + 1);
            }
            var length = size + extra;

            // 交叉轴不强制拉伸，保留子元素在 Measure 阶段确定的尺寸；
            // 否则标签等按内容定高的控件会被撑满整行，行高被内容撑开时文字看起来像被压扁
            if (horizontal)
            {
                // 横排时高度按父级给出的高度排布（侧栏要把高度拉满），宽度按内容或 Grow 分配
                var height = control.DesiredSize.Height > 0 ? control.DesiredSize.Height : rect.Height;
                control.Arrange(new Layout.UiRect(baseX + offset, baseY, length, control.Grow > 0 ? rect.Height : height));
                offset += length + Spacing;
            }
            else
            {
                // 交叉轴（宽度）按父级给出的宽度排布：标签、卡片等容器需要铺满整行，
                // 只取 DesiredSize 会让它们缩在左上角，与设计稿的整行卡片不符；
                // 主轴按内容高度排布，只有 Grow 子元素才吃掉剩余空间
                control.Arrange(new Layout.UiRect(baseX, baseY + offset, rect.Width, length));
                offset += length + Spacing;
            }
        }
    }
}
