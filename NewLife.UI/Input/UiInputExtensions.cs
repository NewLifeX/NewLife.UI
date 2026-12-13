namespace NewLife.UI.Input;

/// <summary>输入事件路由的直接派发入口：从指定元素开始沿父链冒泡</summary>
public static class UiInputDispatcher
{
    /// <summary>从指定元素开始向父元素冒泡派发，直到被处理或到达根</summary>
    /// <param name="element">起始元素</param>
    /// <param name="e">输入事件</param>
    /// <returns>事件被处理时为真</returns>
    public static Boolean Raise(UiElement element, UiInputEvent e)
    {
        if (element == null) throw new ArgumentNullException(nameof(element));
        if (e == null) throw new ArgumentNullException(nameof(e));

        for (var current = element; current != null; current = current.Parent)
        {
            if (current is not IInputAware aware) continue;

            foreach (var handler in aware.InputHandlers)
            {
                handler(current, e);
                if (e.Handled) return true;
            }
        }

        return false;
    }
}

/// <summary>元素的事件扩展方法，用于快速挂接输入处理器</summary>
public static class UiInputExtensions
{
    /// <summary>挂接一个输入事件处理器，返回元素本身便于链式调用</summary>
    /// <typeparam name="T">元素类型</typeparam>
    /// <param name="element">目标元素，必须实现 <see cref="IInputAware"/></param>
    /// <param name="handler">处理器</param>
    /// <returns>元素本身</returns>
    public static T OnInput<T>(this T element, Action<UiElement, UiInputEvent> handler) where T : UiElement
    {
        if (element == null) throw new ArgumentNullException(nameof(element));
        if (handler == null) throw new ArgumentNullException(nameof(handler));
        if (element is not IInputAware aware)
            throw new InvalidOperationException($"Element {element.GetType().Name} does not accept input");

        aware.InputHandlers.Add(handler);
        return element;
    }
}
