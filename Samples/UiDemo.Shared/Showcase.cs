using NewLife.Imaging.Drawing;
using NewLife.UI.Controls;
using NewLife.UI.Layout;
using NewLife.UI.Rendering;

namespace NewLife.UI.Samples;

/// <summary>统一样例界面：Windows、Linux、macOS、Android、iOS 共用同一棵界面树，外观与交互完全一致。
/// 按钮计数、文本框输入、列表选中与深浅主题切换用于验证"界面树 → 像素 → 输入回灌"整条链路</summary>
public sealed class Showcase
{
    /// <summary>按钮点击次数</summary>
    public Int32 Clicks { get; private set; }

    /// <summary>界面根元素</summary>
    public StackPanel Root { get; }

    /// <summary>标题行</summary>
    public StackPanel TitleBar { get; }

    /// <summary>主题切换按钮</summary>
    public Button ThemeButton { get; }

    /// <summary>计数按钮</summary>
    public Button CounterButton { get; }

    /// <summary>点击次数标签</summary>
    public Label Status { get; }

    /// <summary>文本输入框</summary>
    public TextBox Input { get; }

    /// <summary>列表</summary>
    public ListBox List { get; }

    /// <summary>是否深色主题</summary>
    public Boolean IsDark { get; set; }

    /// <summary>实例化统一样例界面</summary>
    public Showcase()
    {
        Root = new StackPanel { Spacing = 12, Padding = new UiThickness(24) };

        // 根容器铺主题底色，窗口空白处才不会露出画布初值；换肤时同步改根节点背景
        Root.Background = (IsDark ? UiTheme.CreateDark() : UiTheme.CreateLight()).Background;

        // 主标题独占一行（自动撑满整行宽度），与右侧按钮共用一行的是副标题；
        // 横向容器把剩余宽度给最后一个子元素，所以按钮放最后并靠右
        Root.Children.Add(new Label { Text = "NewLife.UI 统一样例", FontSize = 22, Margin = new UiThickness(0, 4, 0, 0) });

        var subtitle = new Label
        {
            Text = "同一棵界面树，Windows / Linux / macOS 渲染出相同画面",
            FontSize = 14,
        };
        ThemeButton = new Button { Content = "深色主题", MinHeight = 32 };
        TitleBar = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12 };
        TitleBar.Children.Add(subtitle);
        TitleBar.Children.Add(ThemeButton);
        Root.Children.Add(TitleBar);

        // 标题行整行铺主题底色，行内空白不露画布初值
        TitleBar.Background = Root.Background;

        CounterButton = new Button { Content = "点我 +1", MinHeight = 36 };
        CounterButton.Click += (s, e) =>
        {
            Clicks++;
            Status.Text = $"点击次数：{Clicks}";
        };
        Root.Children.Add(CounterButton);

        Status = new Label { Text = "点击次数：0", FontSize = 14 };
        Root.Children.Add(Status);

        Root.Children.Add(new Label { Text = "文本框（点击后可直接输入）", FontSize = 13 });
        Input = new TextBox { Text = "hello NewLife.UI", MinWidth = 260 };
        Root.Children.Add(Input);

        Root.Children.Add(new Label { Text = "列表框（点击选项，或用方向键切换）", FontSize = 13 });
        List = new ListBox();
        foreach (var name in new[] { "列表项 0", "列表项 1", "列表项 2", "列表项 3", "列表项 4" }) List.AddItem(name);
        List.SelectedItem = List.Children[2] as ListBoxItem;
        Root.Children.Add(List);
    }

    /// <summary>按当前深浅模式取主题并探测字体</summary>
    /// <returns>绘制主题</returns>
    public UiTheme CreateTheme()
    {
        var theme = IsDark ? UiTheme.CreateDark() : UiTheme.CreateLight();
        theme.Fonts = UiFontProbe.Detect();
        ThemeButton.Content = IsDark ? "浅色主题" : "深色主题";

        // 根容器铺主题底色，否则窗口空白区会露出画布初值；标题行同步
        Root.Background = theme.Background;
        TitleBar.Background = theme.Background;
        return theme;
    }

    /// <summary>切换主题并返回新主题</summary>
    /// <returns>新的绘制主题</returns>
    public UiTheme ToggleTheme()
    {
        IsDark = !IsDark;
        return CreateTheme();
    }
}
