using NewLife.Imaging;
using NewLife.UI.Input;
using NewLife.UI.Layout;
using NewLife.UI.Rendering;

namespace NewLife.UI.Hosting;

/// <summary>交互宿主：把界面树、离屏宿主与窗口事件串成一条循环，供各平台窗口共用。
/// 窗口只负责建窗、把指针与键盘原始消息转进来、把算好的帧贴出去，布局与重绘全部由这里驱动，
/// 从而保证 Windows、Linux、macOS 上看到的是同一棵树、同一套外观；
/// 纯绘制失效只重画脏区，并附带脏区像素供平台只回贴变化部分</summary>
public sealed class InteractiveUiHost : IDisposable
{
    private readonly OffscreenHost _host;
    private ImageFrame? _frame;
    private Double _scaling = 1;
    private Boolean _disposed;

    /// <summary>界面根元素</summary>
    public UiElement Root => _host.Root;

    /// <summary>当前绘制主题</summary>
    public UiTheme Theme { get; set; }

    /// <summary>逻辑像素客户区尺寸</summary>
    public UiSize ClientSize => _host.ClientSize;

    /// <summary>当前设备缩放比例</summary>
    public Double Scaling => _scaling;

    /// <summary>上回绘制后需要刷新的逻辑区域；空区域表示整窗</summary>
    public UiRect DirtyRegion { get; private set; } = UiRect.Empty;

    /// <summary>脏区是否可能超出元素自身矩形（圆角、阴影、抗锯齿外扩）。
    /// 为真时平台应整帧回贴，否则可以只回贴 <see cref="DirtyPixels"/></summary>
    public Boolean DirtyUnsafe => _dirtyUnsafe;

    private Boolean _dirtyUnsafe;

    /// <summary>当前持有键盘焦点的元素</summary>
    public UiElement? FocusedElement => _host.FocusedElement;

    /// <summary>实例化交互宿主，首次使用时再探测字体</summary>
    /// <param name="root">界面根元素</param>
    /// <param name="size">客户区尺寸，逻辑像素</param>
    /// <param name="theme">绘制主题，传 null 时使用浅色主题</param>
    public InteractiveUiHost(UiElement root, UiSize size, UiTheme? theme = null)
    {
        _host = new OffscreenHost(root, size);
        Theme = theme ?? UiTheme.CreateLight();
        if (Theme.Fonts == null) Theme.Fonts = UiFontProbe.Detect();
    }

    /// <summary>设置设备缩放比例；比例变化会按新缩放重新布局</summary>
    /// <param name="scaling">设备缩放比例，1.0 表示 96 DPI</param>
    public void SetScaling(Double scaling)
    {
        if (!UiScaling.IsValid(scaling)) scaling = 1;
        if (Math.Abs(_scaling - scaling) < 0.0001) return;

        _scaling = scaling;
        _host.Scaling = scaling;
        _frame = null;
        RequestLayout();
    }

    /// <summary>修改客户区尺寸并重新布局</summary>
    /// <param name="size">新的逻辑像素尺寸</param>
    public void Resize(UiSize size)
    {
        if (size.Width <= 0 || size.Height <= 0) return;

        _frame = null;
        _host.Resize(size);
    }

    /// <summary>请求重新布局</summary>
    public void RequestLayout() => _host.RequestLayout();

    /// <summary>执行布局（如有需要）并刷新一帧像素。
    /// 返回的帧尺寸为逻辑尺寸乘缩放；控件在布局/绘制期间没有发出失效请求时仍会返回帧，
    /// 调用方按 <see cref="DirtyRegion"/> 决定是整帧贴出还是只刷新局部。
    /// 传入 <paramref name="frame"/> 时直接绘制到该帧，保证窗口与宿主共用同一块像素，
    /// 否则窗口手里那份将永远是没有绘制过的空帧</summary>
    /// <param name="frame">调用方持有的目标帧，尺寸不符时会被替换；传 null 使用宿主内部帧</param>
    /// <returns>当前帧；尺寸非法或没有界面时为 null</returns>
    public ImageFrame? Update(ImageFrame? frame = null)
    {
        if (_host.ClientSize.Width <= 0 || _host.ClientSize.Height <= 0) return null;

        var width = Math.Max(1, (Int32)Math.Round(_host.ClientSize.Width * _scaling));
        var height = Math.Max(1, (Int32)Math.Round(_host.ClientSize.Height * _scaling));
        var rebuilt = _frame == null || _frame.Width != width || _frame.Height != height || (frame != null && _frame != frame);
        if (rebuilt)
        {
            _frame = frame != null && frame.Width == width && frame.Height == height ? frame : ImageFrame.Create(width, height, PixelFormat.Bgra32);

            // 新帧没有任何上一帧内容，必须按整窗重绘，否则只有脏区被画到，其余区域留下空白
            _host.RequestRender(_host.Root, UiRect.Empty);
        }

        _host.Update(_frame, Theme);
        DirtyRegion = _host.LastDirtyRegion;

        // 布局变化或帧重建后整窗都可能变，平台必须整帧回贴；只有纯绘制失效才允许局部回贴
        _dirtyUnsafe = rebuilt || _host.LastLayoutChanged || !_host.LastDirtySafe;
        if (_dirtyUnsafe) DirtyRegion = UiRect.Empty;

        return _frame;
    }

