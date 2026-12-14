namespace NewLife.UI.Controls;

/// <summary>单行文本输入框，支持光标定位、插入删除、选区与横向滚动</summary>
public class TextBox : InteractiveControl
{
    /// <summary>光标所在位置，取值 0 到文本长度；设置文本时自动落到末尾</summary>
    public Int32 CaretIndex
    {
        get => _caretIndex;
        set => _caretIndex = Math.Clamp(value, 0, Text.Length);
    }
    private Int32 _caretIndex;

    /// <summary>选区起点，与光标相同表示没有选区</summary>
    public Int32 SelectionStart
    {
        get => _selectionStart;
        set => _selectionStart = Math.Clamp(value, 0, Text.Length);
    }
    private Int32 _selectionStart;

    /// <summary>当前文本，赋值后光标与选区落到末尾，符合程序化设置文本的直觉</summary>
    public String Text
    {
        get => _text;
        set
        {
            _text = value ?? "";
            _caretIndex = _text.Length;
            _selectionStart = _caretIndex;
        }
    }
    private String _text = "";

    /// <summary>选区长度</summary>
    public Int32 SelectionLength => Math.Abs(CaretIndex - SelectionStart);

    /// <summary>占位提示</summary>
    public String Placeholder { get; set; } = "";

    /// <summary>最小宽度，单位逻辑像素</summary>
    public Double MinWidth { get; set; } = 120;

    /// <summary>控件高度，逻辑像素；设计稿输入框固定 34</summary>
    public Double MinHeight { get; set; } = 34;

    /// <summary>是否只读；只读时仍可选中与滚动</summary>
    public Boolean IsReadOnly { get; set; }

    /// <summary>水平滚动偏移，单位逻辑像素；负数表示最左侧</summary>
    public Double ScrollOffset { get; private set; }

    /// <summary>选区变化事件</summary>
    public event EventHandler? SelectionChanged;

    /// <summary>实例化输入框，默认挂接键盘、文本与指针处理</summary>
    public TextBox()
    {
        InputHandlers.Add(OnKeyDown);
        InputHandlers.Add(OnTextInput);
        InputHandlers.Add(OnPointerDown);
    }

