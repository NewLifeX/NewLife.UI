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
            if (element is DockPanel dock)
            {
                // 停靠窗格先画 Fill 内容，再画固定边条（标题栏/状态栏），让内容溢出时由边条覆盖，
                // 呈现与设计稿一致的“正文视口到状态栏上沿结束”效果
                foreach (var child in dock.Children)
                {
                    if (child is Control { Dock: UiDock.Fill }) DrawElement(child, x, y);
                }
                foreach (var child in dock.Children)
                {
                    if (child is not Control { Dock: UiDock.Fill }) DrawElement(child, x, y);
                }
                // 子元素绘制完后在面板最上层补画窗格分隔线，避免被子元素覆盖
                DrawChromeDividers(dock, x, y);
            }
            else
            {
                foreach (var child in element.Children) DrawElement(child, x, y);
            }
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
            // Label 自己声明了 Background/CornerRadius，由 DrawLabel 按 Label 的属性绘制；
            // 若这里再按 Control.Background 画一次，基类的 CornerRadius=0 会先铺一层直角底面，
            // 把 Label 的圆角盖掉。Label 的基类背景与边框也交给 DrawLabel 处理
            if (element is Label)
            {
                if (control.ShadowColor != null && control.ShadowColor.Value.A > 0) DrawShadow(control, x, y);
            }
            else
            {
                if (control.ShadowColor != null && control.ShadowColor.Value.A > 0) DrawShadow(control, x, y);
                if (control.Background != null || control.BorderBrush != null) DrawDecoration(control, x, y);
            }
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
        if (element is ListBox list) DrawItemSeparators(list, x, y);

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
        if (color.A == 0) return;
        var layers = blur < 1 ? 1 : (Int32)Math.Min(8, Math.Ceiling(blur));
        for (var i = layers; i >= 1; i--)
        {
            // 逐层外扩半像素级，避免层间出现可见的"套圈"；越靠外越透明
            var spread = blur * i / layers * 0.5;
            var alpha = (Byte)Math.Clamp(color.A * (1.0 - (Double)i / (layers + 1)) / (layers * 1.5), 1, 255);
            var paint = CreatePaint(ImageColor.FromArgb(alpha, color.R, color.G, color.B));
            var width = control.Bounds.Width + spread * 2;
            var height = control.Bounds.Height + spread * 2;
            DrawRoundedSurface(x - spread, y - spread + control.ShadowOffsetY, width, height, control.CornerRadius + spread, ImageColor.FromArgb(alpha, color.R, color.G, color.B));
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
            DrawRoundedBorder(x, y, width, height, control.CornerRadius, Math.Max(1, control.BorderThickness), control.BorderBrush.Value);
    }

    /// <summary>沿圆角矩形描边：四条细边 + 四个圆环角段，避免直角边框压在圆角背景外面</summary>
    /// <param name="x">左上角横坐标</param>
    /// <param name="y">左上角纵坐标</param>
    /// <param name="width">宽度</param>
    /// <param name="height">高度</param>
    /// <param name="radius">圆角半径</param>
    /// <param name="thickness">线宽</param>
    /// <param name="color">颜色</param>
    /// <summary>沿圆角矩形描边：外轮廓 + 反向内轮廓组成等宽环</summary>
    /// <param name="x">左上角横坐标</param>
    /// <param name="y">左上角纵坐标</param>
    /// <param name="width">宽度</param>
    /// <param name="height">高度</param>
    /// <param name="radius">圆角半径</param>
    /// <param name="thickness">线宽</param>
    /// <param name="color">颜色</param>
    private void DrawRoundedBorder(Double x, Double y, Double width, Double height, Double radius, Double thickness, ImageColor color)
    {
        if (thickness <= 0 || width <= 0 || height <= 0) return;
        if (radius > 0) radius = Math.Min(radius, Math.Min(width, height) / 2);

        // 直角退化：四条直边即可
        if (radius < 1 || width <= radius * 2 || height <= radius * 2)
        {
            var right = x + width - thickness;
            var bottom = y + height - thickness;
            DrawSurface(x, y, width, thickness, color);
            DrawSurface(x, bottom, width, thickness, color);
            DrawSurface(x, y + thickness, thickness, Math.Max(0, height - thickness * 2), color);
            DrawSurface(right, y + thickness, thickness, Math.Max(0, height - thickness * 2), color);
            return;
        }

        // 外轮廓 + 内轮廓组成等宽环，一次路径填充完成，四角与直边自动连续无接缝
        _canvas.FillPath(CreateRingPath(x, y, width, height, radius, thickness), CreatePaint(color));
    }
    /// <summary>在相邻未选中列表项之间画 1px 分隔线，选中行两侧留空</summary>
    /// <param name="list">列表</param>
    /// <param name="x">列表左上角横坐标</param>
    /// <param name="y">列表左上角纵坐标</param>
    private void DrawItemSeparators(ListBox list, Double x, Double y)
    {
        if (list.Orientation != Layout.UiOrientation.Vertical) return;

        var brush = list.SeparatorBrush;
        if (brush == null) return;

        var items = list.Children.OfType<ListBoxItem>().ToList();
        for (var i = 1; i < items.Count; i++)
        {
            var previous = items[i - 1];
            var current = items[i];
            if (previous.IsSelected || current.IsSelected) continue;

            var top = y + current.Bounds.Y;
            DrawSurface(x + previous.LeftPadding, top, Math.Max(0, list.Bounds.Width - previous.LeftPadding * 2), 1, brush.Value);
        }
    }

    /// <summary>绘制列表背景；横向列表与纵向列表使用同一底色</summary>
    private void DrawListBox(ListBox listBox, Double x, Double y)
    {
        DrawSurface(x, y, listBox.Bounds.Width, listBox.Bounds.Height, _theme.Surface);
    }

    /// <summary>绘制标签：先铺背景再写字</summary>
    /// <param name="label">标签</param>
    /// <param name="x">左上角横坐标</param>
    /// <param name="y">左上角纵坐标</param>
    private void DrawLabel(Label label, Double x, Double y)
    {
        // 背景与圆角是标签自带的视觉属性，先铺底再写字。
        // 小色块（品牌方块、头像、徽章圆点）同样按声明的圆角绘制：之前把 ≤24 的标签强制改成直角，
        // 结果图标和头像都变成方角，与设计稿的 4px 圆角和圆形头像不符
        var labelBackground = label.Background ?? ((Control)label).Background;
        if (labelBackground != null)
        {
            DrawRoundedSurface(x, y, label.Bounds.Width, label.Bounds.Height, label.CornerRadius, labelBackground.Value);
        }
        if (((Control)label).BorderBrush != null && ((Control)label).BorderThickness > 0)
        {
            DrawRoundedBorder(x, y, label.Bounds.Width, label.Bounds.Height, label.CornerRadius, ((Control)label).BorderThickness, ((Control)label).BorderBrush.Value);
        }
        // 1px 三边装饰线（标题栏底边、状态栏顶边、侧栏右缘），设计稿有而此前缺失
        var labelWidth = label.Bounds.Width;
        var labelHeight = label.Bounds.Height;
        if (label.BorderBottomBrush != null) DrawSurface(x, y + labelHeight - 1, labelWidth, 1, label.BorderBottomBrush.Value);
        if (label.BorderTopBrush != null) DrawSurface(x, y, labelWidth, 1, label.BorderTopBrush.Value);
        if (label.BorderRightBrush != null) DrawSurface(x + labelWidth - 1, y, 1, labelHeight, label.BorderRightBrush.Value);

        var paint = CreatePaint(label.Foreground ?? _theme.Foreground);
        var fontSize = _theme.ScaleFont(label.FontSize);
        var fonts = SelectFonts(label.IsBold, fontSize);

        // 单行标签按内容宽度贴左绘制；只有声明了居中（Width 固定且是徽标/胶囊）才居中。
        // 之前一律按整行宽度居中，卡片里的字段名、列表状态文字都漂到中间，与设计稿的左右贴边不符
        if (label.Wrap && label.Bounds.Width > 0 && !label.Text.IsNullOrEmpty())
            DrawWrappedText(label.Text, x, label.Bounds.Width, y, fontSize, paint, fonts);
        else if (labelBackground != null && label.Width > 0 && !label.Wrap)
            DrawTextCentered(label.Text, x, y + label.Bounds.Height / 2, label.Bounds.Width, fontSize, paint, fonts);
        else
            DrawTextAt(label.Text, x, y + label.Bounds.Height / 2, fontSize, paint, fonts);
    }

    /// <summary>绘制设计稿中的标题栏底边、状态栏顶边与侧栏右缘 1px 分隔线</summary>
    private void DrawChromeDividers(DockPanel panel, Double x, Double y)
    {
        if (panel.Dock == UiDock.None)
        {
            foreach (var child in panel.Children)
            {
                if (!child.IsRenderVisible || child is not Control control || child.Bounds.Width <= 0 || child.Bounds.Height <= 0) continue;
                var cx = x + child.Bounds.X;
                var cy = y + child.Bounds.Y;
                if (control.Dock == UiDock.Top)
                    DrawSurface(cx, cy + child.Bounds.Height - 1, child.Bounds.Width, 1, _theme.Divider);
                else if (control.Dock == UiDock.Bottom)
                    DrawSurface(cx, cy, child.Bounds.Width, 1, _theme.Divider);
            }
        }
        else if (panel.Dock == UiDock.Fill)
        {
            foreach (var child in panel.Children)
            {
                if (child is Control { Dock: UiDock.Left } && child.IsRenderVisible && child.Bounds.Width > 0 && child.Bounds.Height > 0)
                    DrawSurface(x + child.Bounds.X + child.Bounds.Width - 1, y + child.Bounds.Y, 1, child.Bounds.Height, _theme.Divider);
            }
        }
    }

    /// <summary>把长文本按标签实测宽度逐字断行，从 top 起逐行绘制；用于页头副标题这类随窗口伸缩的说明文字</summary>
    private void DrawWrappedText(String? text, Double x, Double width, Double top, Double fontSize, RenderPaint paint, RenderFontCollection? fonts)
    {
        fonts ??= SelectFonts(false, fontSize);
        if (text.IsNullOrEmpty() || width <= 0 || fonts == null) return;

        // 与浏览器一致：英文单词与数字串整体保留，汉字与全角标点可逐字换行，空格随词挂在前一个词后并允许在此处折行
        var lines = new List<String>();
        var current = new System.Text.StringBuilder();
        var currentWidth = 0d;
        var tokens = new List<String>();
        var latin = new System.Text.StringBuilder();
        void FlushLatin()
        {
            if (latin.Length > 0) { tokens.Add(latin.ToString()); latin.Clear(); }
        }
        foreach (var c in text)
        {
            if (c == '\n')
            {
                FlushLatin();
                tokens.Add("\n");
            }
            else if (c == ' ' || c == '\t')
            {
                FlushLatin();
                if (tokens.Count > 0 && tokens[^1] != "\n") tokens[^1] += c;
                else tokens.Add(c.ToString());
            }
            else if (c >= 0x2E80)
            {
                FlushLatin();
                tokens.Add(c.ToString());
            }
            else latin.Append(c);
        }
        FlushLatin();

        foreach (var token in tokens)
        {
            if (token == "\n")
            {
                lines.Add(current.ToString());
                current.Clear();
                currentWidth = 0;
                continue;
            }
            var tokenWidth = MeasureText(token, fontSize, fonts);
            if (currentLength(current) > 0 && currentWidth + tokenWidth > width)
            {
                // 折行时丢弃行尾空格
                lines.Add(current.ToString().TrimEnd());
                current.Clear();
                currentWidth = 0;
                if (token.Length == 1 && Char.IsWhiteSpace(token[0])) continue;
            }
            if (tokenWidth > width && token.Length > 1)
            {
                foreach (var c in token)
                {
                    var charWidth = MeasureText(c.ToString(), fontSize, fonts);
                    if (currentLength(current) > 0 && currentWidth + charWidth > width)
                    {
                        lines.Add(current.ToString().TrimEnd());
                        current.Clear();
                        currentWidth = 0;
                    }
                    current.Append(c);
                    currentWidth += charWidth;
                }
                continue;
            }
            current.Append(token);
            currentWidth += tokenWidth;
        }
        lines.Add(current.ToString().TrimEnd());

        var lineHeight = fontSize * 1.5;
        for (var i = 0; i < lines.Count; i++)
        {
            var layout = RenderTextLayout.Create(lines[i], fonts, Single.MaxValue, RenderTextAlignment.Left);
            var lineTop = top + i * lineHeight + (lineHeight - layout.Height) / 2;
            _canvas.DrawTextLayout(layout, (Single)(x * _scaling), (Single)(lineTop * _scaling), paint);
        }
    }

    private static Int32 currentLength(System.Text.StringBuilder builder) => builder.Length;

    /// <summary>绘制按钮：按外观档位与状态铺底、描边、写字，按下整体下移 1px，聚焦时加 2px 外描边</summary>
    /// <param name="button">按钮</param>
    /// <param name="x">左上角横坐标</param>
    /// <param name="y">左上角纵坐标</param>
    private void DrawButton(Button button, Double x, Double y)
    {
        var (background, foreground, border) = ResolveButtonColors(button);
        var top = y + (button.IsPressed ? 1 : 0);

        if (background.A > 0) DrawRoundedSurface(x, top, button.Bounds.Width, button.Bounds.Height, button.CornerRadius, background);
        if (border != null) DrawRoundedBorder(x, top, button.Bounds.Width, button.Bounds.Height, button.CornerRadius, 1, border.Value);

        // 焦点框：设计稿要求 2px 强调色外描边，画在控件外侧，不挤压文字
        if (button.Focusable && button.IsFocused)
            DrawRoundedBorder(x - 2, top - 2, button.Bounds.Width + 4, button.Bounds.Height + 4, button.CornerRadius + 2, 2, _theme.Accent);

        var paint = CreatePaint(foreground);
        var fontSize = _theme.ScaleFont(button.FontSize);
        var fonts = SelectFonts(button.IsBold, fontSize);
        DrawTextCentered(button.Content, x, top + button.Bounds.Height / 2, button.Bounds.Width, fontSize, paint, fonts);
    }

    /// <summary>按可视状态与外观档位挑按钮配色：禁用优先，其次按下、悬停，最后回到常规</summary>
    /// <param name="button">按钮</param>
    /// <returns>背景色（透明时为 A=0）、文字色与边框色（无边框为 null）</returns>
    public (ImageColor Background, ImageColor Foreground, ImageColor? Border) ResolveButtonColors(Button button)
    {
        var accent = button.Accent ?? _theme.Accent;
        var onAccent = button.AccentForeground ?? _theme.AccentForeground;
        var transparent = ImageColor.FromArgb(0, 0, 0, 0);

        if (!button.IsEnabled)
        {
            if (button.Variant == UiButtonVariant.Ghost) return (transparent, _theme.MutedForeground, null);
            if (button.Variant == UiButtonVariant.Secondary) return (_theme.Subtle, _theme.MutedForeground, _theme.Border);
            return (_theme.Border, _theme.MutedForeground, null);
        }

        switch (button.Variant)
        {
            case UiButtonVariant.Secondary:
                {
                    var background = button.IsPressed ? Darken(_theme.Hover, 0.05) : button.IsPointerOver ? _theme.Hover : _theme.Surface;
                    return (background, button.Foreground ?? _theme.Foreground, _theme.Border);
                }
            case UiButtonVariant.Ghost:
                {
                    // 文字按钮：只有悬停/按下时有底色，文字始终是强调色（可被 Foreground 覆盖）
                    var background = button.IsPressed || button.IsPointerOver ? _theme.Hover : transparent;
                    return (background, button.Foreground ?? _theme.Accent, null);
                }
            default:
                {
                    var hover = _theme.AccentHover != null && button.Accent == null ? _theme.AccentHover.Value : Darken(accent, 0.1);
                    if (button.IsPressed) return (Darken(accent, 0.2), onAccent, null);
                    if (button.IsPointerOver) return (hover, onAccent, null);
                    return (accent, onAccent, null);
                }
        }
    }

    private void DrawTextBox(TextBox textBox, Double x, Double y)
    {
        var bounds = textBox.Bounds;
        var background = textBox.Background ?? _theme.Surface;
        DrawRoundedSurface(x, y, bounds.Width, bounds.Height, textBox.CornerRadius, background);

        // 聚焦：1px 强调色边框 + 内侧 1px 半透明强调色外发光（设计稿的 focus ring）
        var borderColor = textBox.IsFocused ? _theme.Accent : textBox.BorderBrush ?? _theme.Border;
        DrawRoundedBorder(x, y, bounds.Width, bounds.Height, textBox.CornerRadius, 1, borderColor);
        if (textBox.IsFocused)
        {
            var glow = ImageColor.FromArgb(0x40, _theme.Accent.R, _theme.Accent.G, _theme.Accent.B);
            DrawRoundedBorder(x + 1, y + 1, bounds.Width - 2, bounds.Height - 2, Math.Max(0, textBox.CornerRadius - 1), 1, glow);
        }

        var text = textBox.Text;
        var textSize = _theme.ScaleFont(textBox.FontSize);
        var textY = y + bounds.Height / 2;
        if (text.IsNullOrEmpty() && !textBox.Placeholder.IsNullOrEmpty())
        {
            DrawTextAt(textBox.Placeholder, x + textBox.InnerPadding, textY, textSize, CreatePaint(_theme.MutedForeground), SelectFonts(false, textSize));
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
                DrawSurface(offsetX + left, y + 7, width, bounds.Height - 14, _theme.Accent);
            }

            DrawTextAt(text, offsetX, textY, textSize, CreatePaint(textBox.Foreground ?? _theme.Foreground), SelectFonts(false, textSize));

            if (textBox.IsFocused)
            {
                var caretX = offsetX + textBox.MeasureRangeWidth(0, Math.Min(textBox.CaretIndex, text.Length));
                DrawSurface(caretX, y + 7, 1, Math.Max(0, bounds.Height - 14), _theme.Foreground);
            }
        }
    }

    private void DrawListItem(ListBoxItem item, Double x, Double y)
    {
        var width = item.Bounds.Width;
        var height = item.Bounds.Height;
        var radius = item.CornerRadius;

        // 选中为强调色底，悬停为悬停底色；都按控件圆角，与设计稿的圆角选中行一致
        if (item.IsSelected)
        {
            // 选中行向内收缩 2px，透出列表边缘的留白，避免高亮块顶到分隔线；
            // 底色用主题强调色，标签自带的 Control.Background 不参与
            DrawRoundedSurface(x + 2, y + 1, width - 4, height - 2, radius, _theme.Accent);
        }
        else if (item.IsPointerOver && item.Background == null)
        {
            DrawRoundedSurface(x + 2, y + 1, width - 4, height - 2, radius, _theme.Hover);
        }
        else if (item.Background != null && item.Background.Value.A > 0)
        {
            DrawRoundedSurface(x, y, width, height, radius, item.Background.Value);
        }

        var foreground = item.IsSelected ? item.Foreground ?? _theme.AccentForeground : item.Foreground ?? _theme.Foreground;
        var itemSize = _theme.ScaleFont(item.FontSize);
        var fonts = SelectFonts(item.IsBold, itemSize);
        var textY = y + height / 2;
        DrawTextAt(item.Text, x + item.LeftPadding, textY, itemSize, CreatePaint(foreground), fonts);

        if (!item.Status.IsNullOrEmpty())
        {
            // 状态文字右对齐、次要色；选中态用前景色半透明，保证对比度
            var statusColor = item.IsSelected
                ? ImageColor.FromArgb(0xB0, foreground.R, foreground.G, foreground.B)
                : _theme.MutedForeground;
            var statusSize = _theme.ScaleFont(Math.Max(10, item.FontSize - 2));
            var statusFonts = SelectFonts(false, statusSize);
            var statusWidth = MeasureText(item.Status, statusSize, statusFonts);
            var right = x + width - item.LeftPadding - 2;
            DrawTextAt(item.Status, right - statusWidth, textY, statusSize, CreatePaint(statusColor), statusFonts);
        }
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
        // 半径达到一半高宽（圆形头像、胶囊徽章）时仍是合法圆角，不能退化成直角；
        // 只有半径确实小于 1 才按直角处理
        if (radius < 1)
        {
            DrawSurface(x, y, width, height, color);
            return;
        }

        // 用填充路径一次画完整圆角矩形（设备像素坐标，四角三次贝塞尔）；
        // 此前是整块矩形打底再叠四个圆，边缘会出现可见的圆块接缝
        _canvas.FillPath(CreateRoundedRectPath(x, y, width, height, radius), CreatePaint(color));
    }

    /// <summary>构造设备像素坐标的圆角矩形路径</summary>
    private ImagePath CreateRoundedRectPath(Double x, Double y, Double width, Double height, Double radius)
    {
        var k = 0.5522847498;
        var r = radius;
        var sx = (Single)(x * _scaling);
        var sy = (Single)(y * _scaling);
        var ex = (Single)((x + width) * _scaling);
        var ey = (Single)((y + height) * _scaling);
        var cs = (Single)(r * _scaling);
        var ck = (Single)(r * k * _scaling);

        var path = new ImagePath();
        path.MoveTo(sx + cs, sy);
        path.LineTo(ex - cs, sy);
        path.CubicTo(ex - cs + ck, sy, ex, sy + cs - ck, ex, sy + cs);
        path.LineTo(ex, ey - cs);
        path.CubicTo(ex, ey - cs + ck, ex - cs + ck, ey, ex - cs, ey);
        path.LineTo(sx + cs, ey);
        path.CubicTo(sx + cs - ck, ey, sx, ey - cs + ck, sx, ey - cs);
        path.LineTo(sx, sy + cs);
        path.CubicTo(sx, sy + cs - ck, sx + cs - ck, sy, sx + cs, sy);
        path.Close();
        return path;
    }

    /// <summary>构造圆角矩形描边路径：外轮廓加内轮廓。内轮廓必须反向绘制，
    /// 否则同向轮廓在非零填充下会被并成整个外框实心块</summary>
    private ImagePath CreateRingPath(Double x, Double y, Double width, Double height, Double radius, Double thickness)
    {
        var path = CreateRoundedRectPath(x, y, width, height, radius);
        var inner = Math.Max(0, radius - thickness);
        AppendRoundedRect(path, x + thickness, y + thickness, width - thickness * 2, height - thickness * 2, inner, reverse: true);
        return path;
    }

    /// <summary>追加一条圆角矩形轮廓；<paramref name="reverse"/> 为 true 时逆时针绘制，用于在内侧挖空</summary>
    private void AppendRoundedRect(ImagePath path, Double x, Double y, Double width, Double height, Double radius, Boolean reverse = false)
    {
        if (width <= 0 || height <= 0) return;
        if (radius > 0) radius = Math.Min(radius, Math.Min(width, height) / 2);

        var k = 0.5522847498;
        var sx = (Single)(x * _scaling);
        var sy = (Single)(y * _scaling);
        var ex = (Single)((x + width) * _scaling);
        var ey = (Single)((y + height) * _scaling);
        var cs = (Single)(radius * _scaling);
        var ck = (Single)(radius * k * _scaling);

        if (reverse)
        {
            path.MoveTo(sx + cs, sy);
            path.CubicTo(sx + cs - ck, sy, sx, sy + cs - ck, sx, sy + cs);
            path.LineTo(sx, ey - cs);
            path.CubicTo(sx, ey - cs + ck, sx + cs - ck, ey, sx + cs, ey);
            path.LineTo(ex - cs, ey);
            path.CubicTo(ex - cs + ck, ey, ex, ey - cs + ck, ex, ey - cs);
            path.LineTo(ex, sy + cs);
            path.CubicTo(ex, sy + cs - ck, ex - cs + ck, sy, ex - cs, sy);
            path.LineTo(sx + cs, sy);
            path.Close();
            return;
        }

        path.MoveTo(sx + cs, sy);
        path.LineTo(ex - cs, sy);
        path.CubicTo(ex - cs + ck, sy, ex, sy + cs - ck, ex, sy + cs);
        path.LineTo(ex, ey - cs);
        path.CubicTo(ex, ey - cs + ck, ex - cs + ck, ey, ex - cs, ey);
        path.LineTo(sx + cs, ey);
        path.CubicTo(sx + cs - ck, ey, sx, ey - cs + ck, sx, ey - cs);
        path.LineTo(sx, sy + cs);
        path.CubicTo(sx, sy + cs - ck, sx + cs - ck, sy, sx + cs, sy);
        path.Close();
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

    private void DrawText(String? text, Double x, Double y, Double fontSize, RenderPaint paint, RenderFontCollection? fonts = null)
    {
        fonts ??= SelectFonts(false, fontSize);
        if (text.IsNullOrEmpty() || fonts == null) return;

        var layout = RenderTextLayout.Create(text, fonts, Single.MaxValue, RenderTextAlignment.Left);
        _canvas.DrawTextLayout(layout, (Single)(x * _scaling), (Single)(y * _scaling), paint);
    }

    /// <summary>以给定纵向中心绘制单行文本，用于按钮、输入框等垂直居中的控件</summary>
    private void DrawTextAt(String? text, Double x, Double centerY, Double fontSize, RenderPaint paint, RenderFontCollection? fonts = null)
    {
        fonts ??= SelectFonts(false, fontSize);
        if (text.IsNullOrEmpty() || fonts == null) return;

        var layout = RenderTextLayout.Create(text, fonts, Single.MaxValue, RenderTextAlignment.Left);
        var top = centerY - layout.Height / 2;
        _canvas.DrawTextLayout(layout, (Single)(x * _scaling), (Single)(top * _scaling), paint);
    }

    /// <summary>在给定宽度内水平居中绘制单行文本</summary>
    private void DrawTextCentered(String? text, Double x, Double centerY, Double width, Double fontSize, RenderPaint paint, RenderFontCollection? fonts = null)
    {
        if (text.IsNullOrEmpty()) return;

        var textWidth = MeasureText(text, fontSize, fonts);
        DrawTextAt(text, x + (width - textWidth) / 2, centerY, fontSize, paint, fonts);
    }

    /// <summary>按字体集合实测文本宽度，用于居中；字体缺失时退回按字符估算</summary>
    /// <param name="text">文本</param>
    /// <param name="fontSize">字号</param>
    /// <param name="fonts">字体集合，为空时取主题常规字面</param>
    /// <returns>宽度，逻辑像素</returns>
    private Double MeasureText(String? text, Double fontSize, RenderFontCollection? fonts)
    {
        if (text.IsNullOrEmpty()) return 0;

        fonts ??= SelectFonts(false, fontSize) ?? _theme.Fonts;
        if (fonts != null)
        {
            var layout = RenderTextLayout.Create(text, fonts, Single.MaxValue, RenderTextAlignment.Left);
            // 字体集合已按目标字号构造，不能再按主题基准字号二次缩放
            if (Math.Abs(fonts.DefaultFont.Size - fontSize) < 0.01) return layout.Width;
            return layout.Width * (fontSize / Math.Max(1, fonts.DefaultFont.Size));
        }

        return EstimateWidth(text, fontSize);
    }

    /// <summary>按字重选取字体集合：粗体优先用主题的粗体字面，缺失时回退常规字面</summary>
    /// <param name="bold">是否粗体</param>
    /// <returns>字体集合，可能为空</returns>
    private RenderFontCollection? SelectFonts(Boolean bold, Double fontSize = 0) => fontSize > 0 ? _theme.FontsAt(fontSize, bold) : (bold ? _theme.BoldFonts ?? _theme.Fonts : _theme.Fonts);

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
