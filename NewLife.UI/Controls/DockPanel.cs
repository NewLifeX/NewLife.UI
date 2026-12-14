using NewLife.Imaging.Drawing;
using NewLife.UI.Layout;

namespace NewLife.UI.Controls;

/// <summary>停靠位置</summary>
public enum UiDock
{
    /// <summary>不参与停靠，按此前的排布结果保留原位</summary>
    None,

    /// <summary>顶部，占满整行宽度</summary>
    Top,

    /// <summary>底部，占满整行宽度</summary>
    Bottom,

    /// <summary>左侧，占满剩余高度</summary>
    Left,

    /// <summary>右侧，占满剩余高度</summary>
    Right,

    /// <summary>充满整个容器</summary>
    Fill,
}

/// <summary>可视状态，顺序即优先级：后声明的状态覆盖先声明的</summary>
public enum UiVisualState
{
    /// <summary>常规态</summary>
    Normal,

    /// <summary>指针悬停</summary>
    PointerOver,

    /// <summary>按下</summary>
    Pressed,

    /// <summary>禁用</summary>
    Disabled,
}

/// <summary>停靠面板：子元素按 Dock 依次占用上、下、左、右边缘，Fill 元素吃掉剩余空间。
/// 没有子元素声明停靠时退化为单子元素铺满，行为与普通面板一致</summary>
public class DockPanel : Panel
{
    /// <summary>最后加入的 Fill 元素是否铺满剩余空间；为 false 时只占用中部</summary>
    public Boolean LastChildFill { get; set; } = true;

    /// <summary>子元素间距，单位逻辑像素</summary>
    public Double Spacing { get; set; }

    /// <summary>按停靠顺序累加各停靠边缘所需尺寸</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override UiSize MeasureCore(UiSize available)
    {
        // 有 Fill 子元素时面板必须占满可用空间：否则按内容测量会把内容区压成一条窄带，
        // 侧栏、导航等兄弟元素也拿不到完整宽度。
        // 高度按可用高度占满：窗口根传入整窗高度时占满整窗，保留既有 DokPanel Fill 行为
        var size = MeasureDocked(available);
        return HasFill && !available.IsWidthInfinite
            ? new UiSize(available.Width, available.IsHeightInfinite ? size.Height : available.Height)
            : size;
    }

    /// <summary>是否存在 Fill 子元素</summary>
    private Boolean HasFill
    {
        get
        {
            foreach (var child in Children)
            {
                if (child is Control { Dock: UiDock.Fill }) return true;
            }
            return false;
        }
    }

    private UiSize MeasureDocked(UiSize available, Boolean fill = false)
    {
        var width = 0d;
        var height = 0d;
        var remainWidth = available.IsWidthInfinite ? Double.PositiveInfinity : available.Width;
        var remainHeight = available.IsHeightInfinite ? Double.PositiveInfinity : available.Height;

        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            var dock = control.Dock;
            var slot = new UiSize(remainWidth, remainHeight);
            var size = control.Measure(slot);

            switch (dock)
            {
                case UiDock.Top:
                case UiDock.Bottom:
                    height += size.Height + Spacing;
                    remainHeight = Math.Max(0, remainHeight - size.Height - Spacing);
                    width = Math.Max(width, size.Width);
                    break;
                case UiDock.Left:
                case UiDock.Right:
                    width += size.Width + Spacing;
                    remainWidth = Math.Max(0, remainWidth - size.Width - Spacing);
                    height = Math.Max(height, size.Height);
                    break;
                default:
                    // Fill 元素吃掉按停靠边切分后的剩余空间；可用高度无限（例如随内容撑开的页头）时，
                    // Fill 子元素的期望高度必须计入，否则页头只剩按钮高度，文字溢出盖到卡片上
                    if (available.IsHeightInfinite) height = Math.Max(height, size.Height);
                    break;
            }
        }

        // 只剩 Fill 元素时铺满可用空间，保证单子元素场景表现为拉伸
        if (Children.Count == 1 && Children[0] is Control only && only.Dock == UiDock.None)
            return only.DesiredSize;

