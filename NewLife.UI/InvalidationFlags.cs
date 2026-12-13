namespace NewLife.UI;

/// <summary>界面元素失效标记，按位组合表示下一帧需要重新计算的范围</summary>
[Flags]
public enum UiInvalidation
{
    /// <summary>无失效</summary>
    None = 0,

    /// <summary>布局失效，需要重新测量与排布</summary>
    Measure = 1,

    /// <summary>排布失效，需要重新计算位置</summary>
    Arrange = 2,

    /// <summary>绘制失效，需要重新生成绘制指令</summary>
    Render = 4,

    /// <summary>全部失效</summary>
    All = Measure | Arrange | Render,
}

/// <summary>可视性状态</summary>
public enum UiVisibility
{
    /// <summary>可见且参与布局与绘制</summary>
    Visible,

    /// <summary>不可见，不参与布局与绘制，但仍保留在树中</summary>
    Hidden,

    /// <summary>折叠，不参与布局与绘制，且尺寸按 0 处理</summary>
    Collapsed,
}
