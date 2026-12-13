namespace NewLife.UI.Input;

/// <summary>手势识别器：把连续指针事件归并成点击、双击与拖动。
/// 识别器不依赖具体平台，Windows/Linux/移动端后端只需把原始指针事件喂进来</summary>
public sealed class UiGestureRecognizer
{
    private const Double DefaultDragThreshold = 4;
    private const Int32 DefaultDoubleClickMs = 400;

    private Boolean _down;
    private Double _downX;
    private Double _downY;
    private Double _lastX;
    private Double _lastY;
    private Int64 _downTicks;
    private Int64 _lastClickTicks;
    private Double _lastClickX;
    private Double _lastClickY;

    /// <summary>超过该位移视为拖动，单位逻辑像素</summary>
    public Double DragThreshold { get; set; } = DefaultDragThreshold;

    /// <summary>双击判定间隔，单位毫秒</summary>
    public Int32 DoubleClickInterval { get; set; } = DefaultDoubleClickMs;

    /// <summary>是否正在拖动</summary>
    public Boolean IsDragging { get; private set; }

    /// <summary>是否处于按下状态</summary>
    public Boolean IsPressed => _down;

    /// <summary>单击完成事件，参数为释放点坐标</summary>
    public event EventHandler<UiGestureEventArgs>? Tap;

    /// <summary>双击完成事件</summary>
    public event EventHandler<UiGestureEventArgs>? DoubleTap;

    /// <summary>拖动开始事件，参数为按下点</summary>
    public event EventHandler<UiGestureEventArgs>? DragStarted;

    /// <summary>拖动进行中事件，参数为当前点</summary>
    public event EventHandler<UiGestureEventArgs>? DragMoved;

    /// <summary>拖动结束事件，参数为释放点</summary>
    public event EventHandler<UiGestureEventArgs>? DragCompleted;

    /// <summary>处理一个指针事件，必要时触发手势事件</summary>
    /// <param name="e">指针事件</param>
    public void Process(UiInputEvent e)
    {
        if (e == null) throw new ArgumentNullException(nameof(e));

        switch (e.Type)
        {
            case UiInputEventType.PointerDown:
                _down = true;
                IsDragging = false;
                _downX = _lastX = e.X;
                _downY = _lastY = e.Y;
                _downTicks = Environment.TickCount64;
                break;

            case UiInputEventType.PointerMove when _down:
                _lastX = e.X;
                _lastY = e.Y;
                if (!IsDragging && Distance(e.X, e.Y, _downX, _downY) > DragThreshold)
                {
                    IsDragging = true;
                    DragStarted?.Invoke(this, Create(e.X, e.Y, _downX, _downY));
                }
                if (IsDragging) DragMoved?.Invoke(this, Create(e.X, e.Y, _downX, _downY));
                break;

            case UiInputEventType.PointerUp when _down:
                _down = false;
                _lastX = e.X;
                _lastY = e.Y;

                if (IsDragging)
                {
                    IsDragging = false;
                    DragCompleted?.Invoke(this, Create(e.X, e.Y, _downX, _downY));
                    break;
                }

                // 抬手位移超过阈值且未进入拖动时视为误触，不产生点击
                if (Distance(e.X, e.Y, _downX, _downY) > DragThreshold) break;

                var now = Environment.TickCount64;
                var args = Create(e.X, e.Y, _downX, _downY);
                if (now - _lastClickTicks <= DoubleClickInterval && Distance(e.X, e.Y, _lastClickX, _lastClickY) <= DragThreshold * 2)
                {
                    _lastClickTicks = 0;
                    DoubleTap?.Invoke(this, args);
                }
                else
                {
                    _lastClickTicks = now;
                    _lastClickX = e.X;
                    _lastClickY = e.Y;
                    Tap?.Invoke(this, args);
                }
                break;

            case UiInputEventType.PointerLeave when _down:
                // 指针移出控件视为放弃本次手势，不产生点击
                _down = false;
                IsDragging = false;
                break;
        }
    }

    /// <summary>重置识别器状态，用于宿主失焦或窗口切换</summary>
    public void Reset()
    {
        _down = false;
        IsDragging = false;
        _lastClickTicks = 0;
    }

    private static Double Distance(Double x1, Double y1, Double x2, Double y2)
    {
        var dx = x1 - x2;
        var dy = y1 - y2;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    private static UiGestureEventArgs Create(Double x, Double y, Double startX, Double startY) => new(x, y, startX, startY);
}

/// <summary>手势事件参数</summary>
public sealed class UiGestureEventArgs : EventArgs
{
    /// <summary>实例化手势事件参数</summary>
    /// <param name="x">当前点横坐标</param>
    /// <param name="y">当前点纵坐标</param>
    /// <param name="startX">起始点横坐标</param>
    /// <param name="startY">起始点纵坐标</param>
    public UiGestureEventArgs(Double x, Double y, Double startX, Double startY)
    {
        X = x;
        Y = y;
        StartX = startX;
        StartY = startY;
    }

    /// <summary>当前点横坐标，窗口逻辑像素</summary>
    public Double X { get; }

    /// <summary>当前点纵坐标，窗口逻辑像素</summary>
    public Double Y { get; }

    /// <summary>起始点横坐标</summary>
    public Double StartX { get; }

    /// <summary>起始点纵坐标</summary>
    public Double StartY { get; }

    /// <summary>横向位移</summary>
    public Double DeltaX => X - StartX;

    /// <summary>纵向位移</summary>
    public Double DeltaY => Y - StartY;
}
