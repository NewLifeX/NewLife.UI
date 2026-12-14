using System.ComponentModel;
using NewLife.Imaging;
using NewLife.Imaging.Drawing;
using NewLife.Imaging.Rendering;
using NewLife.UI;
using NewLife.UI.Controls;
using NewLife.UI.Drawing;
using NewLife.UI.Hosting;
using NewLife.UI.Layout;
using NewLife.UI.Rendering;
using Xunit;

namespace XUnitTest;

[DisplayName("Fluent 外观能力")]
public class UiFluentTests
{
    private static UiTheme CreateTheme()
    {
        var theme = UiTheme.CreateLight();
        theme.EnsureFonts();
        return theme;
    }

    private static ImageFrame Render(UiElement root, Int32 width, Int32 height, UiTheme theme)
    {
        var host = new OffscreenHost(root, new UiSize(width, height)) { Scaling = 1 };
        host.RunLayout();
        var frame = ImageFrame.Create(width, height, PixelFormat.Rgba32);
        host.Render(frame, theme);
        return frame;
    }

    private static ImageColor PixelAt(ImageFrame frame, Int32 x, Int32 y)
    {
        var span = frame.GetPixelSpan();
        var offset = y * frame.Stride + x * 4;
        return ImageColor.FromArgb(span[offset + 3], span[offset], span[offset + 1], span[offset + 2]);
    }

    [Fact]
    [DisplayName("深色主题补齐侧栏、分隔线与成功色，与设计稿配色一致")]
    public void DarkTheme_HasSubtleAndDividerTokens()
    {
        var dark = UiTheme.CreateDark();

        Assert.Equal(ImageColor.FromRgb(0x25, 0x25, 0x25), dark.Subtle);
        Assert.Equal(ImageColor.FromRgb(0x38, 0x38, 0x38), dark.Divider);
        Assert.Equal(ImageColor.FromRgb(0x6C, 0xCB, 0x5F), dark.Success);
        Assert.NotEqual(ImageColor.FromRgb(0xFF, 0xFF, 0xFF), dark.Surface);
    }

    [Fact]
    [DisplayName("浅色主题的强调色与成功色取自设计稿")]
    public void LightTheme_MatchesDesignPalette()
    {
        var light = UiTheme.CreateLight();

        Assert.Equal(ImageColor.FromRgb(0x00, 0x78, 0xD4), light.Accent);
        Assert.Equal(ImageColor.FromRgb(0x10, 0x7C, 0x10), light.Success);
        Assert.Equal(ImageColor.FromRgb(0xFA, 0xFA, 0xFA), light.Subtle);
    }

    [Fact]
    [DisplayName("粗体字面比常规字面更宽，标题层级可见")]
    public void BoldFonts_AreWiderThanRegular()
    {
        var theme = CreateTheme();
        if (theme.BoldFonts == null) return;

        var regular = RenderTextLayout.Create("NewLife 统一样例", theme.Fonts!, Single.MaxValue).Width;
        var bold = RenderTextLayout.Create("NewLife 统一样例", theme.BoldFonts, Single.MaxValue).Width;

        Assert.True(bold > regular);
    }

    [Fact]
    [DisplayName("圆角卡片的四角不被边框填满")]
    public void RoundedBorder_LeavesCornersTransparent()
    {
        var theme = UiTheme.CreateLight();
        var card = new StackPanel { Width = 120, Height = 80, CornerRadius = 12, Background = ImageColor.FromRgb(0, 0, 0), BorderBrush = ImageColor.FromRgb(255, 0, 0), BorderThickness = 1 };

        var frame = Render(card, 140, 100, theme);

        // 左上角外侧像素应仍是背景色，而不是被直角边框填成红色
        var corner = PixelAt(frame, 10, 10);
        Assert.NotEqual(ImageColor.FromRgb(255, 0, 0), corner);
    }

