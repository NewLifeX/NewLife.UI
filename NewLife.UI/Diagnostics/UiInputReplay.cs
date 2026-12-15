using NewLife.UI.Hosting;
using NewLife.UI.Input;

namespace NewLife.UI.Diagnostics;

/// <summary>输入事件回放器：把已记录的输入事件按顺序送进界面宿主，用于自动化与回归</summary>
public sealed class UiInputReplay
{
    private readonly List<UiInputEvent> _events = [];

    /// <summary>已记录事件数</summary>
    public Int32 Count => _events.Count;

    /// <summary>记录一条事件</summary>
    /// <param name="e">输入事件</param>
    public void Record(UiInputEvent e)
    {
        if (e == null) throw new ArgumentNullException(nameof(e));
        _events.Add(e);
    }

    /// <summary>把事件按顺序派发给宿主并重新渲染</summary>
    /// <param name="host">离屏宿主</param>
    /// <param name="frame">输出帧</param>
    /// <param name="theme">主题</param>
    /// <returns>回放事件数</returns>
    public Int32 Replay(OffscreenHost host, NewLife.Imaging.ImageFrame frame, Rendering.UiTheme theme)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        if (frame == null) throw new ArgumentNullException(nameof(frame));
        if (theme == null) throw new ArgumentNullException(nameof(theme));

        foreach (var e in _events)
        {
            if (e.Type is UiInputEventType.PointerDown or UiInputEventType.PointerUp or UiInputEventType.PointerMove or UiInputEventType.Wheel)
                UiInputRouter.Dispatch(host.Root, e);
            else if (e.Type is UiInputEventType.KeyDown or UiInputEventType.KeyUp or UiInputEventType.TextInput)
            {
                var focused = host.FocusedElement;
                if (focused != null) UiInputRouter.RaiseBubble(focused, e);
            }
            host.RunLayout();
            host.Render(frame, theme);
        }

        return _events.Count;
    }

    /// <summary>清空已记录事件</summary>
    public void Clear() => _events.Clear();
}
