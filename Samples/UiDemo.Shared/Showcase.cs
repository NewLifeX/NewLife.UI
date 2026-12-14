using NewLife.Imaging.Drawing;
using NewLife.UI.Controls;
using NewLife.UI.Layout;
using NewLife.UI.Rendering;

namespace NewLife.UI.Samples;

/// <summary>统一样例界面：Windows、Linux、macOS、Android、iOS 共用同一棵界面树，外观与交互完全一致。
/// 布局按 Doc/design/uidemo-design.html 实现：标题栏 + 左侧导航 + 右侧卡片内容 + 状态栏。
/// 按钮计数、文本框输入、列表选中与深浅主题切换用于验证"界面树 → 像素 → 输入回灌"整条链路</summary>
public sealed class Showcase
{
    /// <summary>按钮点击次数</summary>
    public Int32 Clicks { get; private set; }

    /// <summary>界面根元素</summary>
    public StackPanel Root { get; private set; }

    /// <summary>标题行（内容区顶部：标题 + 主题按钮）</summary>
    public StackPanel TitleBar { get; private set; }

    /// <summary>主题切换按钮</summary>
    public Button ThemeButton { get; private set; }

    /// <summary>计数按钮</summary>
    public Button CounterButton { get; private set; }

    /// <summary>点击次数标签（统计块里的数字）</summary>
    public Label Status { get; private set; }

    /// <summary>文本输入框</summary>
    public TextBox Input { get; private set; }

    /// <summary>列表</summary>
    public ListBox List { get; private set; }

    /// <summary>是否深色主题</summary>
    public Boolean IsDark { get; set; }

    /// <summary>当前 DPI 缩放，用于状态栏展示</summary>
    public Double Scaling { get; set; } = 1;

    /// <summary>实例化统一样例界面</summary>
    public Showcase() : this(false) { }

    /// <summary>实例化统一样例界面</summary>
    /// <param name="fromXaml">保留参数以兼容旧调用；当前版本统一使用手写界面树保证与设计稿一致</param>
    public Showcase(Boolean fromXaml)
    {
        _ = fromXaml;
        Build();
    }

    /// <summary>按设计稿构建界面树</summary>
    private void Build()
    {
        var theme = IsDark ? UiTheme.CreateDark() : UiTheme.CreateLight();
        Root = new StackPanel { Spacing = 12, Padding = new UiThickness(16), Background = theme.Background };

        // 主体：左侧固定 176 的导航，右侧内容区按剩余宽度拉伸。
        // 用横向堆叠而不是停靠面板：横向堆叠会自动把交叉轴（高度）取最大值，
        // 容器高度由内容撑开，不会像停靠面板那样按剩余高度切分导致侧栏压住内容
        var body = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12 };
        var sidebar = BuildSidebar(theme);
        sidebar.Grow = 0;
        body.Children.Add(sidebar);
        body.Children.Add(BuildContent(theme));
        Root.Children.Add(body);

