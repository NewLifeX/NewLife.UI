using NewLife.UI.Layout;

namespace NewLife.UI.Controls;

/// <summary>网格容器：按行列均分可用空间，子元素依次填入
/// <remarks>最小实现只做均分网格；跨行跨列与自动尺寸留作扩展点</remarks></summary>
public class Grid : Panel
{
    /// <summary>列数，至少为 1</summary>
    public Int32 Columns { get; set; } = 1;

    /// <summary>行数，0 表示按子元素数量自动推算</summary>
    public Int32 Rows { get; set; }

    /// <summary>列间距</summary>
    public Double ColumnSpacing { get; set; }

    /// <summary>行间距</summary>
    public Double RowSpacing { get; set; }

    /// <summary>按均分格子测量子元素</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override UiSize MeasureCore(UiSize available)
    {
        var columns = Math.Max(1, Columns);
        var cellWidth = Double.IsFinite(available.Width) ? Math.Max(0, (available.Width - ColumnSpacing * (columns - 1)) / columns) : Double.PositiveInfinity;
        var width = 0d;
        var height = 0d;
        var rowHeight = 0d;
        var index = 0;

        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            var size = control.Measure(new UiSize(cellWidth, Double.PositiveInfinity));
            width = Math.Max(width, size.Width);
            rowHeight = Math.Max(rowHeight, size.Height);

            // 行高取本行最高的子元素，换行时累加到总高
            if (index % columns == columns - 1)
            {
                height += rowHeight + RowSpacing;
                rowHeight = 0;
            }
            index++;
        }

        // 最后一行没有凑满列数时也要计入高度
        if (rowHeight > 0) height += rowHeight + RowSpacing;
        if (height > 0) height -= RowSpacing;

        return new UiSize(width * columns + ColumnSpacing * (columns - 1), height);
    }

    /// <summary>按均分格子排布子元素</summary>
    /// <param name="rect">可用矩形</param>
    protected override void ArrangeCore(UiRect rect)
    {
        var columns = Math.Max(1, Columns);
        var rows = Math.Max(1, Rows > 0 ? Rows : (Children.Count + columns - 1) / columns);
        var cellWidth = Math.Max(0, (rect.Width - ColumnSpacing * (columns - 1)) / columns);
        var cellHeight = Math.Max(0, (rect.Height - RowSpacing * (rows - 1)) / rows);

        var index = 0;

        // rect 是窗口绝对坐标，子元素 Bounds 相对父级，先平移掉本元素绝对原点
        var baseX = rect.X - LayoutSlot.X;
        var baseY = rect.Y - LayoutSlot.Y;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            var row = index / columns;
            var column = index % columns;
            control.Arrange(new UiRect(
                baseX + column * (cellWidth + ColumnSpacing),
                baseY + row * (cellHeight + RowSpacing),
                cellWidth,
                cellHeight));
            index++;
        }
    }
}