    /// <summary>取脏区对应的设备像素，供平台只回贴变化部分；返回 null 表示需要整帧回贴</summary>
    /// <param name="left">脏区左边界，设备像素</param>
    /// <param name="top">脏区上边界，设备像素</param>
    /// <param name="right">脏区右边界，设备像素</param>
    /// <param name="bottom">脏区下边界，设备像素</param>
    /// <returns>按行排列的 BGRA 像素，行跨距为 <paramref name="right"/> - <paramref name="left"/> 的四倍</returns>
    public Byte[]? GetDirtyPixels(out Int32 left, out Int32 top, out Int32 right, out Int32 bottom)
    {
        left = top = right = bottom = 0;
        if (_frame == null || DirtyUnsafe || DirtyRegion.IsEmpty) return null;

        var stride = _frame.Stride;
        var width = _frame.Width;
        var height = _frame.Height;
        var tile = DirtyRegion;
        left = Math.Clamp((Int32)Math.Floor(tile.X * _scaling), 0, width);
        top = Math.Clamp((Int32)Math.Floor(tile.Y * _scaling), 0, height);
        right = Math.Clamp((Int32)Math.Ceiling(tile.Right * _scaling), 0, width);
        bottom = Math.Clamp((Int32)Math.Ceiling(tile.Bottom * _scaling), 0, height);

        // 裁剪后为空或几乎铺满整窗时，整帧回贴更划算
        if (right <= left || bottom <= top) return null;
        if ((right - left) * (bottom - top) > width * height * 9 / 10) return null;

        var rowBytes = (right - left) * 4;
        var pixels = new Byte[rowBytes * (bottom - top)];
        var source = _frame.GetPixelSpan();
        for (var y = top; y < bottom; y++)
        {
            source.Slice(y * stride + left * 4, rowBytes).CopyTo(pixels.AsSpan((y - top) * rowBytes, rowBytes));
        }

        return pixels;
    }

    /// <summary>只取当前帧、不做新一次合成；用于窗口请求重绘时直接贴图</summary>
    /// <returns>最近一次合成的帧，尚未合成时为 null</returns>
    public ImageFrame? CurrentFrame => _frame;

    /// <summary>派发一个输入事件，并按事件是否引起重绘返回是否刷新</summary>
    /// <param name="e">输入事件，坐标为逻辑像素</param>
    /// <returns>命中或聚焦的元素</returns>
    public UiElement? Dispatch(UiInputEvent e)
    {
        if (e == null) return null;

        // 改动控件的可重叠区域（悬停、按下、选中）一律整帧重绘，避免拖影
        if (e.Type is UiInputEventType.PointerDown or UiInputEventType.PointerUp or UiInputEventType.Wheel)
            _host.RequestRender(Root, UiRect.Empty);

        if (e.Type is UiInputEventType.KeyDown or UiInputEventType.KeyUp or UiInputEventType.TextInput)
        {
            if (e.Type == UiInputEventType.KeyDown && e.KeyCode == 9)
            {
                _host.MoveFocus(e.IsShiftDown);
                return _host.FocusedElement;
            }

            var focused = _host.FocusedElement;
            if (focused == null) return null;

            UiInputRouter.RaiseBubble(focused, e);
            return focused;
        }

        return UiInputRouter.Dispatch(Root, e);
    }

    /// <summary>按 Tab 顺序移动焦点</summary>
    /// <param name="backward">是否反向</param>
    /// <returns>新的焦点元素</returns>
    public UiElement? MoveFocus(Boolean backward = false) => _host.MoveFocus(backward);

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _frame = null;
    }
}
