using System.Runtime.CompilerServices;
using NewLife.UI.Controls;

namespace NewLife.UI.Input;

/// <summary>命中测试与事件路由。命中取最深的可见元素，事件从命中元素沿父链冒泡，直到被标记为已处理</summary>
public static class UiInputRouter
{
    /// <summary>在界面树中做命中测试</summary>
    /// <param name="root">根元素</param>
    /// <param name="x">窗口逻辑像素横坐标</param>
    /// <param name="y">窗口逻辑像素纵坐标</param>
    /// <returns>命中结果，未命中时返回 null</returns>
    public static UiHitResult? HitTest(UiElement root, Double x, Double y)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));

        return HitTestCore(root, x, y, 0, 0);
    }

    /// <summary>把事件派发给命中的元素，并沿父链冒泡直到被处理或到达根</summary>
    /// <param name="root">根元素</param>
    /// <param name="e">输入事件</param>
    /// <returns>命中的元素，未命中时为 null</returns>
    public static UiElement? Dispatch(UiElement root, UiInputEvent e)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));
        if (e == null) throw new ArgumentNullException(nameof(e));

        var hit = HitTest(root, e.X, e.Y);
        if (hit == null)
        {
            // 指针移出全部元素时，通知上一次悬停的元素离开
            UpdateOver(root, null);
            return null;
        }

        // 悬停与按下态在路由层统一维护，控件只需读取状态，无需各自挂指针事件
        if (e.Type is UiInputEventType.PointerMove or UiInputEventType.PointerEnter or UiInputEventType.PointerDown or UiInputEventType.PointerUp)
            UpdateOver(root, hit.Value.Element);
        if (e.Type == UiInputEventType.PointerDown) SetPressed(hit.Value.Element, true);

        var target = hit.Value.Element;

        // 把命中结果里的局部坐标带进事件，控件无需再换算窗口坐标
        e.LocalX = hit.Value.X;
        e.LocalY = hit.Value.Y;
        e.Source = target;

        if (e.Type == UiInputEventType.PointerDown) FocusOn(target);
        RaiseBubble(target, e);

        // 抬起与离开无论如何都要复位按下态，避免拖动到控件外后一直保持按下
        if (e.Type == UiInputEventType.PointerUp) SetPressed(target, false);

        return target;
    }

    /// <summary>从指定元素开始沿父链冒泡派发，不重新做命中测试；键盘事件使用</summary>
    /// <param name="element">起始元素</param>
    /// <param name="e">输入事件</param>
    /// <returns>事件是否被处理</returns>
    public static Boolean RaiseBubble(UiElement element, UiInputEvent e)
    {
        if (element == null) throw new ArgumentNullException(nameof(element));
        if (e == null) throw new ArgumentNullException(nameof(e));

        for (var current = element; current != null; current = current.Parent)
        {
            if (current is not IInputAware aware) continue;

            foreach (var handler in aware.InputHandlers)
            {
                handler(current, e);
                if (e.Handled) return true;
            }
        }

        return e.Handled;
    }

    // 悬停元素按界面根隔离，多个宿主并存时互不干扰；用弱表避免长期持有界面树
    private static readonly ConditionalWeakTable<UiElement, UiElement?> _overElements = new();

    private static void UpdateOver(UiElement root, UiElement? element)
    {
        _overElements.TryGetValue(root, out var previous);
        if (!ReferenceEquals(previous, element))
        {
            if (previous is InteractiveControl previousControl) previousControl.SetPointerOver(false);
            else if (previous is ListBoxItem previousItem) previousItem.IsPointerOver = false;

            if (element is InteractiveControl control) control.SetPointerOver(true);
            else if (element is ListBoxItem item) item.IsPointerOver = true;
        }

        _overElements.AddOrUpdate(root, element);
    }

    private static void SetPressed(UiElement element, Boolean pressed)
    {
        if (element is InteractiveControl control) control.SetPressed(pressed);
    }

    /// <summary>指针按下时把焦点交给最近的可聚焦祖先，未找到则清除焦点</summary>
    private static void FocusOn(UiElement element)
    {
        for (var current = element; current != null; current = current.Parent)
        {
            if (current is Controls.Control { Focusable: true, IsEnabled: true })
            {
                current.Context?.Focus(current);
                return;
            }
        }

        // 点击空白区域视为放弃焦点
        element.Context?.Focus(null);
    }

    private static UiHitResult? HitTestCore(UiElement element, Double x, Double y, Double offsetX, Double offsetY)
    {
        if (!element.IsRenderVisible) return null;

        var localX = offsetX + element.Bounds.X;
        var localY = offsetY + element.Bounds.Y;
        var rect = new Layout.UiRect(localX, localY, element.Bounds.Width, element.Bounds.Height);
        if (rect.IsEmpty || !rect.Contains(x, y)) return null;

        // 后添加的子元素在上层，倒序查找
        for (var i = element.Children.Count - 1; i >= 0; i--)
        {
            var found = HitTestCore(element.Children[i], x, y, localX, localY);
            if (found != null) return found;
        }

        return new UiHitResult(element, x - localX, y - localY);
    }
}
