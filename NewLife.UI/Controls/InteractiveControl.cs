namespace NewLife.UI.Controls;

/// <summary>可参与命中测试与输入的控件基类</summary>
public abstract class InteractiveControl : Control, Input.IInputAware
{
    /// <summary>是否可用；不可用时命中测试不把它作为目标</summary>
    public Boolean IsEnabled { get; set; } = true;

    /// <summary>事件处理器集合</summary>
    public IList<Action<UiElement, Input.UiInputEvent>> InputHandlers { get; } = [];

    /// <summary>不可用元素不接收输入</summary>
    /// <param name="x">相对父元素横坐标</param>
    /// <param name="y">相对父元素纵坐标</param>
    /// <returns>命中且可用时为真</returns>
    public override Boolean HitTest(Double x, Double y) => IsEnabled && base.HitTest(x, y);
}
