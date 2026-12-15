using NewLife.UI.Layout;

namespace NewLife.UI;

/// <summary>界面元素，界面树的最小节点：父节点、子节点集合、可见性、尺寸与失效标记</summary>
public abstract class UiElement
{
    #region 属性
    /// <summary>父元素</summary>
    public UiElement? Parent { get; internal set; }

    /// <summary>子元素集合</summary>
    public UiElementCollection Children { get; }

    /// <summary>名称，供样式选择器、自动化与调试使用</summary>
    public String? Name { get; set; }

    /// <summary>样式类名集合，供选择器匹配</summary>
    public IList<String> Classes { get; } = [];

    /// <summary>可视性</summary>
    public virtual UiVisibility Visibility
    {
        get => _visibility;
        set
        {
            if (_visibility == value) return;
            _visibility = value;
            Invalidate(UiInvalidation.Measure);
        }
    }
    private UiVisibility _visibility;

    /// <summary>不透明度，0 到 1</summary>
    public Double Opacity { get; set; } = 1;

    /// <summary>期望尺寸；无穷大表示按内容自适应</summary>
    public UiSize DesiredSize { get; protected set; }

    /// <summary>相对父元素的最终位置与尺寸</summary>
    public UiRect Bounds { get; internal set; }

    /// <summary>当前待处理失效标记</summary>
    public UiInvalidation Invalidation { get; private set; }

    /// <summary>是否在布局中占位；折叠元素不占位</summary>
    public Boolean IsLayoutVisible => _visibility != UiVisibility.Collapsed;

    /// <summary>是否参与绘制；隐藏与折叠都不绘制</summary>
    public Boolean IsRenderVisible => _visibility == UiVisibility.Visible && Opacity > 0;

    /// <summary>根元素在失效时被动通知的上下文，由宿主在挂接时设置</summary>
    public IUiContext? Context { get; internal set; }

    /// <summary>无障碍语义（名称、角色与说明），供辅助技术与自动化使用</summary>
    public Accessibility.UiAccessibilitySemantics Accessibility { get; }
    #endregion

    #region 构造
    /// <summary>实例化界面元素</summary>
    protected UiElement()
    {
        Children = new UiElementCollection(this);
        Accessibility = new(this);
    }
    #endregion

    #region 方法
    /// <summary>标记失效，并把失效标记向父元素传播，直到根元素通知宿主安排重绘</summary>
    /// <param name="flags">失效类型</param>
    public void Invalidate(UiInvalidation flags)
    {
        if (flags == UiInvalidation.None) return;

        Invalidation |= flags;
        if (Parent == null)
            Context?.RequestInvalidate(this, flags);
        else
            Parent.Invalidate(flags);
    }

    /// <summary>清除失效标记，由布局与渲染阶段在完成后调用</summary>
    /// <param name="flags">本次已处理的失效类型</param>
    internal void ClearInvalidation(UiInvalidation flags) => Invalidation &= ~flags;

    /// <summary>判断是否命中该元素；默认按包围盒判断，子类可覆写为精确路径</summary>
    /// <param name="x">相对父元素的横坐标</param>
    /// <param name="y">相对父元素的纵坐标</param>
    /// <returns>命中时为真</returns>
    public virtual Boolean HitTest(Double x, Double y) => IsRenderVisible && Bounds.Contains(x, y);
    /// <summary>绝对位置与尺寸：把父链上的 Bounds 逐层累加，得到元素在窗口中的矩形</summary>
    public Layout.UiRect GetBoundsInWindow()
    {
        var left = 0d;
        var top = 0d;
        for (var current = this; current != null; current = current.Parent)
        {
            left += current.Bounds.X;
            top += current.Bounds.Y;
        }
        return new Layout.UiRect(left, top, Bounds.Width, Bounds.Height);
    }

    /// <summary>绝对命中测试：坐标相对窗口根，按累加后的矩形判断</summary>
    /// <param name="x">窗口逻辑像素横坐标</param>
    /// <param name="y">窗口逻辑像素纵坐标</param>
    /// <returns>落在该元素区域内为真</returns>
    public Boolean HitTestAbsolute(Double x, Double y)
    {
        if (!IsRenderVisible) return false;

        var rect = GetBoundsInWindow();
        return !rect.IsEmpty && rect.Contains(x, y);
    }

    #endregion
}
