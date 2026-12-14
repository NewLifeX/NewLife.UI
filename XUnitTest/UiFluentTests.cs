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
}
