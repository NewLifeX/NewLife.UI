using System.Runtime.CompilerServices;
using NewLife.UI.Controls;

namespace NewLife.UI.Accessibility;

/// <summary>焦点边界策略：标记元素是否由原生控件接管焦点与输入，避免原生和自绘双重派发</summary>
public sealed class UiFocusBoundary
{
    /// <summary>目标元素</summary>
    public UiElement Element { get; }

    /// <summary>是否由原生控件负责焦点与输入；为真时自绘层不重复派发焦点事件</summary>
    public Boolean IsNativeOwned { get; set; }

    /// <summary>原生控件是否已持有焦点</summary>
    public Boolean HasNativeFocus { get; set; }

    /// <summary>实例化焦点边界</summary>
    /// <param name="element">元素</param>
    public UiFocusBoundary(UiElement element)
    {
        Element = element ?? throw new ArgumentNullException(nameof(element));
    }
}

/// <summary>焦点边界辅助：判断焦点归属并防止原生/自绘画重复派发</summary>
public static class UiFocusBoundaryExtensions
{
    private static readonly ConditionalWeakTable<UiElement, UiFocusBoundary> _boundaries = new();

    /// <summary>获取元素焦点边界</summary>
    /// <param name="element">元素</param>
    /// <returns>焦点边界</returns>
    public static UiFocusBoundary GetFocusBoundary(this UiElement element)
    {
        if (element == null) throw new ArgumentNullException(nameof(element));
        return _boundaries.GetValue(element, static e => new(e));
    }

    /// <summary>判断事件是否应交给自绘焦点层；原生持有焦点时返回 false</summary>
    /// <param name="element">目标元素</param>
    /// <returns>应由自绘层派发时为真</returns>
    public static Boolean ShouldDispatchFocus(this UiElement element)
    {
        if (element is not Control control || !control.IsEnabled) return false;
        var boundary = element.GetFocusBoundary();
        return !(boundary.IsNativeOwned && boundary.HasNativeFocus);
    }
}
