using NewLife.UI.Controls;
using NewLife.UI.Layout;

namespace NewLife.UI.Samples;

/// <summary>全流程冒烟：搭建界面树 → 布局 → 合成 → 编码 PNG → 校验输出。
/// 不依赖窗口，可在任意平台运行，用来验证"界面树到像素"的链路</summary>
public static class Program
{
    /// <summary>入口</summary>
    /// <param name="args">命令行参数，可传输出目录</param>
    /// <returns>成功返回 0</returns>
    public static Int32 Main(String[] args)
    {
        var root = new StackPanel { Spacing = 12, Padding = new UiThickness(24) };
        root.Children.Add(new Label { Text = "NewLife.UI 全流程冒烟" });
        root.Children.Add(new Button { Content = "确定" });
        root.Children.Add(new TextBox { Text = "hello" });

        var counter = 0;
        var increase = new Button { Content = "+1" };
        increase.Click += (s, e) => counter++;
        root.Children.Add(increase);

        var list = new ListBox();
        for (var i = 0; i < 5; i++) list.AddItem($"列表项 {i}");
        root.Children.Add(list);

        var host = new Hosting.OffscreenHost(root, new UiSize(480, 420));
        host.RunLayout();

        // 布局完成后，用元素位置合成一次点击与一次列表选中，验证事件链路
        var buttonX = increase.Bounds.X + increase.Bounds.Width / 2;
        var buttonY = increase.Bounds.Y + increase.Bounds.Height / 2;
        Input.UiInputRouter.Dispatch(root, Input.UiInputEvent.Pointer(Input.UiInputEventType.PointerUp, buttonX, buttonY, Input.UiPointerButton.Left));

        var itemY = list.GetBoundsInWindow().Y + 28 * 3 + 10;
        Input.UiInputRouter.Dispatch(root, Input.UiInputEvent.Pointer(Input.UiInputEventType.PointerUp, list.Bounds.X + 20, itemY, Input.UiPointerButton.Left));

        var theme = Rendering.UiTheme.CreateLight();
        theme.Fonts = Rendering.UiFontProbe.Detect();

        var frame = Imaging.ImageFrame.Create(480, 420, Imaging.PixelFormat.Rgba32);
        host.Render(frame, theme);
        var png = new Imaging.Codecs.PngCodec().Encode(frame);

        var dir = args.Length > 0 ? args[0] : "output";
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, "ui-smoke.png");
        File.WriteAllBytes(path, png);

        var decoded = Imaging.Codecs.ImageCodecs.Decode(png);
        Console.WriteLine($"PNG {png.Length} bytes, image {decoded.Width}x{decoded.Height}, clicks={counter}, selection={list.SelectedItem?.Text}, saved to {path}");

        return decoded.Width == 480 && decoded.Height == 420 && counter == 1 && list.SelectedItem?.Text == "列表项 3" ? 0 : 1;
    }
}
