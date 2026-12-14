using NewLife.Imaging.Drawing;

namespace NewLife.UI.Controls;

/// <summary>列表项</summary>
public class ListBoxItem : Control
{
    /// <summary>显示文本</summary>
    public String Text { get; set; } = "";

    /// <summary>文字字号，逻辑像素</summary>
    public Double FontSize { get; set; } = 14;

    /// <summary>文字左边距，逻辑像素</summary>
    public Double LeftPadding { get; set; } = 8;

    /// <summary>右侧状态文字，如"就绪""已选中"；为空时不显示</summary>
    public String Status { get; set; } = "";

    /// <summary>列表项高度，逻辑像素</summary>
    public Double MinHeight { get; set; } = 28;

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
        new(available.IsWidthInfinite ? 0 : available.Width, MinHeight);
}

/// <summary>列表，子项按排列方向依次排布；点击某项即选中，方向键移动选中项</summary>
public class ListBox : Control, Input.IInputAware
{

    /// <summary>实例化列表，默认挂接指针与键盘处理；列表本身参与焦点导航</summary>
    public ListBox()
    {
        Focusable = true;
        InputHandlers.Add(OnPointerUp);
        InputHandlers.Add(OnKeyDown);
        InputHandlers.Add(OnWheel);
    }

    /// <summary>排列方向，默认纵向</summary>
    public Layout.UiOrientation Orientation { get; set; } = Layout.UiOrientation.Vertical;

    /// <summary>列表自身高度，逻辑像素；为 0 时按内容或父级可用空间计算</summary>
    public Double MinHeight { get; set; }

    /// <summary>是否启用虚拟化：只对可见窗口内的子项测量与排布，其余子项跳过</summary>
    public Boolean IsVirtualized { get; set; }

    /// <summary>项高度，逻辑像素；与子项 <see cref="ListBoxItem.MinHeight"/> 对齐，按索引计算位置依赖它</summary>
    public Double ItemHeight { get; set; } = 28;

    /// <summary>虚拟化时的滚动偏移，单位逻辑像素；为 0 表示从第一项开始</summary>
    public Double ScrollOffset
    {
        get => _scrollOffset;
        set
        {
            var max = Math.Max(0, TotalExtent - ViewportExtent);
            var next = Math.Clamp(value, 0, max);
            if (Math.Abs(_scrollOffset - next) < 0.01) return;

            _scrollOffset = next;
            Invalidate(UiInvalidation.Measure | UiInvalidation.Render);
        }
    }
    private Double _scrollOffset;

    /// <summary>全部子项在主轴上的总长度；虚拟化时按子项数量直接推算</summary>
    public Double TotalExtent
    {
        get
        {
            if (!IsVirtualized) return 0;
            return Orientation == Layout.UiOrientation.Horizontal ? Children.Count * ItemHeight : Children.Count * ItemHeight;
        }
    }

    /// <summary>当前可见视口在主轴上的长度</summary>
    public Double ViewportExtent => Orientation == Layout.UiOrientation.Horizontal ? Bounds.Width : Bounds.Height;

    /// <summary>项间分隔线颜色；为空时不画分隔线</summary>
    public ImageColor? SeparatorBrush { get; set; }

    /// <summary>滚动到指定子项，使其进入可见窗口</summary>
    /// <param name="index">子项索引</param>
    public void ScrollIntoView(Int32 index)
    {
        if (!IsVirtualized || index < 0 || index >= Children.Count) return;

        var start = index * ItemHeight;
        if (start < ScrollOffset) ScrollOffset = start;
        else if (start + ItemHeight > ScrollOffset + ViewportExtent) ScrollOffset = start + ItemHeight - ViewportExtent;
    }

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

    /// <summary>按方向累加子项尺寸；虚拟化时只测量可见窗口内的子项，高度按总项数推算</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var horizontal = Orientation == Layout.UiOrientation.Horizontal;

        if (IsVirtualized)
        {
            // 虚拟化：成本与可见项数量成正比，与总项数无关
            var viewport = horizontal ? available.Width : available.Height;
            var total = Children.Count * ItemHeight;
            var (first, last) = GetVisibleRange(viewport);
            for (var i = first; i <= last; i++)
            {
                if (Children[i] is not ListBoxItem item) continue;
                item.Measure(horizontal
                    ? new Layout.UiSize(ItemHeight, Double.IsFinite(viewport) ? viewport : 0)
                    : new Layout.UiSize(available.IsWidthInfinite ? 0 : available.Width, ItemHeight));
            }

            return horizontal
                ? new Layout.UiSize(total, available.IsHeightInfinite ? ItemHeight : available.Height)
                : new Layout.UiSize(available.IsWidthInfinite ? 0 : available.Width, total);
        }

