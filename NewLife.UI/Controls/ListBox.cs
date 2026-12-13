using System.Collections.ObjectModel;

namespace NewLife.UI.Controls;

/// <summary>列表项</summary>
public class ListBoxItem : Control
{
    /// <summary>显示文本</summary>
    public String Text { get; set; } = "";

    /// <summary>是否被选中</summary>
    public Boolean IsSelected
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(UiInvalidation.Render);
        }
    }

    /// <summary>指针是否悬停在本项上</summary>
    public Boolean IsPointerOver
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(UiInvalidation.Render);
        }
    }

    /// <summary>列表项高度固定，便于按索引计算位置</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available) =>
        new(available.IsWidthInfinite ? 0 : available.Width, 28);
}

/// <summary>列表，子项按排列方向依次排布；点击某项即选中，方向键移动选中项</summary>
public class ListBox : Control, Input.IInputAware
{
    private const Double ItemHeight = 28;

    /// <summary>实例化列表，默认挂接指针与键盘处理；列表本身参与焦点导航</summary>
    public ListBox()
    {
        Focusable = true;
        InputHandlers.Add(OnPointerUp);
        InputHandlers.Add(OnKeyDown);
    }

    /// <summary>排列方向，默认纵向</summary>
    public Layout.UiOrientation Orientation { get; set; } = Layout.UiOrientation.Vertical;

    /// <summary>事件处理器集合</summary>
    public IList<Action<UiElement, Input.UiInputEvent>> InputHandlers { get; } = [];

    /// <summary>选中项变化事件</summary>
    public event EventHandler? SelectionChanged;

    /// <summary>是否启用多选；启用后点击项在选中集合中增减</summary>
    public Boolean IsMultiSelect { get; set; }

    /// <summary>多选时的选中集合，按加入顺序保存</summary>
    public IReadOnlyList<ListBoxItem> SelectedItems => _multi;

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
    private readonly List<ListBoxItem> _multi = [];

    /// <summary>添加一个列表项并返回该项</summary>
    /// <param name="text">显示文本</param>
    /// <returns>列表项</returns>
    public ListBoxItem AddItem(String text)
    {
        var item = new ListBoxItem { Text = text };
        Children.Add(item);
        return item;
    }

    /// <summary>清空全部列表项</summary>
    public void ClearItems()
    {
        SelectedItem = null;
        Children.Clear();
        Invalidate(UiInvalidation.Measure | UiInvalidation.Render);
    }

    /// <summary>按方向累加子项尺寸；纵向时高度为项目之和，横向时宽度为项目之和</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var horizontal = Orientation == Layout.UiOrientation.Horizontal;
        var total = 0d;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;
            var size = horizontal
                ? control.Measure(new Layout.UiSize(200, available.IsHeightInfinite ? 0 : available.Height))
                : control.Measure(new Layout.UiSize(available.IsWidthInfinite ? 0 : available.Width, ItemHeight));
            total += horizontal ? size.Width : size.Height;
        }

        return horizontal
            ? new Layout.UiSize(total, available.IsHeightInfinite ? ItemHeight : available.Height)
            : new Layout.UiSize(available.IsWidthInfinite ? 0 : available.Width, total);
    }

    /// <summary>按排列方向依次排布子项</summary>
    /// <param name="rect">内容区矩形</param>
    protected override void ArrangeCore(Layout.UiRect rect)
    {
        var horizontal = Orientation == Layout.UiOrientation.Horizontal;
        var offset = 0d;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            // 子元素拿到的是相对父元素的矩形，先减掉本元素的 Bounds 偏移
            var x = rect.X - Bounds.X;
            var y = rect.Y - Bounds.Y;
            var slot = horizontal
                ? new Layout.UiRect(x + offset, y, control.DesiredSize.Width, rect.Height)
                : new Layout.UiRect(x, y + offset, rect.Width, ItemHeight);
            control.Arrange(slot);
            offset += horizontal ? slot.Width : slot.Height;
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
            if (IsMultiSelect) ToggleMultiSelect(item, e.IsControlDown || e.IsShiftDown);
            else SelectedItem = item;
            return;
        }
    }

    /// <summary>多选模式下增减选中项；未按修饰键时先清空再选中，行为接近系统列表</summary>
    /// <param name="item">目标项</param>
    /// <param name="additive">是否累加，按下 Ctrl 或 Shift 时为真</param>
    public void ToggleMultiSelect(ListBoxItem item, Boolean additive)
    {
        if (!additive)
        {
            foreach (var each in _multi) each.IsSelected = false;
            _multi.Clear();
        }

        if (_multi.Contains(item))
        {
            item.IsSelected = false;
            _multi.Remove(item);
        }
        else
        {
            item.IsSelected = true;
            _multi.Add(item);
        }

        _selected = _multi.Count > 0 ? _multi[^1] : null;
        SelectionChanged?.Invoke(this, EventArgs.Empty);
        Invalidate(UiInvalidation.Render);
    }

    /// <summary>方向键移动选中项，Home/End 跳到首尾</summary>
    /// <param name="sender">元素</param>
    /// <param name="e">输入事件</param>
    internal void OnKeyDown(UiElement sender, Input.UiInputEvent e)
    {
        if (e.Type != Input.UiInputEventType.KeyDown) return;

        var forward = Orientation == Layout.UiOrientation.Horizontal ? 39 : 40;
        var backward = Orientation == Layout.UiOrientation.Horizontal ? 37 : 38;
        var delta = e.KeyCode == forward ? 1 : e.KeyCode == backward ? -1 : 0;

        if (delta == 0)
        {
            if (e.KeyCode == 36) SelectIndex(0);
            else if (e.KeyCode == 35) SelectIndex(Children.Count - 1);
            else return;
        }
        else
        {
            var index = SelectedItem == null ? -1 : Children.IndexOf(SelectedItem);
            SelectIndex(index < 0 ? (delta > 0 ? 0 : Children.Count - 1) : index + delta);
        }

        e.Handled = true;
    }

    /// <summary>按索引选中子项，越界自动夹取</summary>
    /// <param name="index">索引</param>
    public void SelectIndex(Int32 index)
    {
        if (Children.Count == 0) return;

        var item = Children[Math.Clamp(index, 0, Children.Count - 1)] as ListBoxItem;
        if (item != null) SelectedItem = item;
    }
}