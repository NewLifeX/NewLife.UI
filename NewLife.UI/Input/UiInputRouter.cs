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
        if (hit == null) return null;

        for (var current = hit.Value.Element; current != null; current = current.Parent)
        {
            if (current is not IInputAware aware) continue;

            foreach (var handler in aware.InputHandlers)
            {
                handler(current, e);
                if (e.Handled) return hit.Value.Element;
            }
        }

        return hit.Value.Element;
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
