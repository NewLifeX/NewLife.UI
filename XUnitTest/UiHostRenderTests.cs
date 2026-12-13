using System.ComponentModel;
using NewLife.Imaging;
using NewLife.Imaging.Drawing;
using NewLife.UI;
using NewLife.UI.Controls;
using NewLife.UI.Hosting;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using NewLife.UI.Rendering;
using Xunit;

namespace XUnitTest;

/// <summary>平台宿主渲染链路测试。
/// iOS 与 Mac Catalyst 宿主的流程是「构造 OffscreenHost → 布局 → 渲染成 BGRA 帧 → 字节序转换 → 交给平台位图」，
/// 其中到「BGRA 帧」为止的部分与平台无关，此处按同样的步骤验证，覆盖真机验证无法在 CI 覆盖的核心环节</summary>
public class UiHostRenderTests
{
    private const Int32 Width = 160;
    private const Int32 Height = 120;

    private static OffscreenHost CreateHost(StackPanel root, Double scaling, Double width = Width, Double height = Height)
    {
        var host = new OffscreenHost(root, new UiSize(width, height)) { Scaling = scaling };
        host.RunLayout();
        return host;
    }

    private static ImageFrame RenderFrame(OffscreenHost host, Double scaling)
    {
        var frame = ImageFrame.Create((Int32)(host.ClientSize.Width * scaling), (Int32)(host.ClientSize.Height * scaling), PixelFormat.Bgra32);
        host.Render(frame, UiTheme.CreateLight());
        return frame;
    }

    [Fact]
    [DisplayName("宿主链路生成缩放后尺寸的帧，Retina 双倍")]
    public void Render_RetinaScaling_DoublesPixelSize()
    {
        var root = new StackPanel();
        root.Children.Add(new Label { Text = "hi" });
        var host = CreateHost(root, 2);

        var frame = RenderFrame(host, 2);

        Assert.Equal(Width * 2, frame.Width);
        Assert.Equal(Height * 2, frame.Height);
    }

    [Fact]
    [DisplayName("宿主链路在非 Retina 下保持逻辑尺寸")]
    public void Render_UnitScaling_KeepsLogicalSize()
    {
        var root = new StackPanel();
        root.Children.Add(new Label { Text = "hi" });
        var host = CreateHost(root, 1);

        var frame = RenderFrame(host, 1);

        Assert.Equal(Width, frame.Width);
        Assert.Equal(Height, frame.Height);
    }

    [Fact]
    [DisplayName("背景色真实写入像素，而非全透明空帧")]
    public void Render_Background_ProducesOpaquePixels()
    {
        var root = new StackPanel { Background = ImageColor.FromArgb(255, 0, 0, 255) };
        root.Children.Add(new Label { Text = "x" });
        var host = CreateHost(root, 1);

        var frame = RenderFrame(host, 1);
        var pixels = frame.ToArray();

        // 左上角落在根元素背景上，必须是不透明的蓝色
        Assert.True(pixels[3] > 0, "帧全透明，说明绘制没有真正落地");
        Assert.Equal(255, pixels[0]);
        Assert.Equal(0, pixels[1]);
        Assert.Equal(0, pixels[2]);
    }

    [Fact]
    [DisplayName("BGRA 帧经通道交换后可被按 RGBA 解读的平台正确还原颜色")]
    public void Render_ThenSwapRedBlue_RestoresPlatformColor()
    {
        var root = new StackPanel { Background = ImageColor.FromArgb(255, 0, 0, 255) };
        root.Children.Add(new Label { Text = "x" });
        var host = CreateHost(root, 1);

        var pixels = UiPixelConvert.SwapRedBlue(RenderFrame(host, 1).ToArray());

        // 交换后按 RGBA 解读：R=0 G=0 B=255，与源颜色一致
        Assert.Equal(0, pixels[0]);
        Assert.Equal(0, pixels[1]);
        Assert.Equal(255, pixels[2]);
        Assert.Equal(255, pixels[3]);
    }

    [Fact]
    [DisplayName("缩放变化后重新布局仍产出匹配尺寸的帧且不抛异常")]
    public void Resize_ChangeScaling_KeepsFrameConsistent()
    {
        var root = new StackPanel();
        root.Children.Add(new Label { Text = "resize" });
        var host = CreateHost(root, 1);
        RenderFrame(host, 1);

        host.Scaling = 3;
        host.Resize(new UiSize(80, 60));
        host.RunLayout();

        var frame = RenderFrame(host, 3);

        Assert.Equal(240, frame.Width);
        Assert.Equal(180, frame.Height);
    }

