namespace NewLife.UI.Input;

/// <summary>可接收输入的元素，实现该接口即可在冒泡阶段处理事件</summary>
public interface IInputAware
{
    /// <summary>事件处理器集合，按注册顺序执行</summary>
    IList<Action<UiElement, UiInputEvent>> InputHandlers { get; }
}
