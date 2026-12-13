using System.ComponentModel;
using NewLife.Imaging.Drawing;
using NewLife.UI;
using NewLife.UI.Controls;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using NewLife.UI.Markup;
using Xunit;

namespace XUnitTest;

[DisplayName("XAML 声明式界面")]
public class UiXamlTests
{
    [Fact]
    [DisplayName("元素树与属性按 XAML 文本构建，取值类型正确")]
    public void Parse_BuildsElementTreeWithTypedValues()
    {
        var root = UiXaml.Parse<StackPanel>("""
            <StackPanel Spacing="8" Orientation="Horizontal" Padding="4 6 8 10">
              <Label Text="标题" FontSize="22" Foreground="#FF8800" />
              <Button Content="点我" MinHeight="36" IsEnabled="false" />
              <TextBox Text="hello" IsReadOnly="true" />
            </StackPanel>
            """);

        Assert.Equal(8, root.Spacing);
        Assert.Equal(UiOrientation.Horizontal, root.Orientation);
        Assert.Equal(new UiThickness(4, 6, 8, 10), root.Padding);
        Assert.Equal(3, root.Children.Count);

        var label = Assert.IsType<Label>(root.Children[0]);
        Assert.Equal("标题", label.Text);
        Assert.Equal(22, label.FontSize);
        Assert.Equal(ImageColor.FromRgb(0xFF, 0x88, 0x00), label.Foreground);

        var button = Assert.IsType<Button>(root.Children[1]);
        Assert.Equal("点我", button.Content);
        Assert.Equal(36, button.MinHeight);
        Assert.False(button.IsEnabled);

        var box = Assert.IsType<TextBox>(root.Children[2]);
        Assert.Equal("hello", box.Text);
        Assert.True(box.IsReadOnly);
    }

    [Fact]
    [DisplayName("标签之间的简写文本写入 Label.Text 与 Button.Content")]
    public void Parse_ElementText_GoesToTextOrContent()
    {
        var root = UiXaml.Parse<StackPanel>("""
            <StackPanel>
              <Label>你好</Label>
              <Button>确定</Button>
            </StackPanel>
            """);

        Assert.Equal("你好", Assert.IsType<Label>(root.Children[0]).Text);
        Assert.Equal("确定", Assert.IsType<Button>(root.Children[1]).Content);
    }

    [Fact]
    [DisplayName("x:Name 命名与事件处理器表挂接 Click")]
    public void Parse_AttachesNamedEventHandler()
    {
        var clicks = 0;
        var handlers = new Dictionary<String, Action<Object, EventArgs>> { ["Click"] = (s, e) => clicks++ };

        var root = UiXaml.Parse<StackPanel>("""
            <StackPanel xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
              <Button x:Name="ok" Click="OnOk">确定</Button>
            </StackPanel>
            """, handlers);

        var button = Assert.IsType<Button>(root.Children[0]);
        Assert.Equal("ok", button.Name);

        // 用鼠标左键抬起触发点击，确认处理器确实挂在按钮上
        var up = new UiInputEvent { Type = UiInputEventType.PointerUp, Button = UiPointerButton.Left };
        foreach (var handler in button.InputHandlers) handler(button, up);
        Assert.Equal(1, clicks);
    }

    [Theory]
    [DisplayName("三 / 六 / 八位十六进制与常用颜色名都能解析")]
    [InlineData("#f80", 0xFF, 0x88, 0x00, 0xFF)]
    [InlineData("#1E90FF", 0x1E, 0x90, 0xFF, 0xFF)]
    [InlineData("#801E90FF", 0x1E, 0x90, 0xFF, 0x80)]
    [InlineData("White", 0xFF, 0xFF, 0xFF, 0xFF)]
    public void TryParseColor_AcceptsHexAndNames(String text, Byte r, Byte g, Byte b, Byte a)
    {
        Assert.True(XamlValues.TryParseColor(text, out var color));
        Assert.Equal(new ImageColor(r, g, b, a), color);
    }

    [Theory]
    [DisplayName("内边距支持 1 / 2 / 4 值")]
    [InlineData("8", 8d, 8d, 8d, 8d)]
    [InlineData("4 8", 4d, 8d, 4d, 8d)]
    [InlineData("1,2,3,4", 1d, 2d, 3d, 4d)]
    public void TryParseThickness_AcceptsCommonForms(String text, Double left, Double top, Double right, Double bottom)
    {
        Assert.True(XamlValues.TryParseThickness(text, out var thickness));
        Assert.Equal(new UiThickness(left, top, right, bottom), thickness);
    }

