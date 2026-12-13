using System.ComponentModel;
using NewLife.UI;
using NewLife.UI.Controls;
using NewLife.UI.Hosting;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using Xunit;

namespace XUnitTest;

[DisplayName("文本输入框编辑")]
public class TextBoxTests
{
    private static TextBox Create(Int32 width = 120)
    {
        var box = new TextBox { Text = "abcdef", MinWidth = width };
        box.Measure(new UiSize(width, 32));
        box.Arrange(new UiRect(0, 0, width, 32));
        return box;
    }

    [Fact]
    [DisplayName("在光标处插入文本并把光标移到插入内容之后")]
    public void InsertText_MovesCaret()
    {
        var box = Create();
        box.MoveCaret(-3);

        box.InsertText("XY");

        Assert.Equal("abcXYdef", box.Text);
        Assert.Equal(5, box.CaretIndex);
    }

    [Fact]
    [DisplayName("有选区时插入文本替换选区")]
    public void InsertText_ReplacesSelection()
    {
        var box = Create();
        box.SelectAll();

        box.InsertText("z");

        Assert.Equal("z", box.Text);
        Assert.Equal("", box.DeleteSelection());
    }

    [Fact]
    [DisplayName("退格在开头不做任何事，越界删除不抛异常")]
    public void Backspace_AtStart_IsNoOp()
    {
        var box = Create();
        box.SelectAll();
        box.DeleteSelection();

        Assert.Equal("", box.Text);
        Assert.Equal(0, box.CaretIndex);

        // 空文本上继续退格与删除都不应抛异常或改变内容
        box.Backspace();
        box.Delete();

        Assert.Equal("", box.Text);
        Assert.Equal(0, box.CaretIndex);
    }

    [Fact]
    [DisplayName("光标索引超出文本长度时自动夹取")]
    public void CaretIndex_IsClamped()
    {
        var box = Create();

        box.CaretIndex = 999;
        Assert.Equal(6, box.CaretIndex);

        box.CaretIndex = -5;
        Assert.Equal(0, box.CaretIndex);
    }

    [Fact]
    [DisplayName("只读输入框拒绝文本修改")]
    public void InsertText_ReadOnly_IsIgnored()
    {
        var box = Create();
        box.IsReadOnly = true;

        box.InsertText("x");

        Assert.Equal("abcdef", box.Text);
    }

    [Fact]
    [DisplayName("按横坐标定位光标取最近的字符边界")]
    public void CaretIndexFromX_SnapsToBoundary()
    {
        var box = Create();
        var charWidth = box.MeasureChar('a');

        Assert.Equal(0, box.CaretIndexFromX(0));

        // 字符宽度是 14 * 0.55 = 7.7，落点先加滚动偏移再与半字宽比较，按区间取最近的边界
        var half = charWidth / 2;
        Assert.Equal(1, box.CaretIndexFromX(charWidth + half - 0.1));
        Assert.Equal(2, box.CaretIndexFromX(charWidth + half + 0.1));
        Assert.Equal(6, box.CaretIndexFromX(charWidth * 100));
    }
}

[DisplayName("布局：拉伸与停靠")]
public class LayoutExtraTests
{
    [Fact]
    [DisplayName("横向堆叠按 Grow 权重瓜分剩余空间")]
    public void StackPanel_GrowSharesSpareSpace()
    {
        var panel = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 0 };
        var fixedChild = new Button { Content = "A", Grow = 0 };
        var growChild = new Button { Content = "B", Grow = 1 };
        panel.Children.Add(fixedChild);
        panel.Children.Add(growChild);

        // 按钮在可用宽度有限时会铺满，因此先按无限宽度测量得到内容宽度，再按 400 排布
        panel.Measure(UiSize.Infinite);
        var fixedWidth = fixedChild.DesiredSize.Width;
        var growWidth = growChild.DesiredSize.Width;
        panel.Arrange(new UiRect(0, 0, 400, 100));

