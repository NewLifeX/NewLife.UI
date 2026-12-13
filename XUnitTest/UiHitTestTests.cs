using System.ComponentModel;
using NewLife.UI;
using NewLife.UI.Controls;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using Xunit;

namespace XUnitTest;

[DisplayName("命中与绘制的局部优化")]
public class HitTestOptimizationTests
{
    [Fact]
    [DisplayName("路由命中把局部坐标写入事件")]
    public void Dispatch_SetsLocalCoordinates()
    {
        var root = new Panel { Background = NewLife.Imaging.Drawing.ImageColor.White };
        var label = new Label { Text = "A" };
        root.Children.Add(label);
        var app = new UiApplication(root, new UiSize(200, 200));
        app.UpdateLayout();

        // 标签不是交互控件，指针事件会冒泡到根面板；坐标按命中元素（标签）计算
        var localX = -2d;
        var localY = -2d;
        root.OnInput((s, e) => { localX = e.LocalX; localY = e.LocalY; });

        app.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerMove, 6, 8));

        Assert.Equal(6, localX, 3);
        Assert.Equal(8, localY, 3);
    }

    [Fact]
    [DisplayName("按局部坐标直接算出列表命中索引")]
    public void ListBox_TryGetIndexAt_ReturnsRow()
    {
        var list = new ListBox();
        for (var i = 0; i < 10; i++) list.AddItem($"项 {i}");
        list.Measure(new UiSize(200, 280));
        list.Arrange(new UiRect(0, 0, 200, 280));

        Assert.True(list.TryGetIndexAt(28 * 3 + 5, out var index));
        Assert.Equal(3, index);

        Assert.False(list.TryGetIndexAt(28 * 10 + 5, out _));
        Assert.False(list.TryGetIndexAt(-1, out _));
    }

    [Fact]
    [DisplayName("点击列表项通过局部坐标完成选中")]
    public void PointerUp_SelectsByLocalCoordinate()
    {
        var root = new Panel();
        var list = new ListBox();
        for (var i = 0; i < 5; i++) list.AddItem($"项 {i}");
        root.Children.Add(list);
        var app = new UiApplication(root, new UiSize(200, 300));
        app.UpdateLayout();

        var bounds = list.GetBoundsInWindow();
        var itemY = bounds.Y + 28 * 2 + 4;
        app.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerDown, bounds.X + 10, itemY, UiPointerButton.Left));
        app.Dispatch(UiInputEvent.Pointer(UiInputEventType.PointerUp, bounds.X + 10, itemY, UiPointerButton.Left));

        Assert.Equal("项 2", list.SelectedItem?.Text);    }

    [Fact]
    [DisplayName("虚拟化列表按滚动偏移换算命中索引")]
    public void VirtualizedList_HitTestHonorsScroll()
    {
        var list = new ListBox { IsVirtualized = true };
        for (var i = 0; i < 1000; i++) list.AddItem($"项 {i}");
        list.Measure(new UiSize(200, 280));
        list.Arrange(new UiRect(0, 0, 200, 280));
        list.ScrollOffset = 28 * 100;

        Assert.True(list.TryGetIndexAt(0, out var index));
        Assert.Equal(100, index);
    }
}