    [Theory]
    [DisplayName("内边距非法数量或非数字文本被拒绝，不抛异常")]
    [InlineData("1 2 3")]
    [InlineData("abc")]
    [InlineData("")]
    public void TryParseThickness_RejectsInvalidText(String text) => Assert.False(XamlValues.TryParseThickness(text, out _));

    [Fact]
    [DisplayName("颜色与数值转换遇到非法文本返回失败而不是抛异常")]
    public void TryConvert_RejectsMalformedValues()
    {
        Assert.False(XamlValues.TryParseColor("#12345", out _));
        Assert.False(XamlValues.TryParseColor("没有这个颜色", out _));
        Assert.False(XamlValues.TryConvert(typeof(Double), "abc", out _));
        Assert.False(XamlValues.TryConvert(typeof(Boolean), "yes", out _));
        Assert.False(XamlValues.TryConvert(typeof(Int32), "1.5", out _));
        Assert.False(XamlValues.TryConvert(typeof(Uri), "https://newlifex.com", out _));
    }

    [Theory]
    [DisplayName("未知元素、未知属性、非法取值、叶子装子元素都给出明确的 XamlException")]
    [InlineData("<Unknown />", "不支持的元素")]
    [InlineData("<Label Nope=\"1\" />", "不支持属性")]
    [InlineData("<Button MinHeight=\"很高\" />", "不支持属性")]
    [InlineData("<Label><Button /></Label>", "不能包含子元素")]
    public void Parse_InvalidMarkup_ThrowsWithReason(String xaml, String reason)
    {
        var ex = Assert.Throws<XamlException>(() => UiXaml.Parse(xaml));
        Assert.Contains(reason, ex.Message);
    }

    [Fact]
    [DisplayName("空内容、残缺标签、根元素类型不符都抛 XamlException")]
    public void Parse_BrokenInput_Throws()
    {
        Assert.Throws<XamlException>(() => UiXaml.Parse(""));
        Assert.Throws<XamlException>(() => UiXaml.Parse("<StackPanel>"));
        Assert.Throws<XamlException>(() => UiXaml.Parse<Label>("<StackPanel />"));
    }

    [Fact]
    [DisplayName("ListBox 子项走 AddItem，列表项文本与数量一致")]
    public void Parse_ListBoxItems_UseAddItem()
    {
        var root = UiXaml.Parse<ListBox>("""
            <ListBox>
              <ListBoxItem>甲</ListBoxItem>
              <ListBoxItem>乙</ListBoxItem>
            </ListBox>
            """);

        Assert.Equal(2, root.Children.Count);
        Assert.Equal("甲", Assert.IsType<ListBoxItem>(root.Children[0]).Text);
        Assert.Equal("乙", Assert.IsType<ListBoxItem>(root.Children[1]).Text);
    }

    [Fact]
    [DisplayName("同一段 XAML 与手写代码建出的界面树节点数与文本一致")]
    public void Parse_MatchesCodeBuiltTree()
    {
        var xaml = """
            <StackPanel Spacing="12">
              <Label Text="NewLife.UI 统一样例" FontSize="22" />
              <Button>点我 +1</Button>
              <Label>点击次数：0</Label>
            </StackPanel>
            """;

        var byXaml = UiXaml.Parse<StackPanel>(xaml);

        var byCode = new StackPanel { Spacing = 12 };
        byCode.Children.Add(new Label { Text = "NewLife.UI 统一样例", FontSize = 22 });
        byCode.Children.Add(new Button { Content = "点我 +1" });
        byCode.Children.Add(new Label { Text = "点击次数：0" });

        Assert.Equal(byCode.Children.Count, byXaml.Children.Count);
        Assert.Equal(byCode.Spacing, byXaml.Spacing);
        for (var i = 0; i < byCode.Children.Count; i++)
        {
            Assert.Equal(byCode.Children[i].GetType(), byXaml.Children[i].GetType());
            Assert.Equal(XamlValues.TryConvert(byCode.Children[i], "Text", Text(byCode.Children[i]), out var a) ? a : null,
                         XamlValues.TryConvert(byXaml.Children[i], "Text", Text(byXaml.Children[i]), out var b) ? b : null);
        }

        static String Text(UiElement element) => element switch
        {
            Label label => label.Text,
            Button button => button.Content,
            _ => "",
        };
    }
}
