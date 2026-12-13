using NewLife.UI.Layout;

namespace NewLife.UI;

/// <summary>界面上下文，宿主（窗口或离屏渲染器）与界面树的唯一交会点</summary>
public interface IUiContext
{
    /// <summary>请求重新测量与排布</summary>
    void RequestLayout();

    /// <summary>请求把指定元素的指定范围重新绘制</summary>
    /// <param name="element">发生变化的元素</param>
    /// <param name="region">需要重绘的区域，空表示整窗</param>
    void RequestRender(UiElement element, UiRect region);

    /// <summary>元素失效通知，由根元素向上汇总后交给宿主</summary>
    /// <param name="element">失效元素</param>
    /// <param name="flags">失效类型</param>
    void RequestInvalidate(UiElement element, UiInvalidation flags);

    /// <summary>焦点请求，由界面上下文（宿主）实现；是否真的变化由 <see cref="IUiFocusScope.Focus"/> 返回</summary>
    /// <param name="element">目标元素</param>
    void Focus(UiElement? element);

    /// <summary>当前逻辑像素尺寸</summary>
    UiSize ClientSize { get; }

    /// <summary>设备缩放比例，1.0 表示 96 DPI</summary>
    Double Scaling { get; }
}
