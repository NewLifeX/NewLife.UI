using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using NewLife.UI.Controls;
using NewLife.UI.Layout;

namespace NewLife.UI.Benchmarks;

/// <summary>布局与合成基准入口</summary>
public static class Program
{
    /// <summary>启动基准</summary>
    /// <param name="args">命令行参数</param>
    public static void Main(String[] args) => BenchmarkRunner.Run<LayoutBenchmarks>(args: args);
}

/// <summary>布局基准：测量并排布一棵典型的表单界面树</summary>
[MemoryDiagnoser]
public class LayoutBenchmarks
{
    private StackPanel _root = null!;
    private readonly UiSize _available = new(800, 600);

    /// <summary>构造含 20 行表单的界面树</summary>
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
    [Benchmark]
    public UiSize MeasureArrange()
    {
        _root.Measure(_available);
        _root.Arrange(new UiRect(0, 0, _available.Width, _available.Height));
        return _root.DesiredSize;
    }
}
