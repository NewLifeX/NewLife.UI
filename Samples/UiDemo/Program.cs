using NewLife.Log;
using NewLife.UI.Layout;
#if WINDOWS
using NewLife.UI.Windows;
#endif

namespace NewLife.UI.Samples;

/// <summary>样例入口：按运行平台拼装窗口后端与统一样例界面。
/// 不带参数时打开窗口，界面可用鼠标与键盘操作；带 --once 时渲染一帧后退出，供 CI 与无图形环境使用</summary>
public static class Program
{
    /// <summary>缺省客户区宽度，逻辑像素；与设计稿 560×640 一致</summary>
    public const Int32 Width = 560;

    /// <summary>缺省客户区高度，逻辑像素</summary>
    public const Int32 Height = 640;

    /// <summary>客户区最小宽度，逻辑像素</summary>
    public const Int32 MinWidth = 480;

    /// <summary>客户区最小高度，逻辑像素</summary>
    public const Int32 MinHeight = 520;

    /// <summary>入口</summary>
    /// <param name="args">命令行参数：--once 渲染一帧后退出；--png {路径} 保存截图；--dark 以深色主题启动；--gdi 在 Windows 上用软件呈现；--xaml 用 XAML 声明式界面替换手写界面树</param>
    /// <returns>退出码</returns>
    public static Int32 Main(String[] args)
    {
        // DPI 感知必须在进程最早期定下：一旦有窗口或系统默认级别生效，
        // 再设置就只静默失败，150% 缩放下界面会被系统位图拉伸而发虚
#if WINDOWS
        WindowsCapabilities.EnsureDpiAwareness();
#endif

        XTrace.UseConsole();

        var once = args.Contains("--once", StringComparer.OrdinalIgnoreCase);

        // 无参数运行时故意不输出到控制台：带控制台的 GUI 进程会多一个黑框，样例看起来就不像原生窗口了；
        // 设置 NLUI_VERBOSE=1 可保留日志，便于排查平台事件
        if (!once && Environment.GetEnvironmentVariable("NLUI_VERBOSE") != "1") Console.SetOut(TextWriter.Null);

        var pngPath = GetValue(args, "--png");
        var dark = args.Contains("--dark", StringComparer.OrdinalIgnoreCase);
        var useXaml = args.Contains("--xaml", StringComparer.OrdinalIgnoreCase);

        var showcase = new Showcase(useXaml) { IsDark = dark };
        var size = new UiSize(Width, Height);

        // 先按当前主题布置一次，创建窗口时才能拿到正确的客户区尺寸；
        // XAML 模式下的主题按钮等引用也在这一步补齐
        showcase.CreateTheme();

#if !WINDOWS
        return LinuxDemo.Run(showcase, size, once, pngPath);
#else
        // Windows 下可用 --gdi 切到软件呈现，用于排查 D2D 环境问题
        WindowsDemo.UseDirect2D = !args.Contains("--gdi", StringComparer.OrdinalIgnoreCase);
        return WindowsDemo.Run(showcase, size, once, pngPath);
#endif
    }

    private static String? GetValue(String[] args, String name)
    {
        for (var i = 0; i < args.Length - 1; i++)
        {
            if (String.Equals(args[i], name, StringComparison.OrdinalIgnoreCase)) return args[i + 1];
        }
        return null;
    }
}
