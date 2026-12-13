using NewLife.UI.Layout;

namespace NewLife.UI.Controls;

/// <summary>堆叠容器：同一时刻只显示一个子元素；用于页面切换与标签页的内容区</summary>
public class ContentControl : Control
{
    /// <summary>当前显示的子元素序号，越界按 0 处理</summary>
    public Int32 SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (_selectedIndex == value) return;
            _selectedIndex = value;
            Invalidate(UiInvalidation.Measure | UiInvalidation.Render);
        }
    }
    private Int32 _selectedIndex;

    private Control? Active => _selectedIndex >= 0 && _selectedIndex < Children.Count
        ? Children[_selectedIndex] as Control
        : Children.Count > 0 ? Children[0] as Control : null;

    /// <summary>只测量当前显示的子元素</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override UiSize MeasureCore(UiSize available) => Active?.Measure(available) ?? UiSize.Zero;

    /// <summary>只排布当前显示的子元素</summary>
    /// <param name="rect">可用矩形</param>
    protected override void ArrangeCore(UiRect rect) => Active?.Arrange(new UiRect(rect.X - LayoutSlot.X, rect.Y - LayoutSlot.Y, rect.Width, rect.Height));
}
