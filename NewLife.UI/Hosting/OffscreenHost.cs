using NewLife.UI.Layout;
using NewLife.UI.Rendering;

namespace NewLife.UI.Hosting;

/// <summary>离屏界面宿主：驱动界面树完成测量、排布与合成，把结果画进图像帧。
/// 平台后端（窗口、截图、自动化测试）复用同一实现，保证"界面树 → 像素"只有一条路径</summary>
public sealed class OffscreenHost : IUiContext, IUiFocusScope
{
    private Boolean _inUpdate;

    #region 属性
    /// <summary>根元素</summary>
    public UiElement Root { get; }

    /// <summary>当前持有键盘焦点的元素</summary>
    public UiElement? FocusedElement { get; private set; }

    /// <summary>当前逻辑像素尺寸</summary>
    public UiSize ClientSize { get; private set; }

    /// <summary>设备缩放比例</summary>
    public Double Scaling { get; set; } = 1;

    /// <summary>本帧是否收到过布局失效请求</summary>
    public Boolean LayoutRequested { get; private set; }

    /// <summary>本帧收到过绘制失效请求</summary>
    public Boolean RenderRequested { get; private set; }

    /// <summary>最近一帧需要重绘的区域（窗口逻辑像素）。空区域表示整窗重绘</summary>
    public UiRect DirtyRegion { get; private set; } = UiRect.Empty;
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