        var spare = 400 - fixedWidth - growWidth;
        Assert.Equal(fixedWidth, fixedChild.Bounds.Width);
        Assert.Equal(growWidth + spare, growChild.Bounds.Width);
        Assert.Equal(400, fixedChild.Bounds.Width + growChild.Bounds.Width);
        Assert.Equal(fixedChild.Bounds.Width, growChild.Bounds.X);
    }

    [Fact]
    [DisplayName("停靠面板按上左下顺序切分，填充元素吃掉剩余区域")]
    public void DockPanel_SplitsEdges()
    {
        var panel = new DockPanel();
        var top = new Button { Content = "T", Dock = UiDock.Top };
        var left = new Button { Content = "L", Dock = UiDock.Left };
        var fill = new Button { Content = "F" };
        panel.Children.Add(top);
        panel.Children.Add(left);
        panel.Children.Add(fill);

        panel.Measure(new UiSize(200, 100));
        panel.Arrange(new UiRect(0, 0, 200, 100));

        Assert.Equal(0, top.Bounds.Y);
        Assert.Equal(200, top.Bounds.Width);
        Assert.Equal(top.Bounds.Bottom, left.Bounds.Y);
        Assert.Equal(0, left.Bounds.X);
        Assert.Equal(left.Bounds.Right, fill.Bounds.X);
        Assert.Equal(200, fill.Bounds.Right);
        Assert.Equal(100, fill.Bounds.Bottom);
    }

    [Fact]
    [DisplayName("网格测量最后一行不满列数时也计入高度")]
    public void Grid_MeasureCountsPartialLastRow()
    {
        var grid = new Grid { Columns = 2 };
        for (var i = 0; i < 3; i++) grid.Children.Add(new Button { Content = "X" });

        var size = grid.Measure(new UiSize(200, 100));

        Assert.Equal(64, size.Height);
    }

    [Fact]
    [DisplayName("对话框为内容预留标题栏高度并下移内容")]
    public void Dialog_ReservesTitleBar()
    {
        var dialog = new Dialog { Title = "T", TitleHeight = 40 };
        var body = new Button { Content = "B" };
        dialog.Children.Add(body);

        dialog.Measure(new UiSize(200, 200));
        dialog.Arrange(new UiRect(0, 0, 200, 200));

        Assert.Equal(40, body.Bounds.Y);
        Assert.Equal(160, body.Bounds.Height);
    }
}

[DisplayName("焦点与键盘路由")]
public class FocusTests
{
    private static (OffscreenHost Host, Button First, Button Second) CreateHost()
    {
        var root = new StackPanel { Spacing = 0 };
        var first = new Button { Content = "A" };
        var second = new Button { Content = "B" };
        root.Children.Add(first);
        root.Children.Add(second);

        var host = new OffscreenHost(root, new UiSize(200, 200));
        host.RunLayout();
        return (host, first, second);
    }

    [Fact]
    [DisplayName("Tab 在可聚焦控件之间顺序移动焦点")]
    public void MoveFocus_CyclesFocusable()
    {
        var (host, first, second) = CreateHost();

        Assert.Same(first, host.MoveFocus());
        Assert.Same(second, host.MoveFocus());
        Assert.Same(first, host.MoveFocus());
    }

    [Fact]
    [DisplayName("反向 Tab 从末尾开始")]
    public void MoveFocus_Backward_StartsAtLast()
    {
        var (host, _, second) = CreateHost();

        Assert.Same(second, host.MoveFocus(true));
    }

    [Fact]
    [DisplayName("禁用控件不参与焦点导航")]
    public void MoveFocus_SkipsDisabled()
    {
        var (host, first, second) = CreateHost();
        second.IsEnabled = false;

        host.MoveFocus();
        host.MoveFocus();

        Assert.Same(first, host.FocusedElement);
    }

