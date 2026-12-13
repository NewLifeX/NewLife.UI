using NewLife.UI.Linux;

Console.WriteLine($"server={DisplayServerProbe.Detect()} x11={X11Native.IsAvailable} display={DisplayServerProbe.X11Display}");

using var window = new LinuxWindow("NewLife.UI", 480, 320);
var created = window.Create();
Console.WriteLine($"created={created} server={window.Server} ready={window.IsReady}");

// 无图形会话时创建失败是预期结果，不视为错误
return 0;