        // 窗口根按客户区无约束宽度测量内容，再按客户区排布；
        // DockPanel 根若按有限高度测量，Fill 区会被拉成整窗高
        root.Measure(new UiSize(ClientSize.Width, Double.PositiveInfinity));
        root.Arrange(new UiRect(0, 0, ClientSize.Width, ClientSize.Height));
        LayoutRequested = false;
    }

    /// <summary>驱动一次完整帧：需要时布局，然后按脏区绘制。</summary>
    /// <param name="frame">目标帧</param>
    /// <param name="theme">绘制主题</param>
    /// <returns>本次是否真正发生了绘制</returns>
    /// <remarks>只要发生过布局就整窗重绘：元素位置变化会影响不在脏区里的邻接像素，
    /// 纯绘制失效才按脏区裁剪重绘，避免逐像素优化的收益被残影抵消</remarks>
    public Boolean Update(Imaging.ImageFrame frame, UiTheme theme)
    {
        if (frame == null) throw new ArgumentNullException(nameof(frame));
        if (theme == null) throw new ArgumentNullException(nameof(theme));

        var painted = LayoutRequested || RenderRequested;
        _inUpdate = true;
        try
        {
            if (LayoutRequested)
            {
                // 本次布局会改变元素位置，脏区不能只按失效元素算，必须整窗重绘
                DirtyRegion = UiRect.Empty;
                LastLayoutChanged = true;
            }
            else
            {
                LastLayoutChanged = false;
            }

            RunLayout();
            Render(frame, theme);
        }
        finally
        {
            _inUpdate = false;
        }
        return painted;
    }

    /// <summary>仅当本次绘制前没有发生元素位置变化时，<see cref="LastDirtyRegion"/> 才可作为局部回贴依据</summary>
    public Boolean LastLayoutChanged { get; private set; }

    /// <summary>把界面树合成为图像帧；调用前应先执行 <see cref="RunLayout"/></summary>
    /// <param name="frame">目标帧，尺寸应与客户区按缩放换算后一致</param>
    /// <param name="theme">绘制主题</param>
    public void Render(Imaging.ImageFrame frame, UiTheme theme)
    {
        if (frame == null) throw new ArgumentNullException(nameof(frame));
        if (theme == null) throw new ArgumentNullException(nameof(theme));

        var compositor = new UiCompositor(frame, theme, (Single)Scaling);
        var dirty = DirtyRegion;
        _inUpdate = true;
        try
        {
            compositor.Draw(Root, dirty);
        }
        finally
        {
            _inUpdate = false;
        }

        // 元素自身矩形之外的视觉（圆角外扩、阴影、抗锯齿）可能落在脏区外面；
        // 带这类修饰的元素按元素矩形失效时，必须让平台整帧回贴
        LastDirtyRegion = dirty;
        LastDirtySafe = !HasDecorationOverflow(Root, dirty);
        RenderRequested = false;
        DirtyRegion = UiRect.Empty;
    }

    /// <summary>本次绘制的脏区是否可以安全地只回贴该区域（不含圆角、阴影等外扩视觉）</summary>
    public Boolean LastDirtySafe { get; private set; } = true;

    /// <summary>检查脏区内是否画了带阴影或描边的控件，这类控件的像素会超出自身矩形</summary>
    private Boolean HasDecorationOverflow(UiElement element, UiRect dirty)
    {
        if (element is Controls.Control control && (control.ShadowColor != null || control.BorderBrush != null))
        {
            var bounds = element.GetBoundsInWindow();
            if (!bounds.IsEmpty && (dirty.IsEmpty || bounds.IntersectsWith(dirty))) return true;
        }

        foreach (var child in element.Children)
        {
            if (HasDecorationOverflow(child, dirty)) return true;
        }

        return false;
    }

    /// <summary>请求重新布局</summary>
    public void RequestLayout()
    {
        LayoutRequested = true;
        Root.Invalidate(UiInvalidation.Measure);
    }

    /// <summary>请求重绘指定区域，多个区域按并集累积；布局与绘制都会清空脏区</summary>
    /// <param name="element">变化元素</param>
    /// <param name="region">重绘区域，窗口逻辑像素</param>
    public void RequestRender(UiElement element, UiRect region)
    {
        RenderRequested = true;
        DirtyRegion = DirtyRegion.Union(region);
    }

    /// <summary>结束一次绘制后取得的实际重绘区域（窗口逻辑像素），供平台窗口按区域刷新</summary>
    public UiRect LastDirtyRegion { get; private set; } = UiRect.Empty;

    /// <summary>元素失效通知。布局类失效会让脏区扩为整窗，纯绘制失效按元素当前矩形累积</summary>
    /// <param name="element">失效元素</param>
    /// <param name="flags">失效类型</param>
    public void RequestInvalidate(UiElement element, UiInvalidation flags)
    {
        if ((flags & (UiInvalidation.Measure | UiInvalidation.Arrange)) != 0)
        {
            LayoutRequested = true;
            DirtyRegion = UiRect.Empty;
        }
        if ((flags & UiInvalidation.Render) != 0) RenderRequested = true;

        if (!LayoutRequested && !RenderRequested) return;

        // 布局失效后整窗重绘，无需再算区域
        if (LayoutRequested) return;

        // 只有绘制失效时按元素窗口矩形累积脏区；绘制过程中新产生的失效直接扩为整窗，
        // 避免子元素先行清空标记导致父级失效被丢弃（控件先改状态再重绘子元素的常见写法）
        if (_inUpdate || element == null)
        {
            DirtyRegion = UiRect.Empty;
            return;
        }

        var rect = element.GetBoundsInWindow();
        if (!rect.IsEmpty) DirtyRegion = DirtyRegion.Union(rect);
        else DirtyRegion = UiRect.Empty;
    }

    /// <summary>显式实现焦点请求，避免与 <see cref="IUiFocusScope.FocusElement"/> 的返回值冲突</summary>
    /// <param name="element">目标元素</param>
    void IUiContext.Focus(UiElement? element) => Focus(element);

    /// <summary>把焦点移交给指定元素；旧焦点与新焦点都会重绘。同时满足 <see cref="IUiContext.Focus"/> 与 <see cref="IUiFocusScope.FocusElement"/></summary>
    /// <param name="element">目标元素，传 null 表示清除焦点</param>
    /// <returns>焦点真的发生变化时为真</returns>
    public Boolean Focus(UiElement? element)
    {
        if (ReferenceEquals(FocusedElement, element)) return false;

        var old = FocusedElement;
        FocusedElement = element;
        old?.Invalidate(UiInvalidation.Render);
        element?.Invalidate(UiInvalidation.Render);
        return true;
    }

    /// <summary>显式实现焦点作用域，避免与 <see cref="IUiContext.Focus"/> 的返回值冲突</summary>
    /// <param name="element">目标元素</param>
    /// <returns>焦点真的发生变化时为真</returns>
    Boolean IUiFocusScope.FocusElement(UiElement? element) => Focus(element);

    /// <summary>按 Tab 顺序在可聚焦元素之间移动焦点；顺序为父元素在子元素之前的深度优先次序</summary>
    /// <param name="backward">是否反向（Shift+Tab）</param>
    /// <returns>新的焦点元素</returns>
    public UiElement? MoveFocus(Boolean backward = false)
    {
        var candidates = new List<UiElement>();
        CollectFocusable(Root, candidates);
        if (candidates.Count == 0)
        {
            Focus(null);
            return null;
        }

        var index = FocusedElement == null ? -1 : candidates.IndexOf(FocusedElement);
        var next = index < 0
            ? (backward ? candidates.Count - 1 : 0)
            : (index + (backward ? -1 : 1) + candidates.Count) % candidates.Count;

        var target = candidates[next];
        Focus(target);
        return target;
    }
    #endregion

    #region 辅助
    private void Attach(UiElement element)
    {
        element.Context = this;
        foreach (var child in element.Children) Attach(child);
    }

    /// <summary>深度优先收集可聚焦元素：可见、可用且允许聚焦</summary>
    private static void CollectFocusable(UiElement element, List<UiElement> list)
    {
        if (!element.IsLayoutVisible) return;

        // 容器自身若可聚焦排在子元素之前，与常见桌面框架的 Tab 次序一致
        if (element is Controls.Control { Focusable: true, IsEnabled: true }) list.Add(element);

        foreach (var child in element.Children) CollectFocusable(child, list);
    }
    #endregion
}

