using System.ComponentModel;
using NewLife.UI.Controls;
using NewLife.UI.Layout;
using Xunit;

namespace XUnitTest;

[DisplayName("列表虚拟化")]
public class VirtualizationTests
{
    private static ListBox CreateList(Int32 count, Double viewportHeight = 280)
    {
        var list = new ListBox { IsVirtualized = true };
        for (var i = 0; i < count; i++) list.AddItem($"项 {i}");
        list.Measure(new UiSize(200, viewportHeight));
        list.Arrange(new UiRect(0, 0, 200, viewportHeight));
        return list;
    }

    [Fact]
    [DisplayName("只排布可见窗口内的子项，其余为零矩形")]
    public void Arrange_OnlyVisibleItemsHaveBounds()
    {
        var list = CreateList(1000);

        // 280 高、每项 28，可见约 10 项，两端各多算一项
        var visible = 0;
        foreach (var child in list.Children)
        {
            if (child is ListBoxItem item && !item.Bounds.IsEmpty) visible++;
        }

        Assert.InRange(visible, 10, 14);
    }

    [Fact]
    [DisplayName("滚动偏移把窗口移向后面的子项")]
    public void ScrollOffset_MovesWindow()
    {
        var list = CreateList(1000);
        list.ScrollOffset = 28 * 100;

        list.Measure(new UiSize(200, 280));
        list.Arrange(new UiRect(0, 0, 200, 280));

        var target = (ListBoxItem)list.Children[100];
        Assert.False(target.Bounds.IsEmpty);
        Assert.Equal(0, target.Bounds.Y, 3);

        var first = (ListBoxItem)list.Children[0];
        Assert.True(first.Bounds.IsEmpty);
    }

    [Fact]
    [DisplayName("滚动偏移被夹取在合法范围内")]
    public void ScrollOffset_IsClamped()
    {
        var list = CreateList(10, 280);

        list.ScrollOffset = 100000;
        Assert.Equal(Math.Max(0, 280 - 280), list.ScrollOffset);

        list.ScrollOffset = -50;
        Assert.Equal(0, list.ScrollOffset);
    }

    [Fact]
    [DisplayName("滚动到指定项时自动调整偏移")]
    public void ScrollIntoView_UpdatesOffset()
    {
        var list = CreateList(1000);

        list.ScrollIntoView(200);

        Assert.True(list.ScrollOffset > 0);
        Assert.True(list.ScrollOffset <= 28 * 200);
    }

    [Fact]
    [DisplayName("虚拟化列表的测量成本与可见项数量相关")]
    public void Measure_DoesNotTouchAllItems()
    {
        var list = CreateList(100000);

        Assert.Equal(28 * 100000, list.TotalExtent);
        Assert.Equal(280, list.ViewportExtent);
    }
}
