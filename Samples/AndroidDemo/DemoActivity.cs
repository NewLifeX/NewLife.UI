using Android.App;
using Android.OS;
using NewLife.UI.Android;
using NewLife.UI.Controls;
using Button = NewLife.UI.Controls.Button;
using NewLife.UI.Layout;

namespace NewLife.UI.Samples.AndroidDemo;

/// <summary>Android 冒烟活动：搭一棵最小界面树，验证“界面树 → Surface 像素”在真机/模拟器上跑通</summary>
[Activity(Label = "NewLife.UI", MainLauncher = true, Exported = true)]
public class DemoActivity : UIApplicationActivity
{
    /// <inheritdoc/>
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        var root = new StackPanel { Spacing = 12, Padding = new UiThickness(24) };
        root.Children.Add(new Label { Text = "NewLife.UI on Android", FontSize = 20, Foreground = NewLife.Imaging.Drawing.ImageColor.White });
        root.Children.Add(new Button { Content = "确定" });
        root.Children.Add(new TextBox { Text = "hello android", MinWidth = 220 });

        var list = new ListBox();
        for (var i = 0; i < 5; i++) list.AddItem($"列表项 {i}");
        root.Children.Add(list);

        Root = root;
        base.OnCreate(savedInstanceState);
    }
}
