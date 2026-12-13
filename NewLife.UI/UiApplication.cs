using NewLife.UI.Controls;
using NewLife.UI.Layout;

namespace NewLife.UI;

/// <summary>应用入口：组合宿主与窗口，驱动消息循环并调度布局与合成</summary>
public sealed class UiApplication : IDisposable
{
    private readonly Hosting.OffscreenHost _host;

    /// <summary>根元素</summary>
    public UiElement Root => _host.Root;

    /// <summary>绘制主题</summary>
    public Rendering.UiTheme Theme { get; set; } = Rendering.UiTheme.CreateLight();

    /// <summary>界面上下文，供控件与样式访问</summary>
    public IUiContext Context => _host;

    /// <summary>实例化应用</summary>
    /// <param name="root">根元素，通常是 <see cref="StackPanel"/> 或 <see cref="Grid"/></param>
    /// <param name="size">初始客户区尺寸，逻辑像素</param>
    public UiApplication(UiElement root, UiSize size)
    {
        _host = new Hosting.OffscreenHost(root, size);
    }

    /// <summary>添加全局样式表，并按当前树重新级联一次</summary>
    /// <param name="sheet">样式表</param>
    public void ApplyStyles(Styling.UiStyleSheet sheet)
    {
        if (sheet == null) throw new ArgumentNullException(nameof(sheet));

        ApplyStyleTo(Root, sheet);
    }

    /// <summary>把焦点移交给指定元素</summary>
    /// <param name="element">目标元素，传 null 表示清除焦点</param>
    public void Focus(UiElement? element) => _host.Focus(element);

    /// <summary>当前持有键盘焦点的元素</summary>
    public UiElement? FocusedElement => _host.FocusedElement;

    /// <summary>按 Tab 顺序移动焦点</summary>
    /// <param name="backward">是否反向（Shift+Tab）</param>
    /// <returns>新的焦点元素</returns>
    public UiElement? MoveFocus(Boolean backward = false) => _host.MoveFocus(backward);

    /// <summary>调度一次完整帧：按需布局，再合成到目标帧；窗口与离屏测试都走这一条路径</summary>
    /// <param name="frame">目标帧</param>
    /// <returns>本次是否真正重绘</returns>
    public Boolean Update(Imaging.ImageFrame frame) => _host.Update(frame, Theme);

    /// <summary>请求一次布局</summary>
    public void RequestLayout() => _host.RequestLayout();

    /// <summary>执行布局，返回本帧是否发生布局</summary>
    /// <returns>发生布局时为真</returns>
    public Boolean UpdateLayout()
    {
        // 首帧必须完成一次布局，否则元素没有 Bounds，命中测试与绘制都会落空
        var first = Root is Controls.Control control && control.Bounds.IsEmpty;
        if (!_host.LayoutRequested && !first) return false;

        _host.RunLayout();
        return true;
    }

    /// <summary>把界面合成为图像帧</summary>
    /// <param name="frame">目标帧</param>
    public void Render(Imaging.ImageFrame frame) => _host.Render(frame, Theme);

    /// <summary>派发输入事件。键盘事件按焦点元素派发并向上冒泡；指针事件按命中元素派发</summary>
    /// <param name="e">输入事件</param>
    /// <returns>命中的元素</returns>
    public UiElement? Dispatch(Input.UiInputEvent e)
    {
        if (e == null) return null;

        if (e.Type is Input.UiInputEventType.KeyDown or Input.UiInputEventType.KeyUp or Input.UiInputEventType.TextInput)
        {
            // Tab 在焦点体系内拦截，不再往下传，避免控件重复处理
            if (e.Type == Input.UiInputEventType.KeyDown && e.KeyCode == 9)
            {
                MoveFocus(e.IsShiftDown);
                e.Handled = true;
                return FocusedElement;
            }

            var focused = _host.FocusedElement;
            if (focused == null) return null;

            Input.UiInputRouter.RaiseBubble(focused, e);
            return focused;
        }

        return Input.UiInputRouter.Dispatch(Root, e);
    }

    /// <inheritdoc/>
    public void Dispose() { }

    private static void ApplyStyleTo(UiElement element, Styling.UiStyleSheet sheet)
    {
        sheet.Apply(element);
        foreach (var child in element.Children) ApplyStyleTo(child, sheet);
    }
}
