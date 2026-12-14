using NewLife.Imaging.Drawing;
using NewLife.UI.Controls;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using NewLife.UI.Rendering;

namespace NewLife.UI.Samples;

/// <summary>统一样例界面：Windows、Linux、macOS、Android、iOS 共用同一棵界面树，外观与交互完全一致。
/// 布局与配色按 Doc/design/uidemo-design.html：标题栏（36）+ 左侧导航（176）+ 右侧卡片内容 + 状态栏（30）。
/// 按钮计数、文本框输入、列表选中与深浅主题切换用于验证"界面树 → 像素 → 输入回灌"整条链路</summary>
public sealed class Showcase
{
    /// <summary>设计稿页面内边距，逻辑像素</summary>
    public const Double PagePadding = 24;

    /// <summary>卡片间距，逻辑像素</summary>
    public const Double CardSpacing = 16;

    /// <summary>侧栏宽度，逻辑像素</summary>
    public const Double SidebarWidth = 176;

    /// <summary>标题栏高度，逻辑像素</summary>
    public const Double TitleHeight = 36;

    /// <summary>状态栏高度，逻辑像素</summary>
    public const Double StatusHeight = 30;

    /// <summary>列表项高度，逻辑像素</summary>
    public const Double ListItemHeight = 34;

    /// <summary>按钮点击次数</summary>
    public Int32 Clicks { get; private set; }

    /// <summary>界面根元素</summary>
    public DockPanel Root { get; private set; }

    /// <summary>内容区顶部标题行（标题 + 主题按钮）</summary>
    public Panel TitleBar { get; private set; }

    /// <summary>主题切换按钮</summary>
    public Button ThemeButton { get; private set; }

    /// <summary>计数按钮</summary>
    public Button CounterButton { get; private set; }

    /// <summary>重置按钮</summary>
    public Button ResetButton { get; private set; }

    /// <summary>点击次数标签（统计块里的数字）</summary>
    public Label Status { get; private set; }

    /// <summary>当前 DPI 缩放数值标签</summary>
    public Label ScalingLabel { get; private set; }

    /// <summary>状态栏缩放文字</summary>
    public Label StatusScaling { get; private set; }

    /// <summary>文本输入框</summary>
    public TextBox Input { get; private set; }

    /// <summary>列表</summary>
    public ListBox List { get; private set; }

    /// <summary>是否深色主题</summary>
    public Boolean IsDark { get; set; }

    /// <summary>当前 DPI 缩放，用于状态栏与统计块展示</summary>
    public Double Scaling { get; set; } = 1;

    /// <summary>实例化统一样例界面</summary>
    public Showcase() : this(false) { }

    /// <summary>实例化统一样例界面</summary>
    /// <param name="fromXaml">保留参数以兼容旧调用：无论 true 还是 false，都按设计稿构建同一棵手写界面树</param>
    public Showcase(Boolean fromXaml)
    {
        _ = fromXaml;
        Build();
    }

    /// <summary>按设计稿构建界面树</summary>
    private void Build()
    {
        var theme = CurrentTheme();

        // 整体用停靠面板：标题栏与状态栏定高，主体 Fill 吃掉剩余高度。
        // 不用堆叠 + Grow：Grow 按内容宽测量，内容区会被压成一条窄带
        Root = new DockPanel { Spacing = 0 };
        var titleBar = BuildTitleBar(theme);
        titleBar.Dock = UiDock.Top;
        Root.Children.Add(titleBar);

        var statusBar = BuildStatusBar(theme);
        statusBar.Dock = UiDock.Bottom;
        Root.Children.Add(statusBar);

        // 主体：横向停靠，侧栏定宽在左，内容区 Fill 吃满右侧
        var body = new DockPanel { Spacing = 0, Dock = UiDock.Fill };
        var sidebar = BuildSidebar(theme);
        sidebar.Dock = UiDock.Left;
        body.Children.Add(sidebar);
        body.Children.Add(BuildContent(theme));
        Root.Children.Add(body);

        Scaling = Scaling <= 0 ? 1 : Scaling;
        ApplyTheme(theme);
    }

