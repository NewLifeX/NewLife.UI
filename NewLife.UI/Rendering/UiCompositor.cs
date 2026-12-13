using NewLife.Imaging;
using NewLife.Imaging.Drawing;
using NewLife.Imaging.Rendering;
using NewLife.UI.Controls;

namespace NewLife.UI.Rendering;

/// <summary>界面合成器，把界面树按主题翻译成 NewLife.Imaging 渲染画布的绘制调用。
/// 界面坐标使用逻辑像素，合成器按设备缩放换算后写入目标帧</summary>
public sealed class UiCompositor
{
    private readonly RenderCanvas _canvas;
    private readonly UiTheme _theme;
    private readonly Single _scaling;

    /// <summary>实例化合成器</summary>
    /// <param name="frame">目标图像帧</param>
    /// <param name="theme">绘制主题</param>
    /// <param name="scaling">设备缩放比例，1.0 表示 96 DPI</param>
    public UiCompositor(ImageFrame frame, UiTheme theme, Single scaling)
    {
        if (frame == null) throw new ArgumentNullException(nameof(frame));
        if (theme == null) throw new ArgumentNullException(nameof(theme));

        _canvas = new RenderCanvas(frame);
        _theme = theme;
        _scaling = scaling <= 0 ? 1 : scaling;
    }

    /// <summary>绘制整棵界面树</summary>
    /// <param name="root">根元素</param>
    public void Draw(UiElement root)
    {
        _canvas.Clear(_theme.Background);
        DrawElement(root, 0, 0);
    }

    /// <summary>按元素树递归绘制，父元素先画、子元素后画</summary>
    /// <param name="element">当前元素</param>
    /// <param name="offsetX">父级累计偏移，逻辑像素</param>
    /// <param name="offsetY">父级累计偏移，逻辑像素</param>
    private void DrawElement(UiElement element, Double offsetX, Double offsetY)
    {
        if (!element.IsRenderVisible) return;

        var x = offsetX + element.Bounds.X;
        var y = offsetY + element.Bounds.Y;

        switch (element)
        {
            case Label label:
                DrawLabel(label, x, y);
                break;
            case Button button:
                DrawButton(button, x, y);
                break;
            case TextBox textBox:
                DrawTextBox(textBox, x, y);
                break;
            case ListBoxItem item:
                DrawListItem(item, x, y);
                break;
            case ListBox listBox:
                DrawSurface(x, y, listBox.Bounds.Width, listBox.Bounds.Height, _theme.Surface);
                break;
            case Panel:
                // 面板默认透明，只做子元素容器；需要背景时通过样式或主题扩展
                break;
        }

        foreach (var child in element.Children) DrawElement(child, x, y);
    }

    private void DrawLabel(Label label, Double x, Double y)
    {
        var paint = new RenderPaint { Color = ImageColor.FromRgb(0x1F, 0x1F, 0x1F) };
        DrawText(label.Text, x, y + (label.Bounds.Height - label.FontSize) / 2, label.FontSize, paint);
    }

    private void DrawButton(Button button, Double x, Double y)
    {
        DrawSurface(x, y, button.Bounds.Width, button.Bounds.Height, _theme.Accent);

        var paint = new RenderPaint { Color = _theme.AccentForeground };
        var textWidth = EstimateWidth(button.Content, 14);
        DrawText(button.Content, x + (button.Bounds.Width - textWidth) / 2, y + (button.Bounds.Height - 14) / 2, 14, paint);
    }

    private void DrawTextBox(TextBox textBox, Double x, Double y)
    {
        DrawSurface(x, y, textBox.Bounds.Width, textBox.Bounds.Height, _theme.Surface);

        var paint = new RenderPaint { Color = _theme.Foreground };
        DrawText(textBox.Text, x + 8, y + textBox.Bounds.Height - 10, 14, paint);
    }

    private void DrawListItem(ListBoxItem item, Double x, Double y)
    {
        if (item.IsSelected) DrawSurface(x, y, item.Bounds.Width, item.Bounds.Height, _theme.Accent);

        // 项高 28、字号 14 时上下各留 7 像素，与默认行高对齐
        var paint = new RenderPaint { Color = item.IsSelected ? _theme.AccentForeground : _theme.Foreground };
        DrawText(item.Text, x + 8, y + (item.Bounds.Height - 14) / 2, 14, paint);
    }

    private void DrawSurface(Double x, Double y, Double width, Double height, ImageColor color)
    {
        var paint = new RenderPaint { Color = color };
        _canvas.FillRect(
            (Single)(x * _scaling),
            (Single)(y * _scaling),
            (Single)(width * _scaling),
            (Single)(height * _scaling),
            paint);
    }

    private void DrawText(String? text, Double x, Double y, Double fontSize, RenderPaint paint)
    {
        if (text.IsNullOrEmpty() || _theme.Fonts == null) return;

        var layout = RenderTextLayout.Create(text, _theme.Fonts, Single.MaxValue, RenderTextAlignment.Left);
        _canvas.DrawTextLayout(layout, (Single)(x * _scaling), (Single)(y * _scaling), paint);
    }

    /// <summary>按字符宽度估算文本宽度，用于居中与裁剪；真实字距由字体排版决定</summary>
    /// <param name="text">文本</param>
    /// <param name="fontSize">字号</param>
    /// <returns>估算宽度，逻辑像素</returns>
    private static Double EstimateWidth(String? text, Double fontSize)
    {
        if (text.IsNullOrEmpty()) return 0;

        var width = 0d;
        foreach (var c in text) width += c > 0x2E80 ? fontSize : fontSize * 0.55;
        return width;
    }
}