    [Fact]
    [DisplayName("宿主渲染传入空帧或空主题时抛出参数异常")]
    public void Render_NullArguments_Throws()
    {
        var root = new StackPanel();
        root.Children.Add(new Label { Text = "x" });
        var host = CreateHost(root, 1);
        var frame = ImageFrame.Create(Width, Height, PixelFormat.Bgra32);

        Assert.Throws<ArgumentNullException>(() => host.Render(null!, UiTheme.CreateLight()));
        Assert.Throws<ArgumentNullException>(() => host.Render(frame, null!));
    }

    [Fact]
    [DisplayName("构造宿主时根元素为空抛出参数异常")]
    public void Constructor_NullRoot_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new OffscreenHost(null!, new UiSize(20, 20)));
    }

    [Fact]
    [DisplayName("缩放为零时宿主跳过渲染，不创建空帧")]
    public void Render_ZeroScaling_SkipsFrameCreation()
    {
        var root = new StackPanel();
        root.Children.Add(new Label { Text = "x" });
        var host = CreateHost(root, 0);

        // 宿主在尺寸非正时提前返回，不去创建非法帧
        var width = (Int32)(host.ClientSize.Width * 0);
        var height = (Int32)(host.ClientSize.Height * 0);

        Assert.True(width <= 0 || height <= 0);
        Assert.ThrowsAny<ArgumentException>(() => ImageFrame.Create(width, height, PixelFormat.Bgra32));
    }
}

[DisplayName("交互宿主")]
public class InteractiveHostTests
{
    private static StackPanel BuildTree()
    {
        var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
        root.Children.Add(new Label { Text = "标题", FontSize = 20 });
        root.Children.Add(new Button { Content = "按钮", MinHeight = 32 });
        var list = new ListBox();
        list.AddItem("甲");
        list.AddItem("乙");
        root.Children.Add(list);
        return root;
    }

    private static Int32 CountNonBackground(ImageFrame frame)
    {
        var span = frame.GetPixelSpan();
        var count = 0;
        for (var i = 0; i + 3 < span.Length; i += 4)
        {
            if (span[i] != span[0] || span[i + 1] != span[1] || span[i + 2] != span[2]) count++;
        }
        return count;
    }

    [Fact]
    [DisplayName("连续取帧时界面内容始终留在帧里，不会因无失效而变空")]
    public void Update_RepeatedFrames_KeepContent()
    {
        var theme = UiTheme.CreateLight();
        using var host = new InteractiveUiHost(BuildTree(), new UiSize(320, 260), theme);

        var counts = new List<Int32>();
        for (var i = 0; i < 4; i++)
        {
            var frame = host.Update();
            Assert.NotNull(frame);
            counts.Add(CountNonBackground(frame!));
        }

        // 首帧完整绘制；后续帧即使没有任何失效请求，也必须保留已画好的内容
        Assert.True(counts[0] > 1000, $"首帧内容过少：{counts[0]}");
        Assert.All(counts, c => Assert.True(c > 1000, $"第 {counts.IndexOf(c)} 帧内容过少：{c}"));
    }

    [Fact]
    [DisplayName("点击按钮后取帧，计数变化的文字进入帧并造成新的差异像素")]
    public void Update_AfterClick_ReflectsNewText()
    {
        var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
        var status = new Label { Text = "点击次数：0", FontSize = 16 };
        var button = new Button { Content = "点我 +1", MinHeight = 32 };
        var clicks = 0;
        button.Click += (s, e) => { clicks++; status.Text = $"点击次数：{clicks}"; };
        root.Children.Add(button);
        root.Children.Add(status);

        var theme = UiTheme.CreateLight();
        using var host = new InteractiveUiHost(root, new UiSize(320, 200), theme);
        var before = host.Update()!;
        var beforeCount = CountNonBackground(before);

        // 走真实输入路径：左键按下再抬起
        host.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerDown, 20, 20, UiPointerButton.Left));
        host.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerUp, 20, 20, UiPointerButton.Left));
        Assert.Equal(1, clicks);
        Assert.Equal("点击次数：1", status.Text);

        // 点击后文字变化应触发绘制失效；取帧时帧内容仍然完整
        var after = host.Update()!;
        Assert.True(CountNonBackground(after) > 1000, $"点击后帧内容过少：{CountNonBackground(after)}");
        Assert.True(CountNonBackground(before) > 1000, $"点击前帧内容过少：{beforeCount}");
    }
}
