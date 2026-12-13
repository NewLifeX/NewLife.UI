using System.Collections.ObjectModel;

namespace NewLife.UI.Controls;

/// <summary>列表项</summary>
public class ListBoxItem : Control
{
    /// <summary>显示文本</summary>
    public String Text { get; set; } = "";

    /// <summary>是否被选中</summary>
    public Boolean IsSelected { get; set; }

    /// <summary>列表项高度固定，便于按索引计算位置</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available) =>
        new(available.IsWidthInfinite ? 0 : available.Width, 28);
}

/// <summary>纵向列表，子项按顺序自上而下排列；点击某项即选中</summary>
public class ListBox : Control, Input.IInputAware
{
    /// <summary>实例化列表，默认挂接左键抬起选中</summary>
    public ListBox() => InputHandlers.Add(OnPointerUp);

    /// <summary>事件处理器集合</summary>
    public IList<Action<UiElement, Input.UiInputEvent>> InputHandlers { get; } = [];

    /// <summary>选中项变化事件</summary>
    public event EventHandler? SelectionChanged;

    /// <summary>选中项，未选中为 null</summary>
    public ListBoxItem? SelectedItem
    {
        get => _selected;
        set
        {
            if (ReferenceEquals(_selected, value)) return;
            if (_selected != null) _selected.IsSelected = false;
            _selected = value;
            if (_selected != null) _selected.IsSelected = true;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            Invalidate(UiInvalidation.Render);
        }
    }
    private ListBoxItem? _selected;

    /// <summary>添加一个列表项并返回该项</summary>
    /// <param name="text">显示文本</param>
    /// <returns>列表项</returns>
    public ListBoxItem AddItem(String text)
    {
        var item = new ListBoxItem { Text = text };
        Children.Add(item);
        return item;
    }

    /// <summary>全部子项纵向堆叠；高度取项目之和，纵向无限时按内容高度自适应</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var height = 0d;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;
            var size = control.Measure(new Layout.UiSize(available.IsWidthInfinite ? 0 : available.Width, 28));
            height += size.Height;
        }


        return new Layout.UiSize(available.IsWidthInfinite ? 0 : available.Width, height);
    }

    /// <summary>按顺序纵向排布子项</summary>
    /// <param name="rect">内容区矩形</param>
    protected override void ArrangeCore(Layout.UiRect rect)
    {
        var offset = 0d;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            // 子元素拿到的是相对父元素的矩形，先减掉本元素的 Bounds 偏移
            control.Arrange(new Layout.UiRect(rect.X - Bounds.X, rect.Y - Bounds.Y + offset, rect.Width, 28));
            offset += 28;
        }
    }
    /// <summary>命中列表项时切换到对应项，并标记事件已处理</summary>
    /// <param name="sender">元素</param>
    /// <param name="e">输入事件</param>
    internal void OnPointerUp(UiElement sender, Input.UiInputEvent e)
    {
        if (e.Type != Input.UiInputEventType.PointerUp || e.Button != Input.UiPointerButton.Left) return;

        // 指针坐标是窗口逻辑坐标，直接按各子项的窗口矩形判断，避免再依赖一次全树命中测试
        for (var i = 0; i < Children.Count; i++)
        {
            if (Children[i] is not ListBoxItem item) continue;
            if (!item.GetBoundsInWindow().Contains(e.X, e.Y)) continue;

            e.Handled = true;
            SelectedItem = item;
            return;
        }
    }
}