    [Fact]
    [DisplayName("指针按下把焦点交给控件，点击空白清除焦点")]
    public void PointerDown_TransfersFocus()
    {
        var (host, _, second) = CreateHost();
        var app = new UiApplication(host.Root, new UiSize(200, 200));

        app.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerDown, 5, 40, UiPointerButton.Left));
        Assert.Same(second, app.FocusedElement);

        app.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerDown, 150, 150, UiPointerButton.Left));
        Assert.Null(app.FocusedElement);
    }

    [Fact]
    [DisplayName("键盘事件发给焦点元素并向上冒泡")]
    public void KeyEvent_GoesToFocusedElement()
    {
        var root = new StackPanel { Spacing = 0 };
        var first = new Button { Content = "A" };
        root.Children.Add(first);
        root.Children.Add(new Button { Content = "B" });

        // 界面上下文与焦点作用域必须是同一个宿主，否则键盘事件找不到焦点元素
        var app = new UiApplication(root, new UiSize(200, 200));
        app.UpdateLayout();
        app.Focus(first);

        var received = false;
        first.OnInput((s, e) => received = e.Type == UiInputEventType.KeyDown && e.KeyCode == 65);

        app.Dispatch(UiInputEvent.Key(UiInputEventType.KeyDown, 65));

        Assert.True(received);
    }

    [Fact]
    [DisplayName("没有焦点时键盘事件被丢弃")]
    public void KeyEvent_WithoutFocus_IsIgnored()
    {
        var (host, _, _) = CreateHost();
        var app = new UiApplication(host.Root, new UiSize(200, 200));

        Assert.Null(app.Dispatch(UiInputEvent.Key(UiInputEventType.KeyDown, 65)));
    }

    [Fact]
    [DisplayName("指针移入移出维护悬停态")]
    public void PointerMove_UpdatesHoverState()
    {
        var (host, first, second) = CreateHost();
        var app = new UiApplication(host.Root, new UiSize(200, 200));

        app.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerMove, 5, 5));
        Assert.True(first.IsPointerOver);

        app.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerMove, 5, 40));
        Assert.False(first.IsPointerOver);
        Assert.True(second.IsPointerOver);
    }

    [Fact]
    [DisplayName("按下后抬起复位按下态")]
    public void PointerDownUp_ResetsPressed()
    {
        var (host, first, _) = CreateHost();
        var app = new UiApplication(host.Root, new UiSize(200, 200));

        app.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerDown, 5, 5, UiPointerButton.Left));
        Assert.True(first.IsPressed);

        app.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerUp, 5, 5, UiPointerButton.Left));
        Assert.False(first.IsPressed);
    }
}

[DisplayName("脏区重绘")]
public class DirtyRegionTests
{
    [Fact]
    [DisplayName("布局失效把脏区扩为整窗")]
    public void LayoutInvalidation_ClearsDirtyRegion()
    {
        var root = new StackPanel();
        var host = new OffscreenHost(root, new UiSize(100, 100));

        host.RequestRender(root, new UiRect(10, 10, 20, 20));
        Assert.False(host.DirtyRegion.IsEmpty);

        host.RequestInvalidate(root, UiInvalidation.Measure);
        Assert.True(host.DirtyRegion.IsEmpty);
        Assert.True(host.LayoutRequested);
    }

    [Fact]
    [DisplayName("绘制失效按元素窗口矩形累积并取并集")]
    public void RenderInvalidation_AccumulatesUnion()
    {
        var root = new StackPanel();
        var button = new Button { Content = "A" };
        root.Children.Add(button);
        var host = new OffscreenHost(root, new UiSize(200, 200));
        host.RunLayout();

        host.RequestInvalidate(button, UiInvalidation.Render);
        var rect = host.DirtyRegion;

        Assert.False(rect.IsEmpty);
        Assert.Equal(button.GetBoundsInWindow().Width, rect.Width);
    }

