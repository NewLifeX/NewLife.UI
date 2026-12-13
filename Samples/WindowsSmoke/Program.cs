using NewLife.UI.Controls;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using NewLife.UI.Rendering;
using NewLife.UI.Windows;

namespace NewLife.UI.Samples;

/// <summary>Windows 窗口冒烟：建窗 → 界面布局 → 合成 → GDI 呈现 → 事件回灌。
/// 传 --once 时显示一帧后自动关闭，供 CI 或无人工环境验证</summary>
public static class Program
{
    /// <summary>入口</summary>
    /// <param name="args">命令行参数，--once 表示渲染一帧后退出</param>
    /// <returns>退出码</returns>
    [STAThread]
    public static Int32 Main(String[] args)
    {
        // DPI 感知必须在建窗之前定下，否则非 100% 缩放下界面会被系统位图拉伸
        WindowsCapabilities.EnsureDpiAwareness();

        if (!WindowsCapabilities.IsWindows)
        {
            Console.WriteLine("Windows smoke requires Windows.");
            return 2;
        }

        var caps = WindowsCapabilities.Probe();
        Console.WriteLine($"caps gdi={caps.Gdi} d2d={caps.Direct2D} dwrite={caps.DirectWrite} d3d11={caps.D3D11}");

        var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
        root.Children.Add(new Label { Text = "NewLife.UI Windows 冒烟" });
        var counter = new Label { Text = "点击次数：0" };
        var button = new Button { Content = "点我" };
        var clicks = 0;
        button.Click += (s, e) =>
        {
            clicks++;
            counter.Text = $"点击次数：{clicks}";
        };
        root.Children.Add(button);
        root.Children.Add(counter);

        var theme = UiTheme.CreateLight();
        theme.Fonts = UiFontProbe.Detect();

        using var window = new Win32Window("NewLife.UI", 480, 320);
        var host = new Hosting.OffscreenHost(root, window.ClientSize);

        window.ClientSizeChanged += (s, size) => host.Resize(size);
        window.Paint += (s, frame) => host.Render(frame, theme);
        window.Pointer += (s, pointer) =>
        {
            if (pointer.Message != WindowMessages.WM_LBUTTONUP) return;

            var e = UiInputEvent.Pointer(UiInputEventType.PointerUp, pointer.X, pointer.Y, UiPointerButton.Left);
            UiInputRouter.Dispatch(root, e);
            window.Invalidate();
        };

        if (!window.Create())
        {
            Console.WriteLine("Create window failed.");
            return 1;
        }

        host.RunLayout();
        window.Invalidate();

                // DPI 自检：Per-Monitor V2 下缩放比必须与显示器 DPI 一致，客户区逻辑尺寸需按缩放换算
        var dpi = window.Dpi;
        Console.WriteLine($"dpi={dpi} scaling={window.Scaling:F2} client={window.ClientSize.Width:F0}x{window.ClientSize.Height:F0}");
        if (dpi > 0)
        {
            var expected = dpi / 96d;
            if (Math.Abs(window.Scaling - expected) > 0.001)
            {
                Console.WriteLine($"DPI MISMATCH expected={expected:F2} actual={window.Scaling:F2}");
                return 3;
            }
        }

        window.DpiChanged += (s, e) => Console.WriteLine($"dpichanged {e.OldDpi} -> {e.NewDpi}");
if (args.Contains("--once"))
        {
            // 头模式不进入消息泵：直接布局并合成一帧保存为 PNG，验证"界面树 → 窗口帧"链路
            System.Threading.Thread.Sleep(200);
            var frame = Imaging.ImageFrame.Create(480, 320, Imaging.PixelFormat.Bgra32);
            host.Render(frame, theme);
            Directory.CreateDirectory("Bin");
            File.WriteAllBytes(Path.Combine("Bin", "windows-smoke.png"), new Imaging.Codecs.PngCodec().Encode(frame));
            Console.WriteLine($"presenter={window.PresenterName}");
            Console.WriteLine($"one frame presented, clicks={clicks}");
            return 0;
        }
        window.Run();
        return 0;
    }
}
