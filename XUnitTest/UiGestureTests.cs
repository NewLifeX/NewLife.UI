using System.ComponentModel;
using NewLife.UI;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using Xunit;

namespace XUnitTest;

[DisplayName("手势识别")]
public class GestureTests
{
    private static UiGestureRecognizer Create() => new() { DragThreshold = 4, DoubleClickInterval = 400 };

    [Fact]
    [DisplayName("按下与抬起产生单击")]
    public void Tap_OnDownUp()
    {
        var recognizer = Create();
        var taps = 0;
        recognizer.Tap += (s, e) => taps++;

        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerDown, 10, 10));
        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerUp, 11, 11));

        Assert.Equal(1, taps);
        Assert.False(recognizer.IsPressed);
    }

    [Fact]
    [DisplayName("位移超过阈值进入拖动并在抬起时结束")]
    public void Drag_StartsAfterThreshold()
    {
        var recognizer = Create();
        var started = 0;
        var completed = 0;
        recognizer.DragStarted += (s, e) => started++;
        recognizer.DragCompleted += (s, e) => completed++;

        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerDown, 0, 0));
        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerMove, 20, 0));
        Assert.True(recognizer.IsDragging);
        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerUp, 20, 0));

        Assert.Equal(1, started);
        Assert.Equal(1, completed);
        Assert.False(recognizer.IsDragging);
    }

    [Fact]
    [DisplayName("拖动不产生单击")]
    public void Drag_DoesNotRaiseTap()
    {
        var recognizer = Create();
        var taps = 0;
        recognizer.Tap += (s, e) => taps++;

        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerDown, 0, 0));
        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerMove, 30, 0));
        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerUp, 30, 0));

        Assert.Equal(0, taps);
    }

    [Fact]
    [DisplayName("间隔内两次点击识别为双击且不再重复触发单击")]
    public void DoubleTap_WithinInterval()
    {
        var recognizer = Create();
        var taps = 0;
        var doubles = 0;
        recognizer.Tap += (s, e) => taps++;
        recognizer.DoubleTap += (s, e) => doubles++;

        for (var i = 0; i < 2; i++)
        {
            recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerDown, 10, 10));
            recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerUp, 10, 10));
        }

        Assert.Equal(1, taps);
        Assert.Equal(1, doubles);
    }

    [Fact]
    [DisplayName("指针移出后不再产生点击")]
    public void Leave_CancelsGesture()
    {
        var recognizer = Create();
        var taps = 0;
        recognizer.Tap += (s, e) => taps++;

        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerDown, 10, 10));
        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerLeave, 10, 10));
        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerUp, 10, 10));

        Assert.Equal(0, taps);
    }

    [Fact]
    [DisplayName("重置后不保留按下状态")]
    public void Reset_ClearsState()
    {
        var recognizer = Create();
        recognizer.Process(UiInputEvent.Pointer(UiInputEventType.PointerDown, 0, 0));

        recognizer.Reset();

        Assert.False(recognizer.IsPressed);
        Assert.False(recognizer.IsDragging);
    }
}

[DisplayName("字体探测")]
public class FontProbeTests
{
    [Fact]
    [DisplayName("空路径列表返回空字体集合")]
    public void Load_EmptyPaths_ReturnsNull()
    {
        Assert.Null(NewLife.UI.Rendering.UiFontProbe.Load([], 14, null));
    }

    [Fact]
    [DisplayName("不存在的字体文件被跳过，不抛异常")]
    public void Load_MissingFiles_Skipped()
    {
        var registered = 0;

        var fonts = NewLife.UI.Rendering.UiFontProbe.Load([@"Z:\nonexistent\font.ttf", ""], 14, _ => registered++);

        Assert.Null(fonts);
        Assert.Equal(0, registered);
    }

    [Fact]
    [DisplayName("命中系统字体时逐个回调注册")]
    public void Load_ExistingFont_InvokesRegister()
    {
        var path = @"C:\Windows\Fonts\simhei.ttf";
        if (!File.Exists(path)) return;

        var registered = 0;
        var fonts = NewLife.UI.Rendering.UiFontProbe.Load([path], 14, _ => registered++);

        Assert.NotNull(fonts);
        Assert.Equal(1, registered);
    }
}

[DisplayName("不透明度合成")]
public class OpacityTests
{
    [Fact]
    [DisplayName("不透明度为零的元素不参与绘制")]
    public void ZeroOpacity_IsNotRendered()
    {
        var button = new NewLife.UI.Controls.Button { Content = "A", Opacity = 0 };

        Assert.False(button.IsRenderVisible);
    }

    [Fact]
    [DisplayName("渲染半透明元素不抛异常且保持像素尺寸")]
    public void Render_TranslucentElement_ProducesFrame()
    {
        var root = new NewLife.UI.Controls.StackPanel();
        root.Children.Add(new NewLife.UI.Controls.Label { Text = "半透明", Opacity = 0.5, Background = NewLife.Imaging.Drawing.ImageColor.White });
        var host = new NewLife.UI.Hosting.OffscreenHost(root, new UiSize(120, 40));
        host.RunLayout();

        var frame = NewLife.Imaging.ImageFrame.Create(120, 40, NewLife.Imaging.PixelFormat.Rgba32);
        host.Render(frame, NewLife.UI.Rendering.UiTheme.CreateLight());

        Assert.Equal(120, frame.Width);
    }
}
