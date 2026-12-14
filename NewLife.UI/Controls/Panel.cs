namespace NewLife.UI.Controls;

/// <summary>面板基类，承载子元素并支持输入事件冒泡；默认测量与排布逻辑见 <see cref="Control"/></summary>
public class Panel : Control, Input.IInputAware
{
    /// <summary>子元素在交叉轴上是否拉伸铺满容器；默认否，按各自测量尺寸排布</summary>
    public Boolean StretchChildren { get; set; }

    /// <summary>事件处理器集合</summary>
    public IList<Action<UiElement, Input.UiInputEvent>> InputHandlers { get; } = [];
}
