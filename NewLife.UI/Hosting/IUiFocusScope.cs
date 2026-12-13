namespace NewLife.UI.Hosting;

/// <summary>焦点作用域，由宿主实现；控件通过界面上下文查询自身是否获得焦点</summary>
public interface IUiFocusScope
{
    /// <summary>当前持有键盘焦点的元素，没有焦点时为 null</summary>
    UiElement? FocusedElement { get; }

    /// <summary>把焦点移交给指定元素，传 null 表示清除焦点</summary>
    /// <param name="element">目标元素</param>
    /// <returns>焦点真的发生变化时为真</returns>
    Boolean FocusElement(UiElement? element);
}
