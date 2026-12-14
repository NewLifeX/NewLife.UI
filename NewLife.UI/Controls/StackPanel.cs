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

        // 横排时把可用主轴宽度传给子元素，否则子元素永远拿不到有限宽度，
        // 按内容撑开的容器会把整行顶出可视区，末尾按钮也被撑成整行。
        // 所有子元素拿同一份可用宽度：若逐个扣减剩余宽度，后面带 Grow 的子元素会按剩余宽度均分，
        // 把前面的兄弟元素挤到容器外
        var slot = horizontal && !available.IsWidthInfinite
            ? new Layout.UiSize(available.Width, available.IsHeightInfinite ? Double.PositiveInfinity : available.Height)
            : available;

        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            var size = control.Measure(slot);
            if (horizontal)
            {
                width += size.Width;
                height = Math.Max(height, size.Height);
            }
            else
            {
                // 交叉轴宽度取子元素测量后的期望宽度；子元素被可用宽度压缩到 0 时，
                // 回退到它声明的固定宽度，避免纵向容器在有限宽度下塌成一条细线
                width = Math.Max(width, size.Width > 0 ? size.Width : control.Width);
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
        var hasGrow = false;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            // Grow 元素按内容尺寸参与分配，内容尺寸为 0 的占位块会白占一份剩余空间，
            // 导致同行非 Grow 元素被推出可视区；把主轴内容尺寸记作 0 后由剩余空间统一分配
            var size = horizontal ? control.DesiredSize.Width : control.DesiredSize.Height;
            sizes.Add((control, size));
            used += size;
            if (control.Grow > 0) hasGrow = true;
            grow += Math.Max(0, control.Grow);
        }
        if (sizes.Count > 1) used += Spacing * (sizes.Count - 1);

        // 存在 Grow 元素时，剩余空间按权重重新分配：先按主轴内容尺寸扣减被 Grow 元素占用的部分，
        // 避免"内容宽 + 权重份额"超出行宽后被裁剪
        if (hasGrow && extent > 0)
        {
            var content = 0d;
            var growCount = 0;
            foreach (var (control, size) in sizes)
            {
                if (control.Grow > 0) growCount++;
                else content += size;
            }
            if (growCount > 0 && !Double.IsInfinity(extent))
            {
                var free = Math.Max(0, extent - content - (sizes.Count - 1) * Spacing);
                var next = new List<(Control Control, Double Size)>(sizes.Count);
                foreach (var (control, size) in sizes)
                {
                    next.Add(control.Grow > 0 ? (control, free * Math.Max(0, control.Grow) / grow) : (control, size));
                }
                sizes = next;
                used = 0;
                foreach (var (_, size) in sizes) used += size;
                if (sizes.Count > 1) used += Spacing * (sizes.Count - 1);
            }
        }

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
                // 已有 Grow 元素时按权重均分剩余空间；没有 Grow 元素时把全部剩余给唯一的 Spacer，
                // 保证它能把上下两组内容顶到容器两端，而不是各占一半留下空档
                extra = spare * (growers > 1 ? Math.Max(0, control.Grow) / grow : 1);
            }
            var length = size + extra;

            // 交叉轴不强制拉伸，保留子元素在 Measure 阶段确定的尺寸；
            // 否则标签等按内容定高的控件会被撑满整行，行高被内容撑开时文字看起来像被压扁
            if (horizontal)
            {
                // 横排时高度按父级给出的高度排布（侧栏要把高度拉满），宽度按内容或 Grow 分配。
                // 关闭拉伸时子元素保持自身高度，避免固定高 36 的标题栏行被带高
                var height = StretchChildren || control.Grow > 0 ? rect.Height
                    : control.DesiredSize.Height > 0 ? control.DesiredSize.Height : rect.Height;
                control.Arrange(new Layout.UiRect(baseX + offset, baseY, length, height));
                offset += length + Spacing;
            }
            else
            {
                // 交叉轴（宽度）按父级给出的宽度排布：标签、卡片等容器需要铺满整行，
                // 只取 DesiredSize 会让它们缩在左上角，与设计稿的整行卡片不符；
                // 主轴按内容高度排布，只有 Grow 子元素才吃掉剩余空间。
                // 关闭拉伸时按各自测量宽度排布，用于行内小块的尺寸自适应布局
                var width = StretchChildren ? rect.Width
                    : control.DesiredSize.Width > 0 ? Math.Min(control.DesiredSize.Width, rect.Width) : rect.Width;
                control.Arrange(new Layout.UiRect(baseX, baseY + offset, width, length));
                offset += length + Spacing;
            }
        }
    }
}
