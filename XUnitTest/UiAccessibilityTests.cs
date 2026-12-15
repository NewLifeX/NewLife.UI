using System.ComponentModel;
using NewLife.UI.Accessibility;
using NewLife.UI.Controls;
using Xunit;

namespace XUnitTest;

[DisplayName("无障碍语义与焦点导航")]
public class UiAccessibilityTreeTests
{
    [Fact]
    [DisplayName("无障碍树按语义角色收集可见节点")]
    public void Collect_VisibleTree_ReturnsSemanticNodes()
    {
        var root = new StackPanel();
        root.Children.Add(new Button { Content = "确定" });
        root.Children.Add(new Label { Text = "名称" });
        root.Children.Add(new TextBox { Text = "abc" });

        var nodes = UiAccessibilityTree.Collect(root);

        Assert.Contains(nodes, n => n.Role == UiAccessibilityRole.Button && n.Name == "确定");
        Assert.Contains(nodes, n => n.Role == UiAccessibilityRole.Label && n.Name == "名称");
        Assert.Contains(nodes, n => n.Role == UiAccessibilityRole.TextBox && n.Name == "abc");
    }

    [Fact]
    [DisplayName("不可访问元素不进入无障碍树")]
    public void Collect_InaccessibleElement_IsSkipped()
    {
        var root = new StackPanel();
        var label = new Label { Text = "隐藏" };
        label.Accessibility.IsAccessible = false;
        root.Children.Add(label);

        var nodes = UiAccessibilityTree.Collect(root);

        Assert.DoesNotContain(nodes, n => ReferenceEquals(n.Element, label));
    }

    [Fact]
    [DisplayName("显式名称优先于控件文本")]
    public void GetName_ExplicitNameWins()
    {
        var button = new Button { Content = "按钮" };
        button.Accessibility.Name = "确认操作";

        Assert.Equal("确认操作", UiAccessibilityTree.GetName(button));
    }

    [Fact]
    [DisplayName("原生持有焦点时自绘层不再重复派发焦点事件")]
    public void FocusBoundary_NativeFocus_BlocksSelfDispatch()
    {
        var button = new Button();
        var boundary = button.GetFocusBoundary();
        boundary.IsNativeOwned = true;
        boundary.HasNativeFocus = true;

        Assert.False(button.ShouldDispatchFocus());

        boundary.HasNativeFocus = false;
        Assert.True(button.ShouldDispatchFocus());
    }

    [Fact]
    [DisplayName("输入法组合期不提前提交，提交后返回完整文本")]
    public void InputServices_ImeComposition_CommitsOnce()
    {
        var services = new UiInputServices();
        Assert.Equal("", services.ProcessInput("ni", commit: false));
        Assert.True(services.Ime.IsComposing);
        Assert.Equal("nihao", services.ProcessInput("hao"));
        Assert.False(services.Ime.IsComposing);
    }

    [Fact]
    [DisplayName("内存剪贴板可写入并读回文本")]
    public void InputServices_MemoryClipboard_RoundTrips()
    {
        var services = new UiInputServices();
        services.Clipboard.SetText("测试");

        Assert.Equal("测试", services.Clipboard.GetText());
        Assert.Equal(1, services.FontScale);
        Assert.Equal("zh-CN", services.Language);
    }
}