        Root.Children.Add(BuildStatusBar(theme));
        SyncTheme();
    }

    private Control BuildContent(UiTheme theme)
    {
        var content = new StackPanel { Spacing = 16, Grow = 1 };

        // 页面标题行：左侧标题与副标题，右侧主题按钮
        var headText = new StackPanel { Spacing = 2 };
        headText.Children.Add(new Label { Text = "统一样例", FontSize = 22 });
        headText.Children.Add(new Label { Text = "同一棵界面树，Windows / Linux / macOS 渲染相同画面", FontSize = 13, Foreground = theme.MutedForeground });

        ThemeButton = new Button { Content = "深色主题", MinHeight = 34, CornerRadius = 8 };
        var head = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12, Grow = 1 };
        head.Children.Add(headText);
        head.Children.Add(new Spacer { Grow = 1 });
        head.Children.Add(ThemeButton);
        TitleBar = head;
        content.Children.Add(head);

        content.Children.Add(BuildQuickStart(theme));
        content.Children.Add(BuildInputCard(theme));
        content.Children.Add(BuildListCard(theme));
        return content;
    }

    /// <summary>快速开始卡片：主按钮、次按钮与三块统计</summary>
    private Control BuildQuickStart(UiTheme theme)
    {
        var card = new StackPanel();
        card.CornerRadius = 10;
        card.Background = theme.Surface;
        card.Spacing = 0;
        // 卡片背景与内边距之前挂在同一个控件上：Decoration 先画背景再画子元素，
        // 而内边距在面板内部换算时被忽略，导致整卡被背景色盖死。改为外层背景 + 内层留白
        var inner = new StackPanel { Spacing = 12, Padding = new UiThickness(20) };
        card.Children.Add(inner);

        // Grow=1 让横向行占满卡片宽度，子元素才能按父宽（而不是内容宽）测量
        var title = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8, Grow = 1 };
        title.Children.Add(new Label { Text = "快速开始", FontSize = 14 });
        title.Children.Add(new Label { Text = "点我验证点击链路", FontSize = 12, Foreground = theme.MutedForeground });
        inner.Children.Add(title);

        CounterButton = new Button { Content = "＋ 点我 +1", MinHeight = 34, CornerRadius = 8, Padding = new UiThickness(16, 6, 16, 6) };
        CounterButton.Click += (s, e) =>
        {
            Clicks++;
            if (Status != null) Status.Text = Clicks.ToString();
        };
        var actions = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12, Grow = 1 };
        actions.Children.Add(CounterButton);
        actions.Children.Add(new Button { Content = "查看文档", MinHeight = 34, CornerRadius = 8, Padding = new UiThickness(16, 6, 16, 6), Accent = theme.Surface, AccentForeground = theme.Foreground, BorderBrush = theme.Border, BorderThickness = 1 });
        inner.Children.Add(actions);

        Status = new Label { Text = "0", FontSize = 20, Foreground = theme.Accent };
        var stats = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12, Grow = 1 };
        stats.Children.Add(BuildStat(theme, Status, "点击次数"));
        stats.Children.Add(BuildStat(theme, new Label { Text = "2.0×", FontSize = 20 }, "当前 DPI 缩放"));
        stats.Children.Add(BuildStat(theme, new Label { Text = "60", FontSize = 20, Foreground = ImageColor.FromRgb(0x10, 0x7C, 0x10) }, "目标帧率"));
        inner.Children.Add(stats);

        return card;
    }

    /// <summary>统计块：大号数字 + 说明文字</summary>
    private static Control BuildStat(UiTheme theme, Label value, String caption)
    {
        var block = new StackPanel
        {
            Spacing = 2,
            Padding = new UiThickness(12, 10, 12, 10),
            Background = theme.Hover,
            CornerRadius = 8,
        };
        block.Children.Add(value);
        block.Children.Add(new Label { Text = caption, FontSize = 12, Foreground = theme.MutedForeground });
        // 统计块按权重平分一行，用 Grow 而不是固定宽度，DPI 缩放与窗口宽度变化都不需要重算
        block.Grow = 1;
        return block;
    }

    private Control BuildInputCard(UiTheme theme)
    {
        var card = new StackPanel();
        card.CornerRadius = 10;
        card.Background = theme.Surface;
        var inner = new StackPanel { Spacing = 10, Padding = new UiThickness(16) };
        card.Children.Add(inner);
        inner.Children.Add(new Label { Text = "文本输入", FontSize = 14 });
        inner.Children.Add(new Label { Text = "显示名称", FontSize = 12, Foreground = theme.MutedForeground });
        Input = new TextBox { Text = "hello NewLife.UI", MinWidth = 260, CornerRadius = 8, FontSize = 14 };
        inner.Children.Add(Input);
        return card;
    }

    private Control BuildListCard(UiTheme theme)
    {
        var card = new StackPanel();
        card.CornerRadius = 10;
        card.Background = theme.Surface;
        var inner = new StackPanel { Spacing = 10, Padding = new UiThickness(16) };
        card.Children.Add(inner);
        inner.Children.Add(new Label { Text = "列表选择", FontSize = 14 });
        inner.Children.Add(new Label { Text = "点击选项，或用方向键切换", FontSize = 12, Foreground = theme.MutedForeground });

        List = new ListBox { MinHeight = 190, CornerRadius = 8, BorderBrush = null, Background = theme.Surface };
        foreach (var name in new[] { "列表项 0", "列表项 1", "列表项 2", "列表项 3", "列表项 4" })
        {
            var item = List.AddItem(name);
            item.FontSize = 13;
            item.LeftPadding = 16;
            item.MinHeight = 36;
        }
        if (List.Children.Count > 2) List.SelectedItem = List.Children[2] as ListBoxItem;
        inner.Children.Add(List);
        return card;
    }

    /// <summary>左侧导航：品牌、导航项与当前用户</summary>
    private StackPanel BuildSidebar(UiTheme theme)
    {
        var sidebar = new StackPanel
        {
            Width = 176,
            Spacing = 2,
            Padding = new UiThickness(10),
            Background = theme.Hover,
            CornerRadius = 12,
        };

        var brand = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8, Margin = new UiThickness(8, 4, 8, 12), Grow = 0 };
        brand.Children.Add(new Label { Text = "■", FontSize = 14, Foreground = theme.Accent });
        brand.Children.Add(new Label { Text = "NewLife.UI", FontSize = 13 });
        sidebar.Children.Add(brand);

        sidebar.Children.Add(BuildNavItem(theme, "概览", true));
        sidebar.Children.Add(BuildNavItem(theme, "界面预览", false));
        sidebar.Children.Add(BuildNavItem(theme, "输入与列表", false));
        sidebar.Children.Add(BuildNavItem(theme, "主题", false));

        // 用户信息推到侧栏底部：中间插一个吃掉剩余高度的空白，窗口变高时它跟着长
        sidebar.Children.Add(new Spacer { Grow = 1 });

        var user = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8, Margin = new UiThickness(8, 0, 8, 4) };
        user.Children.Add(new Label { Text = "NL", FontSize = 12, Background = theme.Accent, Foreground = theme.AccentForeground, CornerRadius = 14, Padding = new UiThickness(8, 4, 8, 4) });
        user.Children.Add(new Label { Text = "NewLife", FontSize = 12 });
        sidebar.Children.Add(user);
        return sidebar;
    }

    private static Control BuildNavItem(UiTheme theme, String text, Boolean active)
    {
        return new Label
        {
            Text = text,
            FontSize = 13,
            Margin = new UiThickness(0, 0, 0, 0),
            Padding = new UiThickness(10, 8, 10, 8),
            CornerRadius = 8,
            Background = active ? theme.Accent : null,
            Foreground = active ? theme.AccentForeground : theme.Foreground,
        };
    }

    /// <summary>底部状态栏：DPI 感知、当前缩放与版本</summary>
    private static Control BuildStatusBar(UiTheme theme)
    {
        var bar = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12, Padding = new UiThickness(8, 6, 8, 0) };
        bar.Children.Add(new Label { Text = "DPI 感知已启用", FontSize = 12, Foreground = ImageColor.FromRgb(0x10, 0x7C, 0x10) });
        bar.Children.Add(new Label { Text = "NewLife.UI · v1.0", FontSize = 12, Foreground = theme.MutedForeground });
        return bar;
    }

    /// <summary>按当前深浅模式取主题并探测字体</summary>
    /// <returns>绘制主题</returns>
    public UiTheme CreateTheme()
    {
        var theme = IsDark ? UiTheme.CreateDark() : UiTheme.CreateLight();
        theme.Fonts = UiFontProbe.Detect();
        if (ThemeButton != null) ThemeButton.Content = IsDark ? "浅色主题" : "深色主题";
        SyncTheme();
        ApplyTheme(theme);
        return theme;
    }

    /// <summary>切换主题并返回新主题</summary>
    /// <returns>新的绘制主题</returns>
    public UiTheme ToggleTheme()
    {
        IsDark = !IsDark;
        return CreateTheme();
    }

    /// <summary>把主题色与文字回填到界面树：控件不直接持有主题，换肤后必须逐项同步</summary>
    private void SyncTheme()
    {
        var theme = IsDark ? UiTheme.CreateDark() : UiTheme.CreateLight();
        ApplyTheme(theme);
    }

    private void ApplyTheme(UiTheme theme)
    {
        if (Root == null) return;

        Root.Background = theme.Background;
        Apply(theme, Root);

        static void Apply(UiTheme theme, UiElement element)
        {
            switch (element)
            {
                case ListBox list:
                    list.BorderBrush = theme.Border;
                    list.Background = theme.Surface;
                    break;
                case TextBox box:
                    box.CornerRadius = 8;
                    break;
            }

            foreach (var child in element.Children) Apply(theme, child);
        }
    }
}