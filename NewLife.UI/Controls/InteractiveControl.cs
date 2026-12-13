namespace NewLife.UI.Controls;

/// <summary>可参与命中测试与输入的控件基类</summary>
public abstract class InteractiveControl : Control, Input.IInputAware, IUiContext
{
    #region IUiContext 实现
    // 交互控件同时充当元素的“就近上下文”，让输入路由可以在不知道宿主的情况下请求焦点
    void IUiContext.RequestLayout() => Context?.RequestLayout();

    void IUiContext.RequestRender(UiElement element, Layout.UiRect region) => Context?.RequestRender(element, region);

    void IUiContext.RequestInvalidate(UiElement element, UiInvalidation flags) => Context?.RequestInvalidate(element, flags);

    void IUiContext.Focus(UiElement? element) => Context?.Focus(element);

    Layout.UiSize IUiContext.ClientSize => Context?.ClientSize ?? Layout.UiSize.Zero;

    Double IUiContext.Scaling => Context?.Scaling ?? 1;
    #endregion

    /// <summary>实例化交互控件，默认参与 Tab 焦点导航</summary>
    protected InteractiveControl() => Focusable = true;
    /// <summary>是否可用；不可用时命中测试不把它作为目标</summary>
    public override Boolean IsEnabled
    {
        get => base.IsEnabled;
        set
        {
            if (base.IsEnabled == value) return;
            base.IsEnabled = value;
            Invalidate(UiInvalidation.Render);
        }
    }

    /// <summary>事件处理器集合</summary>
    public IList<Action<UiElement, Input.UiInputEvent>> InputHandlers { get; } = [];

    /// <summary>不可用元素不接收输入</summary>
    /// <param name="x">相对父元素横坐标</param>
    /// <param name="y">相对父元素纵坐标</param>
    /// <returns>命中且可用时为真</returns>
    public override Boolean HitTest(Double x, Double y) => IsEnabled && base.HitTest(x, y);

    /// <summary>是否获得键盘焦点</summary>
    public Boolean IsFocused => Context is Hosting.IUiFocusScope scope && ReferenceEquals(scope.FocusedElement, this);

    /// <summary>指针是否悬停在本控件上，由指针移动事件维护，供伪状态样式使用</summary>
    public Boolean IsPointerOver { get; private set; }

    /// <summary>是否按下指针，由 PointerDown/PointerUp 维护</summary>
    public Boolean IsPressed { get; private set; }

    /// <summary>更新指针悬停态，状态变化时触发重绘；仅可参与输入的控件支持</summary>
    /// <param name="over">是否悬停</param>
    public void SetPointerOver(Boolean over)
    {
        if (IsPointerOver == over) return;

        IsPointerOver = over;
        Invalidate(UiInvalidation.Render);
        OnStateChanged();
    }

    /// <summary>更新按下态，状态变化时触发重绘</summary>
    /// <param name="pressed">是否按下</param>
    public void SetPressed(Boolean pressed)
    {
        if (IsPressed == pressed) return;

        IsPressed = pressed;
        Invalidate(UiInvalidation.Render);
        OnStateChanged();
    }

    /// <summary>按输入事件类型推断伪状态：移动刷新悬停，按下置按下态，抬起复位</summary>
    /// <param name="e">输入事件</param>
    internal void UpdatePointerState(Input.UiInputEvent e)
    {
        switch (e.Type)
        {
            case Input.UiInputEventType.PointerEnter:
                SetPointerOver(true);
                break;
            case Input.UiInputEventType.PointerLeave:
                SetPointerOver(false);
                SetPressed(false);
                break;
            case Input.UiInputEventType.PointerDown:
                SetPressed(true);
                break;
            case Input.UiInputEventType.PointerUp:
                SetPressed(false);
                break;
        }
    }
}