    [Fact]
    [DisplayName("尺寸未知的元素失效退化为整窗重绘")]
    public void RenderInvalidation_UnknownBounds_FallsBackToFullWindow()
    {
        var root = new StackPanel();
        root.Children.Add(new Button { Content = "A" });
        var host = new OffscreenHost(root, new UiSize(200, 200));
        host.RunLayout();

        // 尚未排布的元素拿不到窗口矩形，按局部脏区累积会把残留像素留在屏幕上，必须退化成整窗
        var detached = new Button { Content = "B" };
        host.RequestInvalidate(detached, UiInvalidation.Render);

        Assert.True(host.DirtyRegion.IsEmpty);
        Assert.True(host.RenderRequested);
    }

    [Fact]
    [DisplayName("纯绘制失效只重绘脏区，布局变化则整窗重绘")]
    public void Update_PureRenderChange_KeepsDirtyRegion()
    {
        var root = new StackPanel();
        var button = new Button { Content = "A" };
        root.Children.Add(button);
        var host = new OffscreenHost(root, new UiSize(200, 200));

        // 直接排布，确保后续只出现绘制失效（宿主构造时并不自动布局）
        host.RunLayout();

        var frame = NewLife.Imaging.ImageFrame.Create(200, 200, NewLife.Imaging.PixelFormat.Bgra32);
        var theme = NewLife.UI.Rendering.UiTheme.CreateLight();


        // 仅悬停导致的重绘：不重新布局，脏区只含该按钮
        host.RequestInvalidate(button, UiInvalidation.Render);
        host.Update(frame, theme);
        Assert.False(host.LastLayoutChanged);
        Assert.False(host.LastDirtyRegion.IsEmpty);
        Assert.Equal(button.GetBoundsInWindow().Width, host.LastDirtyRegion.Width);
        Assert.True(host.LastDirtySafe);

        // 请求布局后再次更新：位置可能变化，整窗重绘
        host.RequestLayout();
        host.Update(frame, theme);
        Assert.True(host.LastLayoutChanged);
        Assert.True(host.LastDirtyRegion.IsEmpty);
    }
}

[DisplayName("布局坐标系")]
public class LayoutCoordinateTests
{
    [Fact]
    [DisplayName("嵌套容器的子元素坐标相对各自父级，逐层累加后才是窗口坐标")]
    public void NestedContainers_KeepParentRelativeBounds()
    {
        var root = new StackPanel { Padding = new UiThickness(20) };
        var inner = new StackPanel { Padding = new UiThickness(10) };
        var button = new Button { Content = "B", MinHeight = 36 };
        inner.Children.Add(button);
        root.Children.Add(inner);
        root.Children.Add(new Label { Text = "after", FontSize = 14 });

        root.Measure(new UiSize(400, 400));
        root.Arrange(new UiRect(0, 0, 400, 400));

        // 各层只记录相对父级的偏移，不会把父级偏移重复累加进来
        Assert.Equal(20, inner.Bounds.Y);
        Assert.Equal(10, button.Bounds.Y);
        Assert.Equal(20 + 10, button.GetBoundsInWindow().Y);

        // 兄弟元素紧接在嵌套容器之后，不被嵌套容器的内部偏移影响
        var after = root.Children[1] as Control;
        Assert.NotNull(after);
        Assert.Equal(inner.Bounds.Bottom, after!.Bounds.Y);
    }

    [Fact]
    [DisplayName("横排容器把剩余宽度传给子元素，末尾按钮不撑满整行")]
    public void HorizontalStackPanel_PassesRemainingWidth()
    {
        var row = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 10 };
        row.Children.Add(new Label { Text = "标题", FontSize = 14 });
        var button = new Button { Content = "按钮", MinHeight = 32 };
        row.Children.Add(button);

        row.Measure(new UiSize(300, 100));
        row.Arrange(new UiRect(0, 0, 300, 100));

        // 按钮按内容取宽，不被容器剩余宽度撑满
        Assert.True(button.Bounds.Width < 300, $"按钮宽度 {button.Bounds.Width} 不应撑满整行");
        Assert.True(button.Bounds.Width >= 24, "按钮宽度至少应容纳内边距");
    }
}
