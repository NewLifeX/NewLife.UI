namespace NewLife.UI.Controls;

/// <summary>面板基类，承载子元素并支持输入事件冒泡；默认测量与排布逻辑见 <see cref="Control"/></summary>
public class Panel : Control, Input.IInputAware
{
    /// <summary>事件处理器集合</summary>
    public IList<Action<UiElement, Input.UiInputEvent>> InputHandlers { get; } = [];
}