        var sum = 0d;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;
            var size = horizontal
                ? control.Measure(new Layout.UiSize(200, available.IsHeightInfinite ? 0 : available.Height))
                : control.Measure(new Layout.UiSize(available.IsWidthInfinite ? 0 : available.Width, ItemHeight));
            sum += horizontal ? size.Width : size.Height;
        }

        return horizontal
            ? new Layout.UiSize(sum, available.IsHeightInfinite ? ItemHeight : available.Height)
            : new Layout.UiSize(available.IsWidthInfinite ? 0 : available.Width, MinHeight > 0 ? Math.Max(MinHeight, sum) : sum);
    }

    /// <summary>按排列方向依次排布子项；虚拟化时只排布可见窗口内的子项，其余折叠为零矩形</summary>
    /// <param name="rect">内容区矩形</param>
    protected override void ArrangeCore(Layout.UiRect rect)
    {
        var horizontal = Orientation == Layout.UiOrientation.Horizontal;

        // 子元素拿到的是相对父元素的矩形，先减掉本元素的绝对原点
        var baseX = rect.X - LayoutSlot.X;
        var baseY = rect.Y - LayoutSlot.Y;

        if (IsVirtualized)
        {
            var (first, last) = GetVisibleRange(horizontal ? rect.Width : rect.Height);
            for (var i = 0; i < Children.Count; i++)
            {
                if (Children[i] is not Control control) continue;

                if (i < first || i > last)
                {
                    // 窗口外的子项排到零矩形，命中测试与绘制都会跳过它们
                    control.Arrange(Layout.UiRect.Empty);
                    continue;
                }

                var start = i * ItemHeight - ScrollOffset;
                control.Arrange(horizontal
                    ? new Layout.UiRect(baseX + start, baseY, ItemHeight, rect.Height)
                    : new Layout.UiRect(baseX, baseY + start, rect.Width, ItemHeight));
            }
            return;
        }

        var offset = 0d;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;

            var slot = horizontal
                ? new Layout.UiRect(baseX + offset, baseY, control.DesiredSize.Width, rect.Height)
                : new Layout.UiRect(baseX, baseY + offset, rect.Width, ItemHeight);
            control.Arrange(slot);
            offset += horizontal ? slot.Width : slot.Height;
        }
    }

    /// <summary>按滚动偏移算出可见子项区间，两端各多算一项以减少滚动时的跳变</summary>
    /// <param name="viewport">视口主轴长度</param>
    /// <returns>首个与最后一个可见索引</returns>
    private (Int32 First, Int32 Last) GetVisibleRange(Double viewport)
    {
        if (Children.Count == 0) return (0, -1);
        if (!Double.IsFinite(viewport) || viewport <= 0) return (0, Children.Count - 1);

        var first = (Int32)Math.Floor(ScrollOffset / ItemHeight) - 1;
        var last = (Int32)Math.Ceiling((ScrollOffset + viewport) / ItemHeight);
        return (Math.Clamp(first, 0, Children.Count - 1), Math.Clamp(last, 0, Children.Count - 1));
    }

    /// <summary>命中列表项时切换到对应项，并标记事件已处理</summary>
    /// <param name="sender">元素</param>
    /// <param name="e">输入事件</param>
    internal void OnPointerUp(UiElement sender, Input.UiInputEvent e)
    {
        if (e.Type != Input.UiInputEventType.PointerUp || e.Button != Input.UiPointerButton.Left) return;

        // 事件可能从列表项冒泡上来，先把局部坐标换算到列表自身再算索引
        var localY = ToLocalY(e);
        if (localY >= 0 && TryGetIndexAt(localY, out var index))
        {
            e.Handled = true;
            if (IsMultiSelect) ToggleMultiSelect((ListBoxItem)Children[index], e.IsControlDown || e.IsShiftDown);
            else SelectIndex(index);
            return;
        }

        // 没有局部坐标（程序化合成的事件）时退回逐项判断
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

    /// <summary>把事件自带的局部坐标换算为相对列表顶部的纵坐标</summary>
    /// <param name="e">输入事件</param>
    /// <returns>相对列表顶部的纵坐标；无法换算时返回 -1</returns>
    private Double ToLocalY(Input.UiInputEvent e)
    {
        if (e.LocalY < 0) return -1;

        // 命中元素是列表自身时直接可用，从子项冒泡上来时要补上子项的偏移
        if (e.Source == this) return e.LocalY;

        var top = GetBoundsInWindow().Y;
        return e.Y - top;
    }

    /// <summary>按相对列表内容区的纵向坐标算出命中的子项索引</summary>
    /// <param name="localY">相对列表顶部的纵向坐标</param>
    /// <param name="index">子项索引</param>
    /// <returns>命中子项时为真</returns>
    public Boolean TryGetIndexAt(Double localY, out Int32 index)
    {
        index = -1;
        if (Orientation == Layout.UiOrientation.Horizontal) return false;

        var offset = localY - Padding.Top + (IsVirtualized ? ScrollOffset : 0);
        if (offset < 0) return false;

        var candidate = (Int32)Math.Floor(offset / ItemHeight);
        if (candidate < 0 || candidate >= Children.Count) return false;

        index = candidate;
        return true;
    }

    /// <summary>滚轮滚动：虚拟化列表按行高推进滚动偏移</summary>
    /// <param name="sender">元素</param>
    /// <param name="e">输入事件</param>
    internal void OnWheel(UiElement sender, Input.UiInputEvent e)
    {
        if (!IsVirtualized || e.Type != Input.UiInputEventType.Wheel) return;

        var delta = e.Delta == 0 ? ItemHeight * 3 : e.Delta * ItemHeight * 3;
        ScrollOffset += delta;
        e.Handled = true;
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