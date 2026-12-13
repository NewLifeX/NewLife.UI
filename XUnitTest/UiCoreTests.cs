using NewLife.UI.Controls;
using NewLife.UI.Layout;
using System.ComponentModel;
using NewLife.UI;
using NewLife.UI.Input;
using NewLife.UI.Styling;
using Xunit;

namespace XUnitTest;

[DisplayName("布局：Measure/Arrange 两阶段")]
public class LayoutTests
{
    [Fact]
    [DisplayName("纵向堆叠容器按自身内容求和")]
    public void StackPanelMeasure_AddsChildHeights()
    {
        var panel = new StackPanel { Spacing = 10 };
        panel.Children.Add(new Button { Content = "A" });
        panel.Children.Add(new Button { Content = "B" });

        var size = panel.Measure(UiSize.Infinite);

        Assert.Equal(32 + 10 + 32, size.Height);
    }

    [Fact]
    [DisplayName("纵向堆叠容器按顺序写入子元素位置，子元素坐标相对父级")]
    public void StackPanelArrange_OffsetsChildren()
    {
        var panel = new StackPanel { Spacing = 10 };
        var first = new Button { Content = "A" };
        var second = new Button { Content = "B" };
        panel.Children.Add(first);
        panel.Children.Add(second);

        panel.Measure(new UiSize(200, 200));
        panel.Arrange(new UiRect(5, 5, 200, 200));

        // Bounds 相对父级：面板自身落在 (5,5)，子元素从面板内容原点起算
        Assert.Equal(5, panel.Bounds.Y);
        Assert.Equal(0, first.Bounds.Y);
        Assert.Equal(0 + 32 + 10, second.Bounds.Y);
        Assert.Equal(5, first.GetBoundsInWindow().Y);
    }

    [Fact]
    [DisplayName("折叠元素不占布局位")]
    public void CollapsedChild_DoesNotTakeSpace()
    {
        var panel = new StackPanel();
        var hidden = new Button { Content = "A", Visibility = UiVisibility.Collapsed };
        panel.Children.Add(hidden);

        var size = panel.Measure(UiSize.Infinite);

        Assert.Equal(0, size.Height);
        Assert.False(hidden.IsLayoutVisible);
    }

    [Fact]
    [DisplayName("外边距计入期望尺寸")]
    public void Margin_IsAddedToDesiredSize()
    {
        var button = new Button { Content = "A", Margin = new UiThickness(4) };

        var size = button.Measure(UiSize.Infinite);

        Assert.Equal(32 + 8, size.Height);
    }

    [Fact]
    [DisplayName("网格容器固定列数时按格均分")]
    public void GridArrange_SplitsIntoColumns()
    {
        var grid = new Grid { Columns = 2 };
        var a = new Button { Content = "A" };
        var b = new Button { Content = "B" };
        grid.Children.Add(a);
        grid.Children.Add(b);

        grid.Measure(new UiSize(200, 100));
        grid.Arrange(new UiRect(0, 0, 200, 100));

        Assert.Equal(100, a.Bounds.Width);
        Assert.Equal(100, b.Bounds.X);
    }
}

[DisplayName("命中测试与事件路由")]
public class InputTests
{
    [Fact]
    [DisplayName("命中测试取最深的可见元素")]
    public void HitTest_FindsDeepestElement()
    {
        var panel = new StackPanel();
        var button = new Button { Content = "OK" };
        panel.Children.Add(button);
        panel.Measure(new UiSize(100, 100));
        panel.Arrange(new UiRect(0, 0, 100, 100));

        var hit = UiInputRouter.HitTest(panel, 5, 5);

        Assert.NotNull(hit);
        Assert.Same(button, hit!.Value.Element);
    }

    [Fact]
    [DisplayName("事件从命中元素向父级冒泡")]
    public void Dispatch_BubblesToParent()
    {
        var order = new List<String>();
        var panel = new StackPanel();
        var button = new Button { Content = "OK" };
        panel.Children.Add(button);
        panel.Measure(new UiSize(100, 100));
        panel.Arrange(new UiRect(0, 0, 100, 100));

        button.OnInput((s, e) => order.Add("button"));
        panel.OnInput((s, e) => order.Add("panel"));

        var e = UiInputEvent.Pointer(UiInputEventType.PointerMove, 5, 5);
        UiInputRouter.Dispatch(panel, e);

        Assert.Equal(["button", "panel"], order);
    }

    [Fact]
    [DisplayName("已处理事件不再继续冒泡")]
    public void Dispatch_StopsWhenHandled()
    {
        var fired = false;
        var panel = new StackPanel();
        var button = new Button { Content = "OK" };
        panel.Children.Add(button);
        panel.Measure(new UiSize(100, 100));
        panel.Arrange(new UiRect(0, 0, 100, 100));

        button.OnInput((s, e) => e.Handled = true);
        panel.OnInput((s, e) => fired = true);

        UiInputRouter.Dispatch(panel, UiInputEvent.Pointer(UiInputEventType.PointerMove, 5, 5));

        Assert.False(fired);
    }
}

[DisplayName("样式选择器与级联")]
public class StylingTests
{
    [Fact]
    [DisplayName("类型选择器只命中指定类型")]
    public void TypeSelector_MatchesOnlyTargetType()
    {
        var selector = UiSelector.For<Button>();

        Assert.True(selector.Matches(new Button()));
        Assert.False(selector.Matches(new Label()));
    }

    [Fact]
    [DisplayName("样式表按注册顺序级联，后者覆盖前者")]
    public void StyleSheet_CascadesInOrder()
    {
        var sheet = new UiStyleSheet()
            .Add(UiSelector.For<Label>(), new UiSetter { Property = "FontSize", Value = 20 })
            .Add(UiSelector.For<Label>("big"), new UiSetter { Property = "FontSize", Value = 30 });
        var label = new Label { Text = "x" };
        label.Classes.Add("big");

        sheet.Apply(label);

        Assert.Equal(30d, label.FontSize);
    }

    [Fact]
    [DisplayName("属性绑定支持字符串到数值的转换")]
    public void Binder_ConvertsStringToNumber()
    {
        var button = new Button();

        Assert.True(UiPropertyBinder.TrySet(button, "Content", 42));
        Assert.Equal("42", button.Content);
        Assert.False(UiPropertyBinder.TrySet(button, "Padding.Left", null));
    }
}