        return new UiSize(
            available.IsWidthInfinite ? width : Math.Max(width, available.Width),
            available.IsHeightInfinite ? height : Math.Max(height, available.Height));
    }

    /// <summary>按停靠顺序逐层切分矩形，Fill 元素拿到剩余区域</summary>
    /// <param name="rect">可用矩形，窗口绝对坐标</param>
    protected override void ArrangeCore(UiRect rect)
    {
        // 子元素 Bounds 相对父级，先平移掉本元素的绝对原点
        var left = rect.X - LayoutSlot.X;
        var top = rect.Y - LayoutSlot.Y;
        var width = rect.Width;
        var height = rect.Height;

        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            var size = control.DesiredSize;
            switch (control.Dock)
            {
                case UiDock.Top:
                    control.Arrange(new UiRect(left, top, width, size.Height));
                    top += size.Height + Spacing;
                    height = Math.Max(0, height - size.Height - Spacing);
                    break;
                case UiDock.Bottom:
                    control.Arrange(new UiRect(left, top + height - size.Height, width, size.Height));
                    height = Math.Max(0, height - size.Height - Spacing);
                    break;
                case UiDock.Left:
                    control.Arrange(new UiRect(left, top, size.Width, height));
                    left += size.Width + Spacing;
                    width = Math.Max(0, width - size.Width - Spacing);
                    break;
                case UiDock.Right:
                    // 右停靠控件横向取自身宽度，高度保持自身期望值并在剩余区域内垂直居中
                    // （页头主题按钮 34 高，不能拉满 69 高的标题块行）
                    var dockedHeight = Math.Min(height, size.Height);
                    control.Arrange(new UiRect(left + width - size.Width, top + (height - dockedHeight) / 2, size.Width, dockedHeight));
                    width = Math.Max(0, width - size.Width - Spacing);
                    break;
                default:
                    control.Arrange(new UiRect(left, top, LastChildFill ? width : Math.Min(width, size.Width), height));
                    break;
            }
        }
    }
}

/// <summary>带标题栏的对话框面板：标题、内容区与底部按钮条三段式，标题栏可拖动（由宿主决定是否响应）</summary>
public class Dialog : ContentControl
{
    /// <summary>标题文字</summary>
    public String Title { get; set; } = "";

    /// <summary>标题栏高度，逻辑像素</summary>
    public Double TitleHeight { get; set; } = 40;

    /// <summary>关闭按钮被点击</summary>
    public event EventHandler? CloseRequested;

    /// <summary>标题栏背景色；为空时使用主题强调色</summary>
    public ImageColor? TitleBackground { get; set; }

    /// <summary>标题栏文字色；为空时使用主题前景色</summary>
    public ImageColor? TitleForeground { get; set; }

    /// <summary>内容区，由 <see cref="ContentControl"/> 的选中子元素承担，测量时预留标题栏高度</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override UiSize MeasureCore(UiSize available)
    {
        var inner = new UiSize(available.Width, Math.Max(0, available.Height - TitleHeight));
        var size = base.MeasureCore(inner);
        return new UiSize(size.Width, size.Height + TitleHeight);
    }

    /// <summary>内容区下移，让出标题栏</summary>
    /// <param name="rect">可用矩形</param>
    protected override void ArrangeCore(UiRect rect) =>
        base.ArrangeCore(new UiRect(rect.X, rect.Y + TitleHeight, rect.Width, Math.Max(0, rect.Height - TitleHeight)));

    /// <summary>请求关闭，供标题栏按钮或宿主调用</summary>
    public void RequestClose() => CloseRequested?.Invoke(this, EventArgs.Empty);
}

/// <summary>布局锚点：声明元素相对父容器的对齐与偏移，不参与停靠时使用</summary>
public enum UiAnchor
{
    /// <summary>左上角对齐</summary>
    TopLeft,

    /// <summary>顶部居中</summary>
    TopCenter,

    /// <summary>右上角对齐</summary>
    TopRight,

    /// <summary>左侧居中</summary>
    LeftCenter,

    /// <summary>居中</summary>
    Center,

    /// <summary>右侧居中</summary>
    RightCenter,

    /// <summary>左下角对齐</summary>
    BottomLeft,

    /// <summary>底部居中</summary>
    BottomCenter,

    /// <summary>右下角对齐</summary>
    BottomRight,
}
