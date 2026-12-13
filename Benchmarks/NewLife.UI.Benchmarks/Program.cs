using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Configs;
using NewLife.Imaging;
using NewLife.UI.Controls;
using NewLife.UI.Hosting;
using NewLife.UI.Layout;

namespace NewLife.UI.Benchmarks;

/// <summary>布局与合成基准入口</summary>
public static class Program
{
    /// <summary>启动基准</summary>
    /// <param name="args">命令行参数</param>
    public static void Main(String[] args) => BenchmarkRunner.Run(
        [typeof(LayoutBenchmarks), typeof(CompositorBenchmarks)],
        DefaultConfig.Instance.WithOptions(ConfigOptions.DisableOptimizationsValidator), args);
}

/// <summary>布局基准：测量并排布一棵含 20 行表单的界面树</summary>
[MemoryDiagnoser]
public class LayoutBenchmarks
{
    private StackPanel _root = null!;

    /// <summary>构造界面树</summary>
    [GlobalSetup]
    public void Setup()
    {
        _root = new StackPanel { Spacing = 4 };
        for (var i = 0; i < 20; i++)
        {
            var row = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8 };
            row.Children.Add(new Label { Text = $"字段 {i}" });
            row.Children.Add(new TextBox());
            row.Children.Add(new Button { Content = "确定" });
            _root.Children.Add(row);
        }
    }

    /// <summary>测量与排布整棵树</summary>
    /// <returns>根元素期望尺寸</returns>
    [Benchmark]
    public UiSize MeasureArrange()
    {
        _root.Measure(new UiSize(800, 600));
        _root.Arrange(new UiRect(0, 0, 800, 600));
        return _root.DesiredSize;
    }
}

/// <summary>合成基准：把同一棵界面树光栅成图像帧，对比整帧与局部重绘</summary>
[MemoryDiagnoser]
public class CompositorBenchmarks
{
    private OffscreenHost _host = null!;
    private Rendering.UiTheme _theme = null!;
    private ImageFrame _frame = null!;

    /// <summary>构造界面树并完成首次布局，预分配目标帧</summary>
    [GlobalSetup]
    public void Setup()
    {
        var root = new StackPanel { Spacing = 6, Padding = new UiThickness(12) };
        for (var i = 0; i < 6; i++)
        {
            var row = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8 };
            row.Children.Add(new Label { Text = $"行 {i}" });
            row.Children.Add(new Button { Content = "按钮" });
            root.Children.Add(row);
        }

        _theme = Rendering.UiTheme.CreateLight();
        _theme.Fonts = Rendering.UiFontProbe.Detect();
        _host = new OffscreenHost(root, new UiSize(400, 320));
        _host.RunLayout();
        _frame = ImageFrame.Create(400, 320, PixelFormat.Bgra32);
    }

    /// <summary>整窗合成一帧</summary>
    [Benchmark]
    public void FullFrame() => _host.Render(_frame, _theme);

    /// <summary>只重绘一块小脏区，对比局部重绘相对整帧的收益</summary>
    [Benchmark]
    public void DirtyTile()
    {
        _host.RequestRender(_host.Root, new UiRect(16, 16, 120, 32));
        _host.Render(_frame, _theme);
    }
}
