using NewLife.Imaging.Drawing;
using NewLife.UI.Layout;

namespace NewLife.UI.Controls;

/// <summary>可参与布局与绘制的控件基类。布局沿用 Measure/Arrange 两阶段，样式驱动属性</summary>
public abstract class Control : UiElement
{
    #region 属性
    /// <summary>外边距</summary>
    public UiThickness Margin { get; set; }

    /// <summary>内边距</summary>
    public UiThickness Padding { get; set; }

    /// <summary>主轴拉伸权重；大于 0 时按权重瓜分主轴剩余空间</summary>
    public Double Grow { get; set; }

    /// <summary>固定宽度，逻辑像素；大于 0 时按此宽度参与布局（图标、头像等定尺寸块）</summary>
    public Double Width { get; set; }

    /// <summary>固定高度，逻辑像素；大于 0 时按此高度参与布局</summary>
    public Double Height { get; set; }

    /// <summary>停靠位置；配合 <see cref="DockPanel"/> 使用，默认不参与停靠</summary>
    public UiDock Dock { get; set; }

    /// <summary>布局范围，由父容器在 Arrange 阶段写入</summary>
    public UiRect LayoutSlot { get; internal set; }

    /// <summary>是否参与 Tab 焦点导航；面板、标签等非交互控件默认不参与</summary>
    public Boolean Focusable { get; set; }

    /// <summary>背景色；为空表示透明，由父容器底色透出</summary>
    public ImageColor? Background { get; set; }

    /// <summary>背景圆角半径，单位逻辑像素；小于 1 时为直角</summary>
    public Double CornerRadius { get; set; }

    /// <summary>边框颜色；为空表示不画边框</summary>
    public ImageColor? BorderBrush { get; set; }

    /// <summary>边框线宽，单位逻辑像素；为 0 或 <see cref="BorderBrush"/> 为空时不画</summary>
    public Double BorderThickness { get; set; }

    /// <summary>是否可用；不可用时命中测试跳过它，绘制按禁用态处理</summary>
    public virtual Boolean IsEnabled { get; set; } = true;

    /// <summary>文本颜色；为空时跟随主题</summary>
    public ImageColor? Foreground { get; set; }

    /// <summary>字重，400 常规、600 半粗；大于等于 600 时使用主题的粗体字面</summary>
    public Int32 FontWeight { get; set; } = 400;

    /// <summary>是否使用粗体字面</summary>
    public Boolean IsBold => FontWeight >= 600;

    /// <summary>控件可视状态变化事件，供样式表重放伪状态规则</summary>
    public event EventHandler? StateChanged;

    /// <summary>阴影颜色；为空表示不绘制阴影</summary>
    public ImageColor? ShadowColor { get; set; }

    /// <summary>阴影模糊半径，单位逻辑像素；0 表示硬边阴影</summary>
    public Double ShadowBlur { get; set; } = 8;

    /// <summary>阴影纵向偏移，单位逻辑像素</summary>
    public Double ShadowOffsetY { get; set; } = 2;
    /// <summary>通知样式表控件状态已变化</summary>
    protected void OnStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);
    #endregion

    #region 布局
    /// <summary>测量自身与子树所需尺寸</summary>
    /// <param name="available">父容器给出的可用尺寸</param>
    /// <returns>期望尺寸</returns>
    public UiSize Measure(UiSize available)
    {
        if (!IsLayoutVisible)
        {
            DesiredSize = UiSize.Zero;
            ClearInvalidation(UiInvalidation.Measure | UiInvalidation.Arrange);
            return DesiredSize;
        }

        var inner = new UiSize(
            Math.Max(0, available.Width - Margin.Horizontal - Padding.Horizontal),
            Math.Max(0, available.Height - Margin.Vertical - Padding.Vertical));
        var content = MeasureCore(inner);
        // 固定尺寸必须把内外边距算进去，否则 Width=176 + Margin=12 的侧栏只排到 176，
        // 右侧 12px 被内容区盖住；Margin 为 0 时行为与之前完全一致
        DesiredSize = new UiSize(
            Width > 0 ? Width + Margin.Horizontal : content.Width + Margin.Horizontal + Padding.Horizontal,
            Height > 0 ? Height + Margin.Vertical : content.Height + Margin.Vertical + Padding.Vertical);
        ClearInvalidation(UiInvalidation.Measure);
        return DesiredSize;
    }

    /// <summary>排布自身与子树，写入最终位置与尺寸</summary>
    /// <param name="finalRect">父容器给定的最终矩形</param>
    public void Arrange(UiRect finalRect)
    {
        LayoutSlot = finalRect;
        if (!IsLayoutVisible)
        {
            Bounds = UiRect.Empty;
            ClearInvalidation(UiInvalidation.Arrange);
            return;
        }

        Bounds = new UiRect(
            finalRect.X + Margin.Left,
            finalRect.Y + Margin.Top,
            Math.Max(0, finalRect.Width - Margin.Horizontal),
            Math.Max(0, finalRect.Height - Margin.Vertical));
        ArrangeCore(new UiRect(
            Bounds.X + Padding.Left,
            Bounds.Y + Padding.Top,
            Math.Max(0, Bounds.Width - Padding.Horizontal),
            Math.Max(0, Bounds.Height - Padding.Vertical)));
        ClearInvalidation(UiInvalidation.Arrange | UiInvalidation.Render);
    }

    /// <summary>测量内容，子类覆写；默认按子元素外扩</summary>
    /// <param name="available">去掉边距后的可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected virtual UiSize MeasureCore(UiSize available)
    {
        var width = 0d;
        var height = 0d;
        foreach (var child in Children)
        {
            if (child is not Control control) continue;
            var size = control.Measure(available);
            width = Math.Max(width, size.Width);
            height = Math.Max(height, size.Height);
        }
        return new UiSize(width, height);
    }

    /// <summary>排布内容，子类覆写；默认把全部子元素铺满</summary>
    /// <param name="rect">去掉边距与内边距后的矩形，窗口绝对坐标</param>
    protected virtual void ArrangeCore(UiRect rect)
    {
        // Bounds 存的是相对父级的坐标，而 rect 是窗口绝对坐标；
        // 让子元素落在与自己相同的坐标系里，就把 rect 平移掉本元素的绝对原点
        var slot = new UiRect(rect.X - LayoutSlot.X, rect.Y - LayoutSlot.Y, rect.Width, rect.Height);
        foreach (var child in Children)
        {
            if (child is Control control) control.Arrange(slot);
        }
    }
    #endregion
}