    /// <summary>光标移动到文本末尾并清空选区，常用于聚焦</summary>
    public void MoveCaretToEnd()
    {
        CaretIndex = Text.Length;
        SelectionStart = CaretIndex;
        Invalidate(UiInvalidation.Render);
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>全选文本</summary>
    public void SelectAll()
    {
        SelectionStart = 0;
        CaretIndex = Text.Length;
        Invalidate(UiInvalidation.Render);
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>删除当前选区，返回被删除的文本；没有选区时返回空串</summary>
    /// <returns>被删除的文本</returns>
    public String DeleteSelection()
    {
        var start = Math.Min(CaretIndex, SelectionStart);
        var length = SelectionLength;
        if (length <= 0 || start >= Text.Length) return "";

        var removed = Text.Substring(start, Math.Min(length, Text.Length - start));
        Replace(start, removed.Length, "");
        CaretIndex = start;
        SelectionStart = start;
        EnsureScroll();
        Invalidate(UiInvalidation.Render);
        return removed;
    }

    /// <summary>在光标处插入文本，替换当前选区</summary>
    /// <param name="text">待插入文本，换行会被丢弃以保持单行语义</param>
    public void InsertText(String? text)
    {
        if (text.IsNullOrEmpty() || IsReadOnly) return;

        DeleteSelection();

        var insert = text.Replace("\r", null).Replace("\n", null);
        if (insert.Length == 0) return;

        var index = Math.Clamp(CaretIndex, 0, Text.Length);
        Replace(index, 0, insert);
        CaretIndex = index + insert.Length;
        SelectionStart = CaretIndex;
        EnsureScroll();
        Invalidate(UiInvalidation.Render);
    }

    /// <summary>退格删除光标前一个字符或整段选区</summary>
    public void Backspace()
    {
        if (IsReadOnly) return;

        if (SelectionLength > 0)
        {
            DeleteSelection();
            return;
        }
        if (CaretIndex <= 0) return;

        var index = Math.Min(CaretIndex, Text.Length);
        Replace(index - 1, 1, "");
        CaretIndex = index - 1;
        SelectionStart = CaretIndex;
        EnsureScroll();
        Invalidate(UiInvalidation.Render);
    }

    /// <summary>删除光标后一个字符</summary>
    public void Delete()
    {
        if (IsReadOnly) return;

        if (SelectionLength > 0)
        {
            DeleteSelection();
            return;
        }
        if (CaretIndex >= Text.Length) return;

        Replace(CaretIndex, 1, "");
        Invalidate(UiInvalidation.Render);
    }

    /// <summary>就地替换文本片段，保留光标与选区，避免属性赋值把它们重置到末尾</summary>
    /// <param name="start">起始索引</param>
    /// <param name="length">删除长度</param>
    /// <param name="value">插入内容</param>
    private void Replace(Int32 start, Int32 length, String value)
    {
        var text = _text;
        if (start < 0) start = 0;
        if (start > text.Length) start = text.Length;
        if (length < 0 || start + length > text.Length) length = text.Length - start;

        // 用分段拼接避免多次产生中间字符串
        _text = String.Concat(text.AsSpan(0, start), value, text.AsSpan(start + length));
    }

    /// <summary>移动光标，超出范围自动夹取</summary>
    /// <param name="delta">相对位移，负数向左</param>
    /// <param name="extendSelection">是否按住 Shift 扩展选区</param>
    public void MoveCaret(Int32 delta, Boolean extendSelection = false)
    {
        var target = Math.Clamp(CaretIndex + delta, 0, Text.Length);
        if (target == CaretIndex && !extendSelection) return;

        CaretIndex = target;
        if (!extendSelection) SelectionStart = target;
        EnsureScroll();
        Invalidate(UiInvalidation.Render);
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>按横坐标定位光标：取离该点最近的字符边界</summary>
    /// <param name="localX">相对输入框左边缘的横坐标</param>
    /// <returns>光标位置</returns>
    public Int32 CaretIndexFromX(Double localX)
    {
        var x = localX + ScrollOffset;
        var width = 0d;
        for (var i = 0; i < Text.Length; i++)
        {
            var next = width + MeasureChar(Text[i]);
            if (x < (width + next) / 2) return i;
            width = next;
        }
        return Text.Length;
    }

    /// <summary>测出一个字符的显示宽度；与合成器共用同一估算口径</summary>
    /// <param name="c">字符</param>
    /// <returns>逻辑像素宽度</returns>
    public Double MeasureChar(Char c) => c > 0x2E80 ? FontSize : FontSize * 0.55;

    /// <summary>字号，单位逻辑像素</summary>
    public Double FontSize { get; set; } = 14;

    /// <summary>内容区左内边距</summary>
    public Double InnerPadding { get; set; } = 8;

    /// <summary>高度固定为单行控件高度</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var width = Math.Max(MinWidth, 0);
        return new Layout.UiSize(Double.IsFinite(available.Width) ? Math.Min(width, available.Width) : width, MinHeight <= 0 ? 32 : MinHeight);
    }

    /// <summary>测出文本整体显示宽度</summary>
    /// <returns>逻辑像素宽度</returns>
    public Double MeasureTextWidth()
    {
        var width = 0d;
        foreach (var c in Text) width += MeasureChar(c);
        return width;
    }

    /// <summary>测出指定字符区间的显示宽度，用于选区与光标定位</summary>
    /// <param name="start">起始索引</param>
    /// <param name="end">结束索引，不含</param>
    /// <returns>逻辑像素宽度</returns>
    public Double MeasureRangeWidth(Int32 start, Int32 end)
    {
        start = Math.Clamp(start, 0, Text.Length);
        end = Math.Clamp(end, start, Text.Length);

        var width = 0d;
        for (var i = start; i < end; i++) width += MeasureChar(Text[i]);
        return width;
    }

    #region 输入处理
    private void OnPointerDown(UiElement sender, Input.UiInputEvent e)
    {
        if (e.Type != Input.UiInputEventType.PointerDown || e.Button != Input.UiPointerButton.Left) return;

        var bounds = GetBoundsInWindow();
        var index = CaretIndexFromX(e.X - bounds.X - InnerPadding);
        CaretIndex = index;
        SelectionStart = index;
        e.Handled = true;
        Invalidate(UiInvalidation.Render);
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnTextInput(UiElement sender, Input.UiInputEvent e)
    {
        if (e.Type != Input.UiInputEventType.TextInput || e.Text.IsNullOrEmpty()) return;

        InsertText(e.Text);
        e.Handled = true;
    }

    private void OnKeyDown(UiElement sender, Input.UiInputEvent e)
    {
        if (e.Type != Input.UiInputEventType.KeyDown) return;

        // 虚拟键码与 Windows 保持一致，其他平台后端负责换算
        switch (e.KeyCode)
        {
            case 8:
                Backspace();
                break;
            case 46:
                Delete();
                break;
            case 37:
                MoveCaret(-1, e.IsShiftDown);
                break;
            case 39:
                MoveCaret(1, e.IsShiftDown);
                break;
            case 36:
                MoveCaret(-CaretIndex, e.IsShiftDown);
                break;
            case 35:
                MoveCaret(Text.Length - CaretIndex, e.IsShiftDown);
                break;
            default:
                return;
        }
        e.Handled = true;
    }
    #endregion

    #region 辅助
    private void EnsureScroll()
    {
        var contentWidth = MeasureTextWidth();
        var viewport = Math.Max(0, Bounds.Width - InnerPadding * 2);
        var caret = 0d;
        for (var i = 0; i < Math.Min(CaretIndex, Text.Length); i++) caret += MeasureChar(Text[i]);

        // 光标超出右侧就整体左移，回到左侧则贴边，保证光标始终可见
        if (caret - ScrollOffset > viewport) ScrollOffset = Math.Max(0, Math.Min(caret - viewport, contentWidth - viewport));
        if (caret - ScrollOffset < 0) ScrollOffset = Math.Max(0, caret);
    }
    #endregion
}
