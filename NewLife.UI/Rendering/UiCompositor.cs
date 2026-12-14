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
    public void Draw(UiElement root) => Draw(root, Layout.UiRect.Empty);

    /// <summary>绘制整棵界面树，只重绘与脏区相交的部分</summary>
    /// <param name="root">根元素</param>
    /// <param name="dirty">脏区，窗口逻辑像素；为空表示整窗重绘</param>
    public void Draw(UiElement root, Layout.UiRect dirty)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));

        if (dirty.IsEmpty)
        {
            _canvas.Clear(_theme.Background);
            DrawElement(root, 0, 0);
            return;
        }

        var clip = ToDevice(dirty);
        _canvas.Save();
        try
        {
            // 脏区裁剪同时把填充、文字与子元素都限制在范围内，区外像素保持上一帧内容
            _canvas.ClipRect(clip);
            _canvas.FillRect(clip, new RenderPaint { Color = _theme.Background });
            DrawElement(root, 0, 0);
        }
        finally
        {
            _canvas.Restore();
        }
    }

    private ImageRectF ToDevice(Layout.UiRect rect) => new(
        (Single)(rect.X * _scaling),
        (Single)(rect.Y * _scaling),
        (Single)(rect.Width * _scaling),
        (Single)(rect.Height * _scaling));

    /// <summary>按元素树递归绘制，父元素先画、子元素后画</summary>
    /// <param name="element">当前元素</param>
    /// <param name="offsetX">父级累计偏移，逻辑像素</param>
    /// <param name="offsetY">父级累计偏移，逻辑像素</param>
    private void DrawElement(UiElement element, Double offsetX, Double offsetY)
    {
        if (!element.IsRenderVisible) return;

        var x = offsetX + element.Bounds.X;
        var y = offsetY + element.Bounds.Y;

        // 折叠元素（Visibility=Collapsed）不占位也不绘制，但默认 Visibility=Visible 之外还有 Hidden：
        // 这里只跳过完全不可见的子树，避免把空格子当黑块画出来
        if (element.Bounds.Width <= 0 || element.Bounds.Height <= 0) return;

        // 元素级不透明度沿子树累积，最终写进每条绘制指令的 RenderPaint
        var saved = _opacity;
        _opacity = saved * Math.Clamp(element.Opacity, 0, 1);
        try
        {
            DrawSelf(element, x, y);
            foreach (var child in element.Children) DrawElement(child, x, y);
        }
        finally
        {
            _opacity = saved;
        }
    }

    private Double _opacity = 1;

    /// <summary>按当前累计不透明度构造画笔</summary>
    private RenderPaint CreatePaint(ImageColor color) => new() { Color = color, Opacity = (Single)Math.Clamp(_opacity, 0, 1) };

    /// <summary>绘制元素自身（不含子元素）</summary>
    private void DrawSelf(UiElement element, Double x, Double y)
    {
        // 通用装饰层：任何控件都可以声明背景、圆角与边框，具体控件只在需要时叠加自绘内容
        if (element is Control control)
        {
            if (control.ShadowColor != null) DrawShadow(control, x, y);
            if (control.Background != null || control.BorderBrush != null) DrawDecoration(control, x, y);
        }
        else
        {
            // 根元素不是控件时也必须铺满整窗：后台像素初值为 0（全黑），
            // 空白处会直接露出黑底，看起来就像界面画错了
            DrawSurface(x, y, element.Bounds.Width, element.Bounds.Height, _theme.Background);
        }

        // 列表默认铺白底；显式设置背景或边框时交给通用装饰层
        if (element is ListBox lb && lb.Background == null && lb.BorderBrush == null)
            DrawSurface(x, y, lb.Bounds.Width, lb.Bounds.Height, _theme.Surface);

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
            case Dialog dialog:
                DrawDialog(dialog, x, y);
                break;
            case Panel:
                // 面板默认透明，只做子元素容器；需要背景时通过样式或主题扩展
                break;
        }
    }

    /// <summary>绘制控件阴影：以逐层扩边的半透明圆角层近似模糊，成本随模糊半径线性增长</summary>
    /// <param name="control">目标控件</param>
    /// <param name="x">左上角横坐标</param>
    /// <param name="y">左上角纵坐标</param>
    private void DrawShadow(Control control, Double x, Double y)
    {
        var color = control.ShadowColor!.Value;
        var blur = Math.Max(0, control.ShadowBlur);
        var layers = blur < 1 ? 1 : (Int32)Math.Min(8, Math.Ceiling(blur));
        for (var i = layers; i >= 1; i--)
        {
            var spread = blur * i / layers;
            var alpha = (Byte)Math.Clamp(color.A * (1.0 - (Double)i / (layers + 1)) / 2, 1, 255);
            var paint = CreatePaint(ImageColor.FromArgb(alpha, color.R, color.G, color.B));
            _canvas.FillOval(
                (Single)((x + control.Bounds.Width / 2) * _scaling),
                (Single)((y + control.Bounds.Height / 2 + control.ShadowOffsetY) * _scaling),
                (Single)((control.Bounds.Width / 2 + spread) * _scaling),
                (Single)((control.Bounds.Height / 2 + spread) * _scaling),
                paint);
        }
    }

    /// <summary>绘制控件声明的背景、圆角与边框；未声明的部分保持透明</summary>
    /// <param name="control">目标控件</param>
    /// <param name="x">左上角横坐标，窗口逻辑像素</param>
    /// <param name="y">左上角纵坐标，窗口逻辑像素</param>
    private void DrawDecoration(Control control, Double x, Double y)
    {
        var width = control.Bounds.Width;
        var height = control.Bounds.Height;
        if (control.Background != null) DrawRoundedSurface(x, y, width, height, control.CornerRadius, control.Background.Value);

        if (control.BorderBrush != null && control.BorderThickness > 0)
        {
            // 边框按矩形逐边描线，线宽取 BorderThickness；直接 DrawRect 会用画笔默认样式只填不描
            var t = Math.Max(1, control.BorderThickness);
            var right = x + width - t;
            var bottom = y + height - t;
            DrawSurface(x, y, width, t, control.BorderBrush.Value);
            DrawSurface(x, bottom, width, t, control.BorderBrush.Value);
            DrawSurface(x, y + t, t, Math.Max(0, height - t * 2), control.BorderBrush.Value);
            DrawSurface(right, y + t, t, Math.Max(0, height - t * 2), control.BorderBrush.Value);
        }
    }

    /// <summary>绘制列表背景；横向列表与纵向列表使用同一底色</summary>
    private void DrawListBox(ListBox listBox, Double x, Double y)
    {
        DrawSurface(x, y, listBox.Bounds.Width, listBox.Bounds.Height, _theme.Surface);
    }

    /// <summary>绘制标签：先铺背景再写字</summary>
    private void DrawLabel(Label label, Double x, Double y)
    {
        // 背景与圆角是标签自带的视觉属性，先铺底再写字
        if (label.Background != null) DrawRoundedSurface(x, y, label.Bounds.Width, label.Bounds.Height, label.CornerRadius, label.Background.Value);

        var paint = CreatePaint(label.Foreground ?? _theme.Foreground);
        var fontSize = _theme.ScaleFont(label.FontSize);
        DrawText(label.Text, x, y + (label.Bounds.Height - fontSize) / 2, fontSize, paint);
    }

    private void DrawButton(Button button, Double x, Double y)
    {
        var (background, foreground) = ResolveButtonColors(button);
        DrawRoundedSurface(x, y, button.Bounds.Width, button.Bounds.Height, button.CornerRadius, background);

        var paint = CreatePaint(foreground);
        var fontSize = _theme.ScaleFont(button.FontSize);
        var textWidth = EstimateWidth(button.Content, fontSize);
        DrawText(button.Content, x + (button.Bounds.Width - textWidth) / 2, y + (button.Bounds.Height - fontSize) / 2, fontSize, paint);
    }

    /// <summary>按可视状态挑按钮配色：禁用优先，其次按下、悬停，最后回到常规</summary>
    /// <param name="button">按钮</param>
    /// <returns>背景色与文字色</returns>
    private (ImageColor Background, ImageColor Foreground) ResolveButtonColors(Button button)
    {
        var accent = button.Accent ?? _theme.Accent;
        var onAccent = button.AccentForeground ?? _theme.AccentForeground;
        if (!button.IsEnabled) return (_theme.Border, _theme.MutedForeground);
        if (button.IsPressed) return (Darken(accent, 0.2), onAccent);
        if (button.IsPointerOver) return (Darken(accent, 0.1), onAccent);
        return (accent, onAccent);
    }

    private void DrawTextBox(TextBox textBox, Double x, Double y)
    {
        var bounds = textBox.Bounds;
        DrawRoundedSurface(x, y, bounds.Width, bounds.Height, textBox.CornerRadius, _theme.Surface);

        var borderColor = textBox.IsFocused ? _theme.Accent : _theme.Border;
        // 文本框边框同样不能用 DrawRect（默认画笔是填充式），改为四条细边描线
        var t = 1d;
        DrawSurface(x, y, bounds.Width, t, borderColor);
        DrawSurface(x, y + bounds.Height - t, bounds.Width, t, borderColor);
        DrawSurface(x, y + t, t, Math.Max(0, bounds.Height - t * 2), borderColor);
        DrawSurface(x + bounds.Width - t, y + t, t, Math.Max(0, bounds.Height - t * 2), borderColor);

        var text = textBox.Text;
        var textSize = _theme.ScaleFont(textBox.FontSize);
        if (text.IsNullOrEmpty() && !textBox.Placeholder.IsNullOrEmpty())
        {
            DrawText(textBox.Placeholder, x + textBox.InnerPadding, y + (bounds.Height - textSize) / 2, textSize,
                CreatePaint(_theme.MutedForeground));
        }
        else
        {
            var offsetX = x + textBox.InnerPadding - textBox.ScrollOffset;
            if (textBox.SelectionLength > 0)
            {
                var start = Math.Min(textBox.CaretIndex, textBox.SelectionStart);
                var end = Math.Max(textBox.CaretIndex, textBox.SelectionStart);
                var left = textBox.MeasureRangeWidth(0, start);
                var width = textBox.MeasureRangeWidth(start, end);
                DrawSurface(offsetX + left, y + 6, width, bounds.Height - 12, _theme.Accent);
            }

            DrawText(text, offsetX, y + (bounds.Height - textSize) / 2, textSize,
                CreatePaint(_theme.Foreground));

            if (textBox.IsFocused)
            {
                var caretX = offsetX + textBox.MeasureRangeWidth(0, Math.Min(textBox.CaretIndex, text.Length));
                DrawSurface(caretX, y + 6, 1, bounds.Height - 12, _theme.Foreground);
            }
        }
    }

    private void DrawListItem(ListBoxItem item, Double x, Double y)
    {
        if (item.IsSelected) DrawSurface(x, y, item.Bounds.Width, item.Bounds.Height, _theme.Accent);
        else if (item.IsPointerOver) DrawSurface(x, y, item.Bounds.Width, item.Bounds.Height, _theme.Hover);

        var paint = CreatePaint(item.IsSelected ? _theme.AccentForeground : _theme.Foreground);
        var itemSize = _theme.ScaleFont(item.FontSize);
        DrawText(item.Text, x + item.LeftPadding, y + (item.Bounds.Height - itemSize) / 2, itemSize, paint);
    }

    /// <summary>绘制对话框：外框、标题栏与标题文字，内容由子元素自行绘制</summary>    /// <param name="dialog">对话框</param>
    /// <param name="x">左上角横坐标</param>
    /// <param name="y">左上角纵坐标</param>
    private void DrawDialog(Dialog dialog, Double x, Double y)
    {
        var width = dialog.Bounds.Width;
        var height = dialog.Bounds.Height;
        DrawRoundedSurface(x, y, width, height, Math.Max(dialog.CornerRadius, 6), _theme.Surface);

        var titleBackground = dialog.TitleBackground ?? _theme.Accent;
        DrawSurface(x, y, width, dialog.TitleHeight, titleBackground);

        var paint = CreatePaint(dialog.TitleForeground ?? _theme.AccentForeground);
        DrawText(dialog.Title, x + 16, y + (dialog.TitleHeight - 16) / 2, 16, paint);
    }

    private void DrawSurface(Double x, Double y, Double width, Double height, ImageColor color)
    {
        if (width <= 0 || height <= 0) return;

        var paint = CreatePaint(color);
        _canvas.FillRect(
            (Single)(x * _scaling),
            (Single)(y * _scaling),
            (Single)(width * _scaling),
            (Single)(height * _scaling),
            paint);

        // 调试开关：设置 NLUI_DEBUG_RECTS=1 时给每次画面填充描一圈品红，用于定位覆盖顺序问题
        if (_debugRects)
        {
            var debug = new RenderPaint { Color = ImageColor.FromRgb(0xFF, 0x00, 0xFF), Opacity = 0.35f };
            _canvas.DrawRect((Single)(x * _scaling), (Single)(y * _scaling), (Single)(width * _scaling), (Single)(height * _scaling), debug);
        }
    }

    private static readonly Boolean _debugRects = Environment.GetEnvironmentVariable("NLUI_DEBUG_RECTS") == "1";

    /// <summary>绘制圆角矩形面；半径小于 1 时退化为直角矩形，省掉四处圆弧的绘制</summary>
    private void DrawRoundedSurface(Double x, Double y, Double width, Double height, Double radius, ImageColor color)
    {
        // 圆角超出一半高宽时限制到一半，否则中间的十字矩形宽度为负，整块面会被画成空白
        if (radius > 0) radius = Math.Min(radius, Math.Min(width, height) / 2);
        if (color.A == 0) return;
        if (radius < 1 || width <= radius * 2 || height <= radius * 2)
        {
            DrawSurface(x, y, width, height, color);
            return;
        }

        var r = radius;

        // 先用整块矩形打底，圆角只影响四个角的外形：
        // 之前只拼中间十字，半径较大时十字宽度被压成负数，整块面就成了空白
        DrawSurface(x, y, width, height, color);

        var paint = CreatePaint(color);
        var d = (Single)((r - 0.5) * _scaling * 2);
        var radiusX = d / 2;
        _canvas.FillOval((Single)((x + r) * _scaling), (Single)((y + r) * _scaling), radiusX, radiusX, paint);
        _canvas.FillOval((Single)((x + width - r) * _scaling), (Single)((y + r) * _scaling), radiusX, radiusX, paint);
        _canvas.FillOval((Single)((x + r) * _scaling), (Single)((y + height - r) * _scaling), radiusX, radiusX, paint);
        _canvas.FillOval((Single)((x + width - r) * _scaling), (Single)((y + height - r) * _scaling), radiusX, radiusX, paint);
    }

    /// <summary>按比例压暗颜色，用于悬停态等细微反馈</summary>
    private static ImageColor Darken(ImageColor color, Double ratio)
    {
        var scale = 1 - Math.Clamp(ratio, 0, 1);
        return ImageColor.FromRgb(
            (Byte)(color.R * scale),
            (Byte)(color.G * scale),
            (Byte)(color.B * scale));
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
