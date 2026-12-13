using NewLife.UI.Layout;
using NewLife.UI.Rendering;

namespace NewLife.UI.Hosting;

/// <summary>离屏界面宿主：驱动界面树完成测量、排布与合成，把结果画进图像帧。
/// 平台后端（窗口、截图、自动化测试）复用同一实现，保证"界面树 → 像素"只有一条路径</summary>
public sealed class OffscreenHost : IUiContext
{
    #region 属性
    /// <summary>根元素</summary>
    public UiElement Root { get; }

    /// <summary>当前逻辑像素尺寸</summary>
    public UiSize ClientSize { get; private set; }

    /// <summary>设备缩放比例</summary>
    public Double Scaling { get; set; } = 1;

    /// <summary>本帧是否收到过布局失效请求</summary>
    public Boolean LayoutRequested { get; private set; }

    /// <summary>本帧收到过绘制失效请求</summary>
    public Boolean RenderRequested { get; private set; }
    #endregion

    #region 构造
    /// <summary>实例化离屏宿主</summary>
    /// <param name="root">根元素</param>
    /// <param name="size">逻辑像素尺寸</param>
    public OffscreenHost(UiElement root, UiSize size)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));

        Root = root;
        ClientSize = size;
        Attach(root);
    }
    #endregion

    #region 方法
    /// <summary>修改窗口尺寸，并触发重新布局</summary>
    /// <param name="size">新的逻辑像素尺寸</param>
    public void Resize(UiSize size)
    {
        ClientSize = size;
        RequestLayout();
    }

    /// <summary>完成一次布局：测量根元素，再按客户区尺寸排布</summary>
    public void RunLayout()
    {
        if (Root is not Controls.Control root)
        {
            LayoutRequested = false;
            return;
        }

        root.Measure(ClientSize);
        root.Arrange(new UiRect(0, 0, ClientSize.Width, ClientSize.Height));
        LayoutRequested = false;
    }

    /// <summary>把界面树合成为图像帧；调用前应先执行 <see cref="RunLayout"/></summary>
    /// <param name="frame">目标帧，尺寸应与客户区按缩放换算后一致</param>
    /// <param name="theme">绘制主题</param>
    public void Render(Imaging.ImageFrame frame, UiTheme theme)
    {
        if (frame == null) throw new ArgumentNullException(nameof(frame));
        if (theme == null) throw new ArgumentNullException(nameof(theme));

        var compositor = new UiCompositor(frame, theme, (Single)Scaling);
        compositor.Draw(Root);
        RenderRequested = false;
    }

    /// <summary>请求重新布局</summary>
    public void RequestLayout()
    {
        LayoutRequested = true;
        Root.Invalidate(UiInvalidation.Measure);
    }

    /// <summary>请求重绘指定区域</summary>
    /// <param name="element">变化元素</param>
    /// <param name="region">重绘区域</param>
    public void RequestRender(UiElement element, UiRect region) => RenderRequested = true;

    /// <summary>元素失效通知</summary>
    /// <param name="element">失效元素</param>
    /// <param name="flags">失效类型</param>
    public void RequestInvalidate(UiElement element, UiInvalidation flags)
    {
        if ((flags & (UiInvalidation.Measure | UiInvalidation.Arrange)) != 0) LayoutRequested = true;
        if ((flags & UiInvalidation.Render) != 0) RenderRequested = true;
    }
    #endregion

    #region 辅助
    private void Attach(UiElement element)
    {
        element.Context = this;
        foreach (var child in element.Children) Attach(child);
    }
    #endregion
}
