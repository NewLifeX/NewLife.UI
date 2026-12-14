using NewLife.Imaging;
using NewLife.UI.Controls;
using NewLife.UI.Layout;
using NewLife.UI.Rendering;

namespace NewLife.UI.Samples;

/// <summary>截图比对：渲染固定示例界面并与基线图逐像素比对，用于视觉回归。
/// 基线缺失时生成基线并以 “baseline 已生成” 退出，便于首次建立基线</summary>
public static class Program
{
    private const Int32 Width = 320;
    private const Int32 Height = 200;
    private const Int32 Tolerance = 8;

    /// <summary>入口</summary>
    /// <param name="args">参数：--update 覆盖基线；其余参数视作基线目录，默认 Doc/基线</param>
    /// <returns>0 表示一致或已生成基线，1 表示像素差异超限，2 表示用法错误</returns>
    public static Int32 Main(String[] args)
    {
        var update = args.Any(a => String.Equals(a, "--update", StringComparison.OrdinalIgnoreCase));
        var dir = args.FirstOrDefault(a => !a.StartsWith("--", StringComparison.Ordinal)) ?? "Doc/基线";
        Directory.CreateDirectory(dir);

        var baselinePath = Path.Combine(dir, "ui-baseline.png");
        var actual = Render();

        if (update || !File.Exists(baselinePath))
        {
            File.WriteAllBytes(baselinePath, new Imaging.Codecs.PngCodec().Encode(actual));
            Console.WriteLine($"baseline written: {baselinePath}");
            return 0;
        }

        var baseline = Imaging.Codecs.ImageCodecs.Decode(File.ReadAllBytes(baselinePath));
        if (baseline.Width != actual.Width || baseline.Height != actual.Height)
        {
            Console.WriteLine($"size mismatch: baseline {baseline.Width}x{baseline.Height}, actual {actual.Width}x{actual.Height}");
            return 1;
        }

        var diff = CountDifferences(baseline, actual, Tolerance, out var maxDelta);
        var total = actual.Width * actual.Height;
        var ratio = (Double)diff / total;
        Console.WriteLine($"compared {total} pixels, differing {diff} ({ratio:P2}), max delta {maxDelta}");

        // 允许 0.5% 的像素轻微差异，吸收字体与抗锯齿实现差异
        if (ratio > 0.005)
        {
            var diffPath = Path.Combine(dir, "ui-actual.png");
            File.WriteAllBytes(diffPath, new Imaging.Codecs.PngCodec().Encode(actual));
            Console.WriteLine($"regression detected, actual image saved to {diffPath}");
            return 1;
        }

        Console.WriteLine("match");
        return 0;
    }

    /// <summary>渲染固定示例界面到图像帧</summary>
    /// <returns>渲染结果</returns>
    private static ImageFrame Render()
    {
        var root = new StackPanel { Spacing = 8, Padding = new UiThickness(12), Background = UiTheme.CreateLight().Background };
        root.Children.Add(new Label { Text = "视觉回归基线", Background = UiTheme.CreateLight().Surface, Padding = new UiThickness(8, 4, 8, 4) });
        root.Children.Add(new Button { Content = "确定" });
        root.Children.Add(new StackPanel
        {
            Orientation = UiOrientation.Horizontal,
            Spacing = 8,
        });
        var row = (StackPanel)root.Children[^1];
        row.Children.Add(new Button { Content = "取消" });
        row.Children.Add(new Button { Content = "禁用", IsEnabled = false });
        root.Children.Add(new TextBox { Text = "hello NewLife", MinWidth = 200 });

        var list = new ListBox();
        list.AddItem("第一项");
        list.AddItem("第二项");
        list.SelectedItem = list.AddItem("第三项");
        root.Children.Add(list);

        var host = new Hosting.OffscreenHost(root, new UiSize(Width, Height));
        host.RunLayout();

        var theme = UiTheme.CreateLight();
        // 固定使用 Windows 自带的 Arial，避免 runner 与本机因系统字体集合不同而比较不同字形。
        theme.Fonts = UiFontProbe.Load([@"C:\Windows\Fonts\arial.ttf"], 14, null);
        if (theme.Fonts == null) throw new InvalidOperationException("Windows Arial font is required for the visual snapshot.");

        var frame = ImageFrame.Create(Width, Height, PixelFormat.Rgba32);
        host.Render(frame, theme);
        return frame;
    }

    /// <summary>统计两张图像中差异超过阈值的像素数量</summary>
    /// <param name="left">基线图像</param>
    /// <param name="right">实际图像</param>
    /// <param name="tolerance">单通道允许的最大差值</param>
    /// <param name="maxDelta">两张图的最大单通道差值</param>
    /// <returns>差异像素数</returns>
    private static Int32 CountDifferences(ImageFrame left, ImageFrame right, Int32 tolerance, out Int32 maxDelta)
    {
        var count = 0;
        maxDelta = 0;
        var a = left.GetPixelSpan();
        var b = right.GetPixelSpan();
        var bytes = Math.Min(a.Length, b.Length);

        // 按字节比较即可：同格式同布局下通道差值等价于像素差
        for (var i = 0; i < bytes; i++)
        {
            if (IsAlphaByte(right.Format, i)) continue;

            var delta = Math.Abs(a[i] - b[i]);
            if (delta > maxDelta) maxDelta = delta;
            if (delta > tolerance) count++;
        }
        return count;
    }

    /// <summary>判断字节是否属于 Alpha 通道；两类 32 位格式的第 4 字节都是 Alpha</summary>
    private static Boolean IsAlphaByte(PixelFormat format, Int32 index) =>
        format is PixelFormat.Rgba32 or PixelFormat.Bgra32 && index % 4 == 3;
}
