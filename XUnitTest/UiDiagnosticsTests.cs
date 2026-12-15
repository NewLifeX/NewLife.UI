using System.ComponentModel;
using NewLife.Imaging;
using NewLife.UI;
using NewLife.UI.Bridging;
using NewLife.UI.Controls;
using NewLife.UI.Diagnostics;
using NewLife.UI.Hosting;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using Xunit;

namespace XUnitTest;

[DisplayName("诊断快照与输入回放")]
public class UiDiagnosticsTests
{
    [Fact]
    [DisplayName("诊断快照统计元素、布局框与失效标记")]
    public void Capture_CollectsTreeLayoutAndInvalidation()
    {
        var root = new StackPanel();
        root.Children.Add(new Button { Name = "ok", Content = "OK" });
        var host = new OffscreenHost(root, new UiSize(200, 100));
        host.RunLayout();
        root.Children[0].Invalidate(UiInvalidation.Render);

        var snapshot = UiDiagnostics.Capture(root, UiPlatformCapabilities.All);

        Assert.Equal(2, snapshot.ElementCount);
        Assert.Equal(2, snapshot.Boxes.Count);
        Assert.Contains(snapshot.Invalidations, i => i.Name == "ok" && (i.Flags & UiInvalidation.Render) != 0);
        Assert.True(snapshot.Capabilities!.IsAvailable(UiPlatformCapability.Window));
    }

    [Fact]
    [DisplayName("关闭诊断后返回空快照")]
    public void Capture_Disabled_ReturnsEmpty()
    {
        var root = new StackPanel();
        var old = UiDiagnosticsOptions.Enabled;
        try
        {
            UiDiagnosticsOptions.Enabled = false;
            var snapshot = UiDiagnostics.Capture(root);
            Assert.Equal(0, snapshot.ElementCount);
        }
        finally { UiDiagnosticsOptions.Enabled = old; }
    }

    [Fact]
    [DisplayName("输入回放派发事件并驱动宿主重绘")]
    public void Replay_Click_TriggersButton()
    {
        var root = new StackPanel { Padding = new UiThickness(0) };
        var button = new Button { Content = "OK", Width = 100, Height = 40 };
        var clicked = 0;
        button.Click += (_, _) => clicked++;
        root.Children.Add(button);

        var host = new OffscreenHost(root, new UiSize(200, 100));
        host.RunLayout();
        var replay = new UiInputReplay();
        replay.Record(UiInputEvent.Pointer(UiInputEventType.PointerDown, 10, 10, UiPointerButton.Left));
        replay.Record(UiInputEvent.Pointer(UiInputEventType.PointerUp, 10, 10, UiPointerButton.Left));

        var frame = ImageFrame.Create(200, 100, PixelFormat.Bgra32);
        var count = replay.Replay(host, frame, NewLife.UI.Rendering.UiTheme.CreateLight());

        Assert.Equal(2, count);
        Assert.Equal(1, clicked);
    }
}
