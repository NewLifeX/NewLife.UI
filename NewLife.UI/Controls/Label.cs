using NewLife.Imaging.Drawing;

namespace NewLife.UI.Controls;

/// <summary>文字标签，可选自绘背景与圆角，便于做标题条、状态徽章与提示块</summary>
public class Label : Control
{
    /// <summary>显示文本</summary>
    public String Text { get; set; } = "";

    /// <summary>背景色；为空表示透明，露出父级底色</summary>
    public ImageColor? Background { get; set; }

    /// <summary>文字颜色；为空时跟随主题的前景色</summary>
    public ImageColor? Foreground { get; set; }

    /// <summary>背景圆角半径，单位逻辑像素</summary>
    public Double CornerRadius { get; set; } = 4;

    /// <summary>左侧分隔线颜色，用于侧栏右缘等 1px 装饰线；为空不画</summary>
    public ImageColor? BorderRightBrush { get; set; }

    /// <summary>底部水平分隔线颜色，用于标题栏底边等 1px 装饰线；为空不画</summary>
    public ImageColor? BorderBottomBrush { get; set; }

    /// <summary>顶部水平分隔线颜色，用于状态栏顶边等 1px 装饰线；为空不画</summary>
    public ImageColor? BorderTopBrush { get; set; }

    /// <summary>按文本长度估算内容宽度，高度取字号；开启换行后按可用宽度分行累加高度</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var size = FontSize <= 0 ? 14 : FontSize;
        // 汉字按一个字宽、拉丁字符按半个字宽估算，真实度量在接入字体后由 Imaging 文本排版提供
        var width = 0d;
        foreach (var c in Text) width += c > 0x2E80 ? size : size * 0.5;

        // 粗体字面（600）的 CJK 字形实测比常规字面宽约 8%，按 4% 预留会把"统一样例"末字裁掉
        if (IsBold) width *= 1.08;

        // 自绘背景时补上左右留白，避免文字贴着边框
        if (Background != null) width += Padding.Horizontal > 0 ? Padding.Horizontal : size;

        if (Wrap && available.Width > 0 && width > available.Width)
        {
            var lines = CountWrappedLines(Math.Max(1, available.Width - Padding.Horizontal), size);
            return new Layout.UiSize(available.Width, size * LineHeight * lines);
        }

        // 可用宽度为正才做上限裁剪：宿主测量时给的无限宽（PositiveInfinity）不能让 Math.Min 把宽度压成 0
        return new Layout.UiSize(available.Width > 0 ? Math.Min(width, available.Width) : width, size * LineHeight);
    }

    /// <summary>按字符宽度逐字断行，返回行高为字号倍数的行数</summary>
    /// <param name="limit">每行可用宽度，逻辑像素</param>
    /// <param name="fontSize">字号</param>
    /// <returns>行数，至少为 1</returns>
    public Int32 CountWrappedLines(Double limit, Double fontSize)
    {
        if (Text.IsNullOrEmpty() || limit <= 0) return 1;

        var lines = 1;
        var current = 0d;
        foreach (var c in Text)
        {
            // 显式换行符直接换行，不再累加宽度
            if (c == '\n')
            {
                lines++;
                current = 0;
                continue;
            }

            var charWidth = c > 0x2E80 ? fontSize : fontSize * 0.5;
            if (current > 0 && current + charWidth > limit)
            {
                lines++;
                current = charWidth;
            }
            else
            {
                current += charWidth;
            }
        }
        return lines;
    }

    /// <summary>是否允许多行换行；关闭时按单行截断显示</summary>
    public Boolean Wrap { get; set; }

    /// <summary>行高倍数，用于换行后的高度估算与基线对齐</summary>
    public Double LineHeight { get; set; } = 1.25;

    /// <summary>字号，单位逻辑像素</summary>
    public Double FontSize { get; set; } = 14;
}