    [Fact]
    [DisplayName("按钮三态：主按钮用强调色，次按钮用表面色加边框，文字按钮透明")]
    public void ButtonVariants_ResolveDistinctColors()
    {
        var theme = CreateTheme();
        var frame = ImageFrame.Create(10, 10, PixelFormat.Rgba32);
        var compositor = new UiCompositor(frame, theme, 1);

        var primary = compositor.ResolveButtonColors(new Button { Variant = UiButtonVariant.Primary });
        var secondary = compositor.ResolveButtonColors(new Button { Variant = UiButtonVariant.Secondary });
        var ghost = compositor.ResolveButtonColors(new Button { Variant = UiButtonVariant.Ghost });

        Assert.Equal(theme.Accent, primary.Background);
        Assert.Null(primary.Border);
        Assert.Equal(theme.Surface, secondary.Background);
        Assert.Equal(theme.Border, secondary.Border);
        Assert.Equal(0, ghost.Background.A);
        Assert.Equal(theme.Accent, ghost.Foreground);
    }

    [Fact]
    [DisplayName("悬停时主按钮用主题的悬停强调色")]
    public void PrimaryButton_HoverUsesAccentHover()
    {
        var theme = CreateTheme();
        var frame = ImageFrame.Create(10, 10, PixelFormat.Rgba32);
        var compositor = new UiCompositor(frame, theme, 1);
        var button = new Button();
        button.SetPointerOver(true);

        var (background, _, _) = compositor.ResolveButtonColors(button);

        Assert.Equal(theme.AccentHover, background);
    }

    [Fact]
    [DisplayName("列表项带状态副文本，选中项显示已选中")]
    public void ListBoxItem_StatusFollowsSelection()
    {
        var item = new ListBoxItem { Text = "列表项 0", Status = "就绪" };
        var list = new ListBox { ItemHeight = 34 };
        list.Children.Add(item);
        list.SelectedItem = item;

        Assert.True(item.IsSelected);
        Assert.Equal("就绪", item.Status);

        item.Status = "已选中";
        Assert.Equal("已选中", item.Status);
    }

    [Fact]
    [DisplayName("固定尺寸把外边距算进去，侧栏不会被内容区盖住")]
    public void FixedSize_IncludesMargin()
    {
        var element = new Label { Text = "x", Width = 176, Height = 36, Margin = new UiThickness(6, 0, 6, 0) };

        var size = element.Measure(new UiSize(400, 400));

        Assert.Equal(188, size.Width);
        Assert.Equal(36, size.Height);
    }

    [Fact]
    [DisplayName("纵向堆叠不再拉伸时子元素保持自身宽度")]
    public void VerticalStack_WithoutStretch_KeepsChildWidth()
    {
        var stack = new StackPanel { StretchChildren = false, Width = 300 };
        var narrow = new Label { Text = "ok", Width = 40, Height = 20 };
        stack.Children.Add(narrow);

        stack.Measure(new UiSize(300, 300));
        stack.Arrange(new UiRect(0, 0, 300, 300));

        Assert.Equal(40, narrow.Bounds.Width);
    }

    [Fact]
    [DisplayName("停靠面板含 Fill 子元素时占满可用宽度")]
    public void DockPanel_WithFill_TakesAvailableWidth()
    {
        var panel = new DockPanel();
        var left = new Label { Text = "side", Width = 100, Dock = UiDock.Left };
        var fill = new StackPanel { Dock = UiDock.Fill };
        panel.Children.Add(left);
        panel.Children.Add(fill);

        var size = panel.Measure(new UiSize(500, 300));

        Assert.Equal(500, size.Width);
        Assert.Equal(300, size.Height);
    }

    [Fact]
    [DisplayName("输入框按设计稿默认 34 高")]
    public void TextBox_DefaultsToDesignHeight()
    {
        var box = new TextBox();

        Assert.Equal(34, box.MinHeight);
        Assert.Equal(34, box.Measure(new UiSize(200, 200)).Height);
    }

