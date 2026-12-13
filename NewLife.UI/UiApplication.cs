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

    /// <summary>请求一次布局</summary>
    public void RequestLayout() => _host.RequestLayout();

    /// <summary>执行布局，返回本帧是否发生布局</summary>
    /// <returns>发生布局时为真</returns>
    public Boolean UpdateLayout()
    {
        if (!_host.LayoutRequested) return false;

        _host.RunLayout();
        return true;
    }

    /// <summary>把界面合成为图像帧</summary>
    /// <param name="frame">目标帧</param>
    public void Render(Imaging.ImageFrame frame) => _host.Render(frame, Theme);

    /// <summary>派发输入事件</summary>
    /// <param name="e">输入事件</param>
    /// <returns>命中的元素</returns>
    public UiElement? Dispatch(Input.UiInputEvent e) => Input.UiInputRouter.Dispatch(Root, e);

    /// <inheritdoc/>
    public void Dispose() { }

    private static void ApplyStyleTo(UiElement element, Styling.UiStyleSheet sheet)
    {
        sheet.Apply(element);
        foreach (var child in element.Children) ApplyStyleTo(child, sheet);
    }
}
