namespace NewLife.UI.Controls;

/// <summary>文字标签</summary>
public class Label : Control
{
    /// <summary>显示文本</summary>
    public String Text { get; set; } = "";

    /// <summary>按文本长度估算内容宽度，高度取字号</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var size = FontSize <= 0 ? 14 : FontSize;
        // 汉字按一个字宽、拉丁字符按半个字宽估算，真实度量在接入字体后由 Imaging 文本排版提供
        var width = 0d;
        foreach (var c in Text) width += c > 0x2E80 ? size : size * 0.5;
        return new Layout.UiSize(Math.Min(width, available.Width), size * 1.4);
    }

    /// <summary>字号，单位逻辑像素</summary>
    public Double FontSize { get; set; } = 14;
}