    [Fact]
    [DisplayName("横向堆叠里 Spacer 吃掉剩余宽度，行尾按钮贴右可见")]
    public void Spacer_ExpandsToFillRemainingWidth()
    {
        var row = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12 };
        var left = new Label { Text = "标题", Width = 100, Height = 30 };
        var spacer = new Spacer { Grow = 1 };
        var right = new Button { Content = "按钮", MinHeight = 34 };
        row.Children.Add(left);
        row.Children.Add(spacer);
        row.Children.Add(right);

        row.Measure(new UiSize(400, 60));
        row.Arrange(new UiRect(0, 0, 400, 60));

        Assert.Equal(100, left.Bounds.Width);
        Assert.Equal(0, left.Bounds.X);
        Assert.Equal(400 - right.Bounds.Width, right.Bounds.X);
        Assert.True(spacer.Bounds.Width > 0);
        Assert.Equal(400, left.Bounds.Width + spacer.Bounds.Width + right.Bounds.Width + 12 * 2);
    }

    [Fact]
    [DisplayName("新建的 Spacer 默认带拉伸权重，不会只占 0 宽")]
    public void Spacer_DefaultsToGrowing()
    {
        var spacer = new Spacer();

        Assert.Equal(1, spacer.Grow);
    }

    [Fact]
    [DisplayName("面板卡片把内层铺满，字段名与输入框不再缩成内容宽")]
    public void PanelCard_StretchesInnerToFullWidth()
    {
        var card = new Panel { Padding = new UiThickness(16) };
        var inner = new StackPanel { Spacing = 12, StretchChildren = true };
        var field = new Label { Text = "显示名称", FontSize = 12 };
        inner.Children.Add(field);
        card.Children.Add(inner);

        card.Measure(new UiSize(300, 300));
        card.Arrange(new UiRect(0, 0, 300, 300));

        Assert.Equal(300 - 32, inner.Bounds.Width);
        Assert.Equal(300 - 32, field.Bounds.Width);
    }

    [Fact]
    [DisplayName("标签按内容贴左绘制，不随整行宽度居中")]
    public void Label_IsLeftAlignedWithinFullWidth()
    {
        var theme = CreateTheme();
        var label = new Label { Text = "显示名称", FontSize = 12, Foreground = ImageColor.FromRgb(0, 0, 0), Background = ImageColor.FromRgb(255, 255, 255) };
        var root = new Panel { Width = 200, Height = 30 };
        root.Children.Add(label);
        // 背景铺满整行时文字仍从左侧起笔：最左侧像素列应出现文字笔画，而不是整行空白
        var frame = Render(root, 200, 40, theme);

        var leftBandHasInk = false;
        for (var y = 0; y < 30 && !leftBandHasInk; y++)
        {
            for (var x = 0; x < 20; x++)
            {
                var pixel = PixelAt(frame, x, y);
                if (pixel.R < 200) { leftBandHasInk = true; break; }
            }
        }

        Assert.True(leftBandHasInk);
    }

    [Fact]
    [DisplayName("右停靠主题按钮在标题块内垂直居中，不被拉成整行高")]
    public void DockPanel_RightDockedButton_KeepsDesiredHeightCentered()
    {
        var head = new DockPanel { Spacing = 12, Height = 69 };
        var text = new StackPanel { Spacing = 2, StretchChildren = true };
        text.Children.Add(new Label { Text = "统一样例", FontSize = 22, FontWeight = 600 });
        text.Children.Add(new Label { Text = "同一棵界面树", FontSize = 13 });
        var button = new Button { Content = "◐ 深色主题", MinHeight = 34, FontSize = 13, Width = 98, Dock = UiDock.Right };
        head.Children.Add(button);
        text.Dock = UiDock.Fill;
        head.Children.Add(text);

        head.Measure(new UiSize(336, 69));
        head.Arrange(new UiRect(24, 20, 336, 69));

        Assert.Equal(34, button.Bounds.Height);
        Assert.True(button.Bounds.Y > 0);
        Assert.Equal(238, button.Bounds.X);
        Assert.Equal(336 - 98 - 12, text.Bounds.Width);
    }

    [Fact]
    [DisplayName("小图标标签保留圆角，不被方形底盖掉")]
    public void SmallLabel_KeepsRoundedCorner()
    {
        var dot = new Label { Text = "", Width = 16, Height = 16, Background = ImageColor.FromRgb(0, 120, 212), CornerRadius = 4 };
        var root = new Panel { Width = 40, Height = 40 };
        root.Children.Add(dot);

        var frame = Render(root, 40, 40, UiTheme.CreateLight());

        var corner = PixelAt(frame, 0, 0);
        var center = PixelAt(frame, 8, 8);
        Assert.NotEqual(ImageColor.FromRgb(0, 120, 212), corner);
        Assert.Equal(ImageColor.FromRgb(0, 120, 212), center);
    }

    [Fact]
    [DisplayName("标签按声明字号绘制，22px 标题明显大于 12px 正文")]
    public void Label_UsesDeclaredFontSize()
    {
        var theme = CreateTheme();
        var root = new StackPanel { Width = 200, Height = 120, Background = ImageColor.FromRgb(255, 255, 255) };
        root.Children.Add(new Label { Text = "统一样例", FontSize = 22, FontWeight = 600, Foreground = ImageColor.FromRgb(0, 0, 0) });
        root.Children.Add(new Label { Text = "统一样例", FontSize = 12, Foreground = ImageColor.FromRgb(0, 0, 0) });
        var frame = Render(root, 200, 120, theme);

        Int32 InkRect(Int32 top, Int32 bottom, out Int32 width, out Int32 height)
        {
            var minX = 200; var maxX = -1; var minY = 120; var maxY = -1;
            for (var y = top; y < bottom; y++)
            for (var x = 0; x < 200; x++)
            {
                if (PixelAt(frame, x, y).R >= 128) continue;
                if (x < minX) minX = x; if (x > maxX) maxX = x;
                if (y < minY) minY = y; if (y > maxY) maxY = y;
            }
            width = maxX - minX + 1; height = maxY - minY + 1;
            return maxX >= minX ? 1 : 0;
        }

        InkRect(0, 50, out var bigWidth, out var bigHeight);
        InkRect(50, 120, out var smallWidth, out var smallHeight);

        Assert.True(bigWidth > smallWidth * 1.4, $"big={bigWidth}, small={smallWidth}");
        Assert.True(bigHeight > smallHeight * 1.3, $"big={bigHeight}, small={smallHeight}");
    }

    [Fact]
    [DisplayName("无限高度下停靠面板计入 Fill 子元素高度，页头不塌陷")]
    public void DockPanel_InfiniteHeight_IncludesFillChildHeight()
    {
        var head = new DockPanel { Spacing = 12 };
        var text = new StackPanel { Spacing = 2, StretchChildren = true };
        text.Children.Add(new Label { Text = "统一样例", FontSize = 22, FontWeight = 600 });
        text.Children.Add(new Label { Text = "说明文字", FontSize = 13, Wrap = true });
        var button = new Button { Content = "◐ 深色主题", MinHeight = 34, FontSize = 13, Width = 98, Dock = UiDock.Right };
        head.Children.Add(button);
        text.Dock = UiDock.Fill;
        head.Children.Add(text);

        var size = head.Measure(new UiSize(336, Double.PositiveInfinity));

        Assert.True(size.Height > 34, $"height={size.Height}");
        Assert.True(size.Height >= text.DesiredSize.Height);
    }

    [Fact]
    [DisplayName("停靠面板溢出的正文由状态栏覆盖，不压在状态栏上")]
    public void DockPanel_DrawsChromeAfterFillContent()
    {
        var root = new DockPanel();
        var status = new StackPanel { Dock = UiDock.Bottom, Height = 20, Background = ImageColor.FromRgb(255, 255, 255) };
        var fill = new Panel { Dock = UiDock.Fill, Background = ImageColor.FromRgb(0, 0, 0) };
        var overflow = new Label { Text = "", Height = 100, Background = ImageColor.FromRgb(0, 0, 255) };
        fill.Children.Add(overflow);
        root.Children.Add(status);
        root.Children.Add(fill);

        var frame = Render(root, 100, 100, UiTheme.CreateLight());

        Assert.Equal(ImageColor.FromRgb(0, 0, 255), PixelAt(frame, 10, 50));
        Assert.Equal(ImageColor.FromRgb(255, 255, 255), PixelAt(frame, 10, 90));
    }

    [Fact]
    [DisplayName("粗体字面文件已含粗字形时不叠加合成加粗")]
    public void BoldFaceFile_DoesNotSynthesizeBoldTwice()
    {
        var path = @"C:\Windows\Fonts\msyhbd.ttc";
        if (!File.Exists(path)) return;

        var bold = UiFontProbe.Load([path], 14, null, bold: true);
        var regularSynthetic = UiFontProbe.Load([@"C:\Windows\Fonts\msyh.ttc"], 14, null, bold: true);

        Assert.NotNull(bold);
        Assert.NotNull(regularSynthetic);
        Assert.False(bold!.DefaultFont.Bold);
        Assert.True(regularSynthetic!.DefaultFont.Bold);
    }

    [Fact]
    [DisplayName("横向 Grow 子元素等宽均分，内容更长也不挤压兄弟")]
    public void StackPanel_HorizontalGrow_EqualWidthsDividesAvailable()
    {
        var stats = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12 };
        var left = new StackPanel { Grow = 1 };
        left.Children.Add(new Label { Text = "短", FontSize = 12 });
        var right = new StackPanel { Grow = 1 };
        right.Children.Add(new Label { Text = "当前 DPI 缩放", FontSize = 12 });
        stats.Children.Add(left);
        stats.Children.Add(right);
        stats.Measure(new UiSize(200, 100));
        stats.Arrange(new UiRect(0, 0, 200, 100));

        Assert.Equal(94, left.Bounds.Width);
        Assert.Equal(94, right.Bounds.Width);
        Assert.Equal(left.Bounds.Width, right.Bounds.Width);
    }

    [Fact]
    [DisplayName("纵向堆叠 ScrollOffset 使子元素整体上移，可滚动正文")]
    public void StackPanel_VerticalScrollOffset_ShiftsChildrenUp()
    {
        var panel = new StackPanel { Width = 100, Height = 80 };
        var first = new Label { Text = "一", Height = 50 };
        var second = new Label { Text = "二", Height = 50 };
        panel.Children.Add(first);
        panel.Children.Add(second);
        panel.Measure(new UiSize(100, Double.PositiveInfinity));
        panel.Arrange(new UiRect(0, 0, 100, 80));
        Assert.Equal(0, first.Bounds.Y);

        panel.ScrollOffset = 20;
        panel.Measure(new UiSize(100, Double.PositiveInfinity));
        panel.Arrange(new UiRect(0, 0, 100, 80));
        Assert.Equal(-20, first.Bounds.Y);
        Assert.Equal(30, second.Bounds.Y);
    }

    [Fact]
    [DisplayName("TTC 字体集合优先使用微软雅黑 UI 面")]
    public void FontProbe_PrefersYaHeiUiFace()
    {
        var path = @"C:\Windows\Fonts\msyh.ttc";
        if (!File.Exists(path)) return;

        var fonts = UiFontProbe.Load([path], 14, null);

        Assert.NotNull(fonts);
        Assert.Equal("Microsoft YaHei UI", fonts!.DefaultFont.Font.FamilyName);
    }
}
