using NewLife.UI.Layout;
using NewLife.UI.Linux;

Console.WriteLine($"server={DisplayServerProbe.Detect()} x11={X11Native.IsAvailable} display={DisplayServerProbe.X11Display}");

using var window = new LinuxWindow("NewLife.UI", 480, 320);
var created = window.Create();
Console.WriteLine($"created={created} server={window.Server} ready={window.IsReady}");

// 无图形会话时创建失败是预期结果，不视为错误
if (!created) return 0;

// 有图形会话时顺带验证"界面树 → 像素"链路，输出与平台无关
var root = new NewLife.UI.Controls.StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new NewLife.UI.Controls.Label { Text = "Linux X11 冒烟" });
root.Children.Add(new NewLife.UI.Controls.Button { Content = "确定" });

var host = new NewLife.UI.Hosting.OffscreenHost(root, new UiSize(480, 320));
host.RunLayout();

var theme = NewLife.UI.Rendering.UiTheme.CreateLight();
theme.Fonts = NewLife.UI.Rendering.UiFontProbe.Detect();

var frame = NewLife.Imaging.ImageFrame.Create(480, 320, NewLife.Imaging.PixelFormat.Bgra32);
host.Render(frame, theme);
Directory.CreateDirectory("output");
var png = new NewLife.Imaging.Codecs.PngCodec().Encode(frame);
File.WriteAllBytes(Path.Combine("output", "linux-smoke.png"), png);
Console.WriteLine($"rendered {frame.Width}x{frame.Height} png={png.Length} fonts={(theme.Fonts == null ? "null" : theme.Fonts.Fonts.Count.ToString())}");

return 0;
