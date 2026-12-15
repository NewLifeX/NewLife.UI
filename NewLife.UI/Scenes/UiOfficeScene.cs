using NewLife.UI.Controls;
using NewLife.UI.Layout;

namespace NewLife.UI.Scenes;

/// <summary>办公工具场景：设置页、表单、列表、文件选择、对话框与主题切换</summary>
public sealed class UiOfficeScene
{
    /// <summary>项目名称</summary>
    public String Title { get; set; } = "办公工具";

    /// <summary>最近文件列表</summary>
    public IList<String> Files { get; } = [];

    /// <summary>是否使用深色主题</summary>
    public Boolean IsDark { get; set; }

    /// <summary>打开文件按钮被点击</summary>
    public event EventHandler? OpenFileRequested;

    /// <summary>主题切换按钮被点击</summary>
    public event EventHandler? ToggleThemeRequested;

    /// <summary>对话框标题</summary>
    public String DialogTitle { get; set; } = "设置";

    /// <summary>构建界面树</summary>
    /// <returns>根元素</returns>
    public UiElement Build()
    {
        var root = new StackPanel { Spacing = 8, Padding = new UiThickness(12) };
        root.Children.Add(new Label { Text = Title, FontSize = 20, FontWeight = 600 });

        var form = new StackPanel { Spacing = 6 };
        form.Children.Add(new TextBox { Placeholder = "名称" });
        form.Children.Add(new TextBox { Placeholder = "说明" });
        root.Children.Add(form);

        var files = new ListBox { IsVirtualized = true };
        foreach (var file in Files) files.AddItem(file);
        root.Children.Add(files);

        var buttons = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8 };
        var open = new Button { Content = "选择文件", Variant = UiButtonVariant.Secondary };
        open.Click += (s, e) => OpenFileRequested?.Invoke(this, EventArgs.Empty);
        var theme = new Button { Content = IsDark ? "切换浅色" : "切换深色", Variant = UiButtonVariant.Secondary };
        theme.Click += (s, e) => ToggleThemeRequested?.Invoke(this, EventArgs.Empty);
        buttons.Children.Add(open);
        buttons.Children.Add(theme);
        root.Children.Add(buttons);

        var dialog = new Dialog { Title = DialogTitle };
        dialog.Children.Add(new Label { Text = "对话框内容" });
        root.Children.Add(dialog);
        return root;
    }
}
