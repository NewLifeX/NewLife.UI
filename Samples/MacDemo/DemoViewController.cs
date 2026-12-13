using Foundation;
using NewLife.UI.Controls;
using NewLife.UI.macOS;
using NewLife.UI.Layout;
using UIKit;

namespace NewLife.UI.Samples.MacDemo;

/// <summary>Mac Catalyst 冒烟：搭一棵最小界面树，验证"界面树 → 像素 → 图层"在 Mac 上跑通</summary>
public class DemoViewController : UIViewControllerBase
{
    /// <inheritdoc/>
    public override void ViewDidLoad()
    {
        var root = new StackPanel { Spacing = 12, Padding = new UiThickness(24) };
        root.Children.Add(new Label { Text = "NewLife.UI on Mac Catalyst", FontSize = 20 });
        root.Children.Add(new Button { Content = "确定" });
        root.Children.Add(new TextBox { Text = "hello mac", MinWidth = 220 });

        var list = new ListBox();
        for (var i = 0; i < 5; i++) list.AddItem($"列表项 {i}");
        root.Children.Add(list);

        Root = root;
        base.ViewDidLoad();
    }
}

/// <summary>应用入口</summary>
public class Application
{
    /// <summary>启动应用</summary>
    /// <param name="args">命令行参数</param>
    public static void Main(String[] args) => UIApplication.Main(args, null, typeof(AppDelegate));
}

/// <summary>应用委托，把窗口根控制器接到冒烟页面</summary>
public class AppDelegate : UIApplicationDelegate
{
    /// <inheritdoc/>
    public override UIWindow? Window { get; set; }

    /// <inheritdoc/>
    public override Boolean FinishedLaunching(UIApplication application, NSDictionary launchOptions)
    {
        Window = new UIWindow(UIScreen.MainScreen.Bounds);
        Window.RootViewController = new DemoViewController();
        Window.MakeKeyAndVisible();
        return true;
    }
}
