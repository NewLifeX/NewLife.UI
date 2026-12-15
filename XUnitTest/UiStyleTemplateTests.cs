using System.ComponentModel;
using NewLife.UI;
using NewLife.UI.Controls;
using NewLife.UI.Layout;
using NewLife.UI.Styling;
using NewLife.UI.Templating;
using Xunit;

namespace XUnitTest;

[DisplayName("伪状态样式")]
public class PseudoStateTests
{
    [Fact]
    [DisplayName("只有处于对应状态的控件才命中伪状态选择器")]
    public void StateSelector_MatchesOnlyInState()
    {
        var selector = UiSelector.For<Button>(UiVisualState.PointerOver);
        var button = new Button();

        Assert.False(selector.Matches(button));

        button.SetPointerOver(true);
        Assert.True(selector.Matches(button));

        button.SetPointerOver(false);
        button.SetPressed(true);
        Assert.False(selector.Matches(button));
    }

    [Fact]
    [DisplayName("禁用控件只命中禁用态选择器")]
    public void DisabledControl_MatchesOnlyDisabledState()
    {
        var disabled = new Button { IsEnabled = false };

        Assert.True(UiSelector.For<Button>(UiVisualState.Disabled).Matches(disabled));
        Assert.False(UiSelector.For<Button>(UiVisualState.Normal).Matches(disabled));
        Assert.False(UiSelector.For<Button>(UiVisualState.PointerOver).Matches(disabled));
    }

    [Fact]
    [DisplayName("控件状态变化时样式表自动重新级联")]
    public void StyleSheet_ReappliesOnStateChange()
    {
        var sheet = new UiStyleSheet()
            .Add(UiSelector.For<Button>(), new UiSetter { Property = "MinHeight", Value = 32 })
            .Add(UiSelector.For<Button>(UiVisualState.PointerOver), new UiSetter { Property = "MinHeight", Value = 40 });
        var button = new Button();

        sheet.Apply(button);
        Assert.Equal(32d, button.MinHeight);

        button.SetPointerOver(true);

        Assert.Equal(40d, button.MinHeight);
    }

    [Fact]
    [DisplayName("不含伪状态规则的样式表不注册状态监听")]
    public void StyleSheet_WithoutStateRules_DoesNotTrack()
    {
        var sheet = new UiStyleSheet().Add(UiSelector.For<Button>(), new UiSetter { Property = "MinHeight", Value = 30 });
        var button = new Button();

        sheet.Apply(button);
        button.SetPointerOver(true);

        Assert.Equal(30d, button.MinHeight);
        Assert.False(sheet.HasStateRules);
    }
}

[DisplayName("模板系统")]
public class TemplateTests
{
    [Fact]
    [DisplayName("控件模板每次构建返回新元素")]
    public void ControlTemplate_BuildsNewInstances()
    {
        var template = new UiControlTemplate(() => new Button { Content = "OK" });

        var first = template.Build();
        var second = template.Build();

        Assert.NotSame(first, second);
        Assert.Equal("OK", ((Button)second).Content);
    }

    [Fact]
    [DisplayName("数据模板按绑定的数据生成内容")]
    public void DataTemplate_UsesBoundData()
    {
        var template = new UiDataTemplate<Int32>(value => new Label { Text = $"值 {value}" });

        var element = template.With(42).Build();

        Assert.Equal("值 42", ((Label)element).Text);
    }

    [Fact]
    [DisplayName("模板为空时抛出参数异常")]
    public void ControlTemplate_NullFactory_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new UiControlTemplate(null!));
    }

    [Fact]
    [DisplayName("模板宿主换模板时替换子元素")]
    public void ContentPresenter_ReplacesContent()
    {
        var presenter = new UiContentPresenter
        {
            Template = new UiControlTemplate(() => new Label { Text = "A" }),
        };
        var first = presenter.Content;

        presenter.Template = new UiControlTemplate(() => new Label { Text = "B" });

        Assert.Single(presenter.Children);
        Assert.NotSame(first, presenter.Content);
        Assert.Equal("B", ((Label)presenter.Content!).Text);
    }
}

[DisplayName("文本换行与行高")]
public class LabelWrapTests
{
    [Fact]
    [DisplayName("按可用宽度换行后高度按行数增长")]
    public void Wrap_IncreasesHeight()
    {
        var label = new Label { Text = "abcdefghij", Wrap = true, FontSize = 10 };

        // 每字 5 像素，宽度 20 时一行 4 个字符，共 3 行
        var lines = label.CountWrappedLines(20, 10);
        var size = label.Measure(new UiSize(20, Double.PositiveInfinity));

        Assert.Equal(3, lines);
        Assert.Equal(10 * label.LineHeight * 3, size.Height);
    }

    [Fact]
    [DisplayName("关闭换行时保持单行高度，文本被截断")]
    public void NoWrap_KeepsSingleLine()
    {
        var label = new Label { Text = "abcdefghij", FontSize = 10 };

        var size = label.Measure(new UiSize(20, Double.PositiveInfinity));

        Assert.Equal(10 * label.LineHeight, size.Height);
        Assert.Equal(20, size.Width);
    }

    [Fact]
    [DisplayName("显式换行符立即换行")]
    public void ExplicitNewLine_BreaksLine()
    {
        var label = new Label { Text = "a\nb" };

        Assert.Equal(2, label.CountWrappedLines(1000, 10));
    }
}