    /// <summary>窗口标题栏：产品标识、标题与窗口按钮示意</summary>
    private Control BuildTitleBar(UiTheme theme)
    {
        var bar = new StackPanel
        {
            Orientation = UiOrientation.Horizontal,
            Spacing = 8,
            Height = TitleHeight,
            Padding = new UiThickness(12, 0, 8, 0),
            Background = theme.Surface,
        };
        _titleSurfaces.Add(bar);

        // 品牌方块：强调色圆角块，用自绘背景代替图标资源
        var dot = new Label { Text = "", Width = 16, Height = 16, Background = theme.Accent, CornerRadius = 4, Margin = new UiThickness(0, 10, 0, 10) };
        _accentBlocks.Add(dot);
        bar.Children.Add(dot);
        bar.Children.Add(new Label { Text = "NewLife.UI 统一样例", FontSize = 12, FontWeight = 600, Margin = new UiThickness(0, 9, 0, 9) });

        var buttons = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 2, Grow = 1 };
        buttons.Children.Add(new Spacer { Grow = 1 });
        foreach (var glyph in new[] { "—", "▢", "✕" })
        {
            buttons.Children.Add(new Label
            {
                Text = glyph,
                FontSize = 12,
                Width = 36,
                Height = 28,
                CornerRadius = 4,
                Foreground = theme.MutedForeground,
                Margin = new UiThickness(0, 4, 0, 4),
            });
        }
        bar.Children.Add(buttons);
        return bar;
    }

    /// <summary>左侧导航：品牌、导航项与当前用户。
    /// 用停靠面板而不是纵向堆叠：用户信息 Dock=Bottom 贴在底部，导航列表 Fill 吃掉中间剩余高度，
    /// 不依赖 StackPanel 的 Grow 分配（Grow 子元素按内容宽测量，侧栏会被压窄）</summary>
    private Control BuildSidebar(UiTheme theme)
    {
        var sidebar = new StackPanel
        {
            Dock = UiDock.Left,
            Width = SidebarWidth,
            Spacing = 2,
            Padding = new UiThickness(10, 16, 10, 16),
            Background = theme.Subtle,
            StretchChildren = true,
        };
        _sidebars.Add(sidebar);

        var brand = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8, Padding = new UiThickness(8, 4, 8, 14) };
        var brandDot = new Label { Text = "", Width = 16, Height = 16, Background = theme.Accent, CornerRadius = 4, Margin = new UiThickness(0, 2, 0, 2) };
        _accentBlocks.Add(brandDot);
        brand.Children.Add(brandDot);
        brand.Children.Add(new Label { Text = "NewLife.UI", FontSize = 13, FontWeight = 600 });
        sidebar.Children.Add(brand);

        sidebar.Children.Add(BuildNavItem(theme, "概览", true));
        sidebar.Children.Add(BuildNavItem(theme, "界面预览", false));
        sidebar.Children.Add(BuildNavItem(theme, "输入与列表", false));
        sidebar.Children.Add(BuildNavItem(theme, "主题", false));
        sidebar.Children.Add(new Spacer { Grow = 1 });

        var user = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8, Padding = new UiThickness(8) };
        var avatar = new Label
        {
            Text = "NL",
            FontSize = 12,
            FontWeight = 600,
            Width = 28,
            Height = 28,
            CornerRadius = 14,
            Background = theme.Accent,
            Foreground = theme.AccentForeground,
        };
        _accentBlocks.Add(avatar);
        user.Children.Add(avatar);
        var name = new StackPanel { Spacing = 0, StretchChildren = true };
        name.Children.Add(new Label { Text = "NewLife", FontSize = 13 });
        name.Children.Add(new Label { Text = "本机开发机", FontSize = 11, Foreground = theme.MutedForeground });
        user.Children.Add(name);
        sidebar.Children.Add(user);
        return sidebar;
    }

    private Control BuildNavItem(UiTheme theme, String text, Boolean active)
    {
        var item = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8, Height = 36, Padding = new UiThickness(10, 4, 10, 4), CornerRadius = 8 };
        if (active)
        {
            item.Background = theme.Accent;
            _activeNav.Add((item, theme));
        }

        // 导航图标用强调色小方块占位；选中态用前景色方块保证对比度
        item.Children.Add(new Label
        {
            Text = "",
            Width = 16,
            Height = 16,
            CornerRadius = 4,
            Background = active ? ImageColor.FromArgb(0xCC, 255, 255, 255) : theme.Border,
            Margin = new UiThickness(0, 2, 0, 2),
        });
        var label = new Label
        {
            Text = text,
            FontSize = 13,
            FontWeight = active ? 600 : 400,
            Foreground = active ? theme.AccentForeground : theme.Foreground,
        };
        // 文字颜色只在构建时定下，换肤后必须跟着重算，否则深色主题下浅色文字会落在浅底上
        if (active) _activeNavTexts.Add(label);
        else _navTexts.Add(label);
        item.Children.Add(label);
        return item;
    }

    private Control BuildContent(UiTheme theme)
    {
        var content = new StackPanel
        {
            Spacing = CardSpacing,
            Padding = new UiThickness(PagePadding, 20, PagePadding, PagePadding),
            StretchChildren = true,
            Dock = UiDock.Fill,
        };

        // 页面标题行：用 DockPanel 右停靠主题按钮、标题块吃剩余宽度。
        // 不用 StackPanel + Spacer：标题说明 325px 加按钮 98px 再加间距已超过 336 行宽，
        // Grow 为 0 时 Spacer 拿不到空间，按钮会被推出行外；停靠布局会把余宽留给标题块，
        // 说明文字按余宽自动换行（与设计稿一致）
        var headText = new StackPanel { Spacing = 2, StretchChildren = true };
        headText.Children.Add(new Label { Text = "统一样例", FontSize = 22, FontWeight = 600 });
        headText.Children.Add(new Label { Text = "同一棵界面树，Windows / Linux / macOS 渲染相同画面", FontSize = 13, Foreground = theme.MutedForeground, Wrap = true });

        ThemeButton = new Button { Content = "◐ 深色\n主题", Variant = UiButtonVariant.Secondary, MinHeight = 34, CornerRadius = 8, FontSize = 13, Width = 81 };
        var head = new DockPanel { Spacing = 12 };
        ThemeButton.Dock = UiDock.Right;
        head.Children.Add(ThemeButton);
        headText.Dock = UiDock.Fill;
        head.Children.Add(headText);
        TitleBar = head;
        content.Children.Add(head);

        content.Children.Add(BuildQuickStart(theme));
        content.Children.Add(BuildInputCard(theme));
        content.Children.Add(BuildListCard(theme));

        // 与设计稿 `.content { overflow:auto }` 一致：正文溢出时右侧出现 16px 滚动条槽位，
        // 卡片可用宽度保持约 320px（319~321，随取整略有差异），三栏统计块各约 88px，中间说明按其内宽换行
        var viewport = new DockPanel { LastChildFill = true };
        var rail = new StackPanel
        {
            Dock = UiDock.Right,
            Width = 16,
            Height = 1000,
            Padding = new UiThickness(3, 2, 4, 2),
            Background = ImageColor.FromRgb(252, 252, 252),
        };
        var upArrow = new Label { Text = "▲", FontSize = 5, Width = 9, Height = 5, Foreground = ImageColor.FromRgb(139, 139, 139) };
        var topGap = new Label { Text = "", Width = 9, Height = 12 };
        var thumb = new Label { Text = "", Width = 9, Height = 415, CornerRadius = 4, Background = ImageColor.FromRgb(139, 139, 139) };
        var downArrow = new Label { Text = "▼", FontSize = 5, Width = 9, Height = 5, Foreground = ImageColor.FromRgb(139, 139, 139) };
        rail.Children.Add(upArrow);
        rail.Children.Add(topGap);
        rail.Children.Add(thumb);
        rail.Children.Add(new Spacer { Grow = 1 });
        rail.Children.Add(downArrow);
        _scrollRails.Add(rail);
        _scrollThumbs.Add(thumb);
        _scrollArrows.Add(upArrow);
        _scrollArrows.Add(downArrow);
        _contentPanel = content;
        _scrollThumb = thumb;
        _scrollThumbGap = topGap;
        _scrollViewport = viewport;
        content.InputHandlers.Add((_, e) =>
        {
            if (e.Type != UiInputEventType.Wheel) return;
            ScrollBy(e.Delta);
            e.Handled = true;
        });
        viewport.Children.Add(rail);
        viewport.Children.Add(content);
        return viewport;
    }

    /// <summary>快速开始卡片：主/次/文字按钮与三块统计</summary>
    private Control BuildQuickStart(UiTheme theme)
    {
        var (card, inner) = BuildCard(theme);

        var title = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8, Grow = 1 };
        var caption = new Label { Text = "点我验证点击链路", FontSize = 12, Foreground = theme.MutedForeground };
        _captions.Add(caption);
        var cardTitle = new Label { Text = "快速开始", FontSize = 14, FontWeight = 600 };
        _cardTitles.Add(cardTitle);
        title.Children.Add(cardTitle);
        title.Children.Add(new Spacer { Grow = 1 });
        title.Children.Add(caption);
        inner.Children.Add(title);

        CounterButton = new Button { Content = "＋ 点我 +1", Variant = UiButtonVariant.Primary, MinHeight = 34, CornerRadius = 8, FontSize = 13, FontWeight = 600 };
        CounterButton.Click += (s, e) =>
        {
            Clicks++;
            if (Status != null) Status.Text = Clicks.ToString();
        };
        ResetButton = new Button { Content = "重置", Variant = UiButtonVariant.Ghost, MinHeight = 34, CornerRadius = 8, FontSize = 13 };
        ResetButton.Click += (s, e) =>
        {
            Clicks = 0;
            if (Status != null) Status.Text = "0";
        };

        var actions = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12, Grow = 1 };
        actions.Children.Add(CounterButton);
        actions.Children.Add(new Button { Content = "查看文档", Variant = UiButtonVariant.Secondary, MinHeight = 34, CornerRadius = 8, FontSize = 13 });
        actions.Children.Add(ResetButton);
        actions.Children.Add(new Spacer { Grow = 1 });
        inner.Children.Add(actions);

        Status = new Label { Text = Clicks.ToString(), FontSize = 20, FontWeight = 600, Foreground = theme.Accent };
        ScalingLabel = new Label { Text = $"{Scaling:F1}×", FontSize = 20, FontWeight = 600 };
        var stats = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 12, Grow = 1 };
        stats.Children.Add(BuildStat(theme, Status, "点击次数"));
        stats.Children.Add(BuildStat(theme, ScalingLabel, "当前 DPI 缩放"));
        var success = new Label { Text = "60", FontSize = 20, FontWeight = 600, Foreground = theme.Success };
        _successes.Add(success);
        stats.Children.Add(BuildStat(theme, success, "目标帧率"));
        inner.Children.Add(stats);

        return card;
    }

    /// <summary>统计块：大号数字 + 说明文字，按 Grow 平分一行</summary>
    private Control BuildStat(UiTheme theme, Label value, String caption)
    {
        var block = new StackPanel
        {
            Spacing = 2,
            Padding = new UiThickness(12),
            Background = theme.Subtle,
            CornerRadius = 8,
            BorderBrush = theme.Divider,
            BorderThickness = 1,
            Height = 97,
            Grow = 1,
            StretchChildren = true,
        };
        _stats.Add(block);
        block.Children.Add(value);
        var captionLabel = new Label { Text = caption, FontSize = 12, Foreground = theme.MutedForeground, Wrap = true };
        _captions.Add(captionLabel);
        block.Children.Add(captionLabel);
        return block;
    }

    private Control BuildInputCard(UiTheme theme)
    {
        var (card, inner) = BuildCard(theme);

        var title = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8, Grow = 1 };
        var caption = new Label { Text = "点击后可直接输入", FontSize = 12, Foreground = theme.MutedForeground };
        _captions.Add(caption);
        var cardTitle = new Label { Text = "文本输入", FontSize = 14, FontWeight = 600 };
        _cardTitles.Add(cardTitle);
        title.Children.Add(cardTitle);
        title.Children.Add(new Spacer { Grow = 1 });
        title.Children.Add(caption);
        inner.Children.Add(title);

        var field = new StackPanel { Spacing = 6, Grow = 1, StretchChildren = true };
        var fieldLabel = new Label { Text = "显示名称", FontSize = 12, Foreground = theme.MutedForeground };
        _captions.Add(fieldLabel);
        field.Children.Add(fieldLabel);
        Input = new TextBox { Text = "hello NewLife.UI", MinWidth = 120, MinHeight = 34, CornerRadius = 8, FontSize = 13, InnerPadding = 10 };
        field.Children.Add(Input);
        inner.Children.Add(field);
        return card;
    }

    private Control BuildListCard(UiTheme theme)
    {
        var (card, inner) = BuildCard(theme);

        var title = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8, Grow = 1 };
        var caption = new Label { Text = "点击选项，或用方向键切换", FontSize = 12, Foreground = theme.MutedForeground };
        _captions.Add(caption);
        var cardTitle = new Label { Text = "列表选择", FontSize = 14, FontWeight = 600 };
        _cardTitles.Add(cardTitle);
        title.Children.Add(cardTitle);
        title.Children.Add(new Spacer { Grow = 1 });
        title.Children.Add(caption);
        inner.Children.Add(title);

        List = new ListBox { ItemHeight = ListItemHeight, CornerRadius = 8, BorderBrush = theme.Border, BorderThickness = 1, Background = theme.Surface, SeparatorBrush = theme.Divider };
        for (var i = 0; i < 5; i++)
        {
            var item = List.AddItem($"列表项 {i}");
            item.FontSize = 13;
            item.LeftPadding = 12;
            item.MinHeight = ListItemHeight;
            item.CornerRadius = 6;
            item.Status = "就绪";
        }
        List.SelectionChanged += (s, e) => SyncListStatus();
        if (List.Children.Count > 2) List.SelectedItem = List.Children[2] as ListBoxItem;
        SyncListStatus();
        inner.Children.Add(List);
        return card;
    }

    /// <summary>列表选中项显示"已选中"，其余显示"就绪"</summary>
    private void SyncListStatus()
    {
        if (List == null) return;

        foreach (var child in List.Children)
        {
            if (child is not ListBoxItem item) continue;

            item.Status = ReferenceEquals(item, List.SelectedItem) ? "已选中" : "就绪";

            // 清掉控件底色，选中行的配色统一由合成器按主题绘制，避免换肤后残留浅色高亮块
            item.Background = null;
        }
    }

    /// <summary>卡片：外层铺表面色、圆角 12、1px 边框与阴影，内层负责内边距与行距。
    /// 外层用 <see cref="Panel"/> 而不是 StackPanel：面板会把子元素铺满整卡，堆叠容器只按内容宽排布，
    /// 卡片右侧会留下大片空白（统计块、输入框缩成内容宽就是这个问题）</summary>
    private (Control Card, StackPanel Inner) BuildCard(UiTheme theme)
    {
        var card = new Panel
        {
            CornerRadius = 12,
            Background = theme.Surface,
            BorderBrush = theme.Border,
            BorderThickness = 1,
            ShadowColor = ImageColor.FromArgb(0x14, 0, 0, 0),
            ShadowBlur = 8,
            ShadowOffsetY = 2,
            Padding = new UiThickness(1),
        };
        _cards.Add(card);
        var inner = new StackPanel { Padding = new UiThickness(16), Spacing = 12, StretchChildren = true };
        card.Children.Add(inner);
        return (card, inner);
    }

    /// <summary>底部状态栏：DPI 感知徽章、当前缩放与版本</summary>
    private Control BuildStatusBar(UiTheme theme)
    {
        var bar = new StackPanel
        {
            Orientation = UiOrientation.Horizontal,
            Spacing = 8,
            Height = StatusHeight,
            Padding = new UiThickness(16, 5, 16, 5),
            Background = theme.Surface,
        };
        _statusSurfaces.Add(bar);

        var badge = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 6, Height = 20, Padding = new UiThickness(8, 3, 8, 3), CornerRadius = 10, Background = theme.SuccessSoft };
        _badges.Add(badge);
        var dot = new Label { Text = "", Width = 6, Height = 6, CornerRadius = 3, Background = theme.Success, Margin = new UiThickness(0, 4, 0, 4) };
        _successes.Add(dot);
        badge.Children.Add(dot);
        var badgeText = new Label { Text = "DPI 感知已启用", FontSize = 11, Foreground = theme.Success, Margin = new UiThickness(0, 0, 0, 0) };
        _successes.Add(badgeText);
        badge.Children.Add(badgeText);
        bar.Children.Add(badge);

        StatusScaling = new Label { Text = $"缩放 {Scaling * 100:F0}%", FontSize = 12, Foreground = theme.MutedForeground };
        bar.Children.Add(StatusScaling);
        bar.Children.Add(new Spacer { Grow = 1 });
        bar.Children.Add(new Label { Text = "NewLife.UI · v1.0", FontSize = 12, Foreground = theme.MutedForeground });
        return bar;
    }

    /// <summary>按当前深浅模式取主题</summary>
    private UiTheme CurrentTheme() => IsDark ? UiTheme.CreateDark() : UiTheme.CreateLight();

    /// <summary>按当前深浅模式取主题并探测字体</summary>
    /// <returns>绘制主题</returns>
    public UiTheme CreateTheme()
    {
        var theme = CurrentTheme();
        theme.EnsureFonts();
        if (ThemeButton != null) ThemeButton.Content = IsDark ? "☀ 浅色\n主题" : "◐ 深色\n主题";
        SyncScaling();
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

    /// <summary>把 DPI 缩放回填到统计块与状态栏</summary>
    public void SyncScaling()
    {
        Scaling = Scaling <= 0 ? 1 : Scaling;
        if (ScalingLabel != null) ScalingLabel.Text = $"{Scaling:F1}×";
        if (StatusScaling != null) StatusScaling.Text = $"缩放 {Scaling * 100:F0}%";
    }

    /// <summary>按滚轮增量滚动正文视口；正数向下，自动夹在可视内容范围内并同步滚动条滑块位置</summary>
    /// <param name="delta">滚轮增量（114 约等于一格），单位逻辑像素的倍数</param>
    public void ScrollBy(Double delta)
    {
        if (_contentPanel == null) return;
        var viewportHeight = _scrollViewport?.Bounds.Height ?? 0;
        if (viewportHeight <= 1) viewportHeight = 574;
        var contentHeight = _contentPanel.DesiredSize.Height;
        var max = Math.Max(0, contentHeight - viewportHeight);
        var next = Math.Clamp(_contentPanel.ScrollOffset + delta * 48, 0, max);
        if (Math.Abs(next - _contentPanel.ScrollOffset) < 0.01) return;

        _contentPanel.ScrollOffset = next;
        if (_scrollThumbGap != null)
        {
            var ratio = max > 0 ? next / max : 0;
            _scrollThumbGap.Height = 12 + ratio * 133;
            _scrollThumbGap.Invalidate(NewLife.UI.UiInvalidation.Measure | NewLife.UI.UiInvalidation.Render);
        }
    }

    /// <summary>把主题色回填到界面树：控件不直接持有主题，换肤后必须逐项同步</summary>
    /// <param name="theme">目标主题</param>
    private void ApplyTheme(UiTheme theme)
    {
        if (Root == null) return;

        Root.Background = theme.Background;
        foreach (var bar in _titleSurfaces) bar.Background = theme.Surface;
        foreach (var bar in _statusSurfaces) bar.Background = theme.Surface;
        foreach (var sidebar in _sidebars) sidebar.Background = theme.Subtle;
        foreach (var card in _cards)
        {
            card.Background = theme.Surface;
            card.BorderBrush = theme.Border;
            card.ShadowColor = IsDark ? ImageColor.FromArgb(0x60, 0, 0, 0) : ImageColor.FromArgb(0x14, 0, 0, 0);
        }
        foreach (var stat in _stats)
        {
            stat.Background = theme.Subtle;
            stat.BorderBrush = theme.Divider;
        }
        foreach (var item in _activeNav) item.Control.Background = theme.Accent;
        foreach (var label in _activeNavTexts) label.Foreground = theme.AccentForeground;
        foreach (var label in _navTexts) label.Foreground = theme.Foreground;
        // 强调色块（品牌方块、头像）铺底色；强调色文字（统计数字）只改前景，不能铺底。
        // Label 的 Background/CornerRadius 是它自己的属性；同时写基类 Background 会让合成器先按
        // Control.CornerRadius=0 画一层直角底面，把 Label 自己的圆角盖掉（图标和头像变成方角）
        foreach (var accent in _accentBlocks)
        {
            if (accent is Label label)
            {
                label.Background = theme.Accent;
                accent.Background = null;
            }
            else accent.Background = theme.Accent;
        }
        if (Status != null)
        {
            Status.Foreground = theme.Accent;
            Status.Background = null;
        }

        // 卡片与统计块中写死的次要文字也要随主题改色，否则深色下仍用浅色主题的灰
        foreach (var caption in _captions) caption.Foreground = theme.MutedForeground;
        foreach (var title in _cardTitles) title.Foreground = theme.Foreground;

        foreach (var label in _successes) label.Foreground = theme.Success;
        foreach (var badge in _badges) badge.Background = theme.SuccessSoft;

        if (List != null)
        {
            List.BorderBrush = theme.Border;
            List.Background = theme.Surface;
            List.SeparatorBrush = theme.Divider;
        }
        foreach (var rail in _scrollRails) rail.Background = IsDark ? theme.Surface : ImageColor.FromRgb(252, 252, 252);
        var scrollColor = IsDark ? theme.MutedForeground : ImageColor.FromRgb(139, 139, 139);
        foreach (var thumb in _scrollThumbs) thumb.Background = scrollColor;
        foreach (var arrow in _scrollArrows) arrow.Foreground = scrollColor;
    }

    private readonly List<Control> _titleSurfaces = [];
    private readonly List<Control> _statusSurfaces = [];
    private readonly List<Control> _sidebars = [];
    private readonly List<Control> _cards = [];
    private readonly List<Control> _stats = [];
    private readonly List<Control> _accentBlocks = [];
    private readonly List<Label> _successes = [];
    private readonly List<Control> _badges = [];
    private readonly List<(Control Control, UiTheme Theme)> _activeNav = [];
    private readonly List<Label> _activeNavTexts = [];
    private readonly List<Label> _navTexts = [];
    private readonly List<Label> _captions = [];
    private readonly List<Label> _cardTitles = [];
    private readonly List<StackPanel> _scrollRails = [];
    private readonly List<Label> _scrollThumbs = [];
    private readonly List<Label> _scrollArrows = [];
    private StackPanel? _contentPanel;
    private Label? _scrollThumb;
    private Label? _scrollThumbGap;
    private DockPanel? _scrollViewport;
}