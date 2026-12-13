namespace NewLife.UI.Controls;

/// <summary>单行文本输入框</summary>
public class TextBox : InteractiveControl
{
    /// <summary>当前文本</summary>
    public String Text { get; set; } = "";

    /// <summary>占位提示</summary>
    public String Placeholder { get; set; } = "";

    /// <summary>最小宽度，单位逻辑像素</summary>
    public Double MinWidth { get; set; } = 120;

    /// <summary>高度固定为单行控件高度</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var width = Math.Max(MinWidth, 0);
        return new Layout.UiSize(Double.IsFinite(available.Width) ? Math.Min(width, available.Width) : width, 32);
    }
}
