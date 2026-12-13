using System.Runtime.InteropServices;
using NewLife.Imaging;

namespace NewLife.UI.Windows;

/// <summary>Direct2D 呈现器：把 NewLife.Imaging 光栅好的 BGRA32 帧上传为 D2D 位图并合成到窗口。
/// 与 GDI 呈现器共用同一份界面帧，只在“贴图”这一步不同，便于硬件加速与后续 GPU 特效</summary>
public sealed unsafe class Direct2DPresenter : IDisposable
{
    private readonly IntPtr _hwnd;
    private IntPtr _factory;
    private IntPtr _renderTarget;
    private IntPtr _bitmap;
    private Int32 _bitmapWidth;
    private Int32 _bitmapHeight;

    private D2DInterop.CreateHwndRenderTargetDelegate? _createTarget;
    private D2DInterop.CreateBitmapFromMemoryDelegate? _createBitmapFromMemory;
    private D2DInterop.BeginDrawDelegate? _beginDraw;
    private D2DInterop.EndDrawDelegate? _endDraw;
    private D2DInterop.DrawBitmapDelegate? _drawBitmap;
    private D2DInterop.ClearDelegate? _clearTarget;
    private D2DInterop.CopyFromMemoryDelegate? _copyFromMemory;
    private D2DInterop.ResizeDelegate? _resize;

    /// <summary>目标窗口句柄</summary>
    public IntPtr WindowHandle => _hwnd;

    /// <summary>当前是否已成功创建渲染目标</summary>
    public Boolean IsReady => _renderTarget != IntPtr.Zero;

    private Direct2DPresenter(IntPtr windowHandle) => _hwnd = windowHandle;

    /// <summary>尝试创建 Direct2D 呈现器；系统缺少 d2d1.dll 或创建失败时返回 null，调用方回落到 GDI</summary>
    /// <param name="windowHandle">窗口句柄</param>
    /// <returns>呈现器，失败时为 null</returns>
    public static Direct2DPresenter? TryCreate(IntPtr windowHandle)
    {
        if (!WindowsCapabilities.IsWindows || windowHandle == IntPtr.Zero) return null;

        var presenter = new Direct2DPresenter(windowHandle);
        try
        {
            if (presenter.Initialize()) return presenter;
        }
        catch
        {
            // 任何互操作失败都视为不可用，交给 GDI 兜底
        }

        presenter.Dispose();
        return null;
    }

    /// <summary>把帧绘制到窗口</summary>
    /// <param name="frame">图像帧，必须为 BGRA32</param>
    public void Present(ImageFrame frame) => Present(frame, 0, 0, frame?.Width ?? 0, frame?.Height ?? 0);

    /// <summary>把帧的指定区域绘制到窗口，用于脏区局部回贴</summary>
    /// <param name="frame">图像帧，必须为 BGRA32</param>
    /// <param name="left">区域左边界，设备像素</param>
    /// <param name="top">区域上边界，设备像素</param>
    /// <param name="right">区域右边界，设备像素</param>
    /// <param name="bottom">区域下边界，设备像素</param>
    public void Present(ImageFrame frame, Int32 left, Int32 top, Int32 right, Int32 bottom)
    {
        if (frame == null) throw new ArgumentNullException(nameof(frame));
        if (frame.Format != PixelFormat.Bgra32) throw new NotSupportedException($"Direct2D presentation requires BGRA32, got {frame.Format}");
        if (!IsReady) throw new ObjectDisposedException(nameof(Direct2DPresenter));
        if (_copyFromMemory == null) throw new ObjectDisposedException(nameof(Direct2DPresenter));

        // 首次调用时补建渲染目标与位图；之后只在帧尺寸变化时重建，
        // 不再在每帧比较位图尺寸（首次时字段为 0，容易误走空指针路径）
        if (_bitmap == IntPtr.Zero)
        {
            if (!EnsureResources(frame.Width, frame.Height)) return;
        }
        else if (frame.Width != _bitmapWidth || frame.Height != _bitmapHeight)
        {
            if (!EnsureResources(frame.Width, frame.Height)) return;
        }

        var x0 = Math.Clamp(left, 0, frame.Width);
        var y0 = Math.Clamp(top, 0, frame.Height);
        var x1 = Math.Clamp(right, x0, frame.Width);
        var y1 = Math.Clamp(bottom, y0, frame.Height);
        if (x1 <= x0 || y1 <= y0) return;

        var pitch = (UInt32)frame.Stride;
        var rect = new D2DInterop.D2D1_RECT_U { Left = (UInt32)x0, Top = (UInt32)y0, Right = (UInt32)x1, Bottom = (UInt32)y1 };

        // 只上传变化区域：CopyFromMemory 按帧行跨距读源像素，局部上传省掉整帧显存拷贝
        fixed (Byte* source = frame.Data.Span)
        {
            var origin = source + y0 * frame.Stride + x0 * 4;
            if (_copyFromMemory(_bitmap, ref rect, (IntPtr)origin, pitch) < 0) return;
        }

        if (_beginDraw!(_renderTarget) < 0) return;

        // 界面帧按不透明输出，使用“忽略 Alpha”合成模式，避免未预乘像素发灰；
        // 目标矩形按 DIP 给出，窗口尺寸变化后也要跟着重建，否则贴图落在旧尺寸上显示空白
        NativeMethods.GetClientRect(_hwnd, out var clientRect);
        var width = Math.Min(x1, clientRect.Width);
        var height = Math.Min(y1, clientRect.Height);
        if (width <= x0 || height <= y0)
        {
            _endDraw!(_renderTarget, out _, out _);
            return;
        }

        // 整帧回贴时先把目标铺满客户区底色：窗口尺寸比帧大（或刚 resize）时，
        // 帧外区域不能留着上一帧像素，否则会看到残影
        var fullFrame = x0 <= 0 && y0 <= 0 && x1 >= frame.Width && y1 >= frame.Height;
        if (fullFrame && clientRect.Width > 0 && clientRect.Height > 0 && _clearTarget != null)
        {
            // 用帧左上角像素作清屏色，与主题底色一致，避免露出异色边
            var background = frame.GetPixelSpan();
            var color = background.Length >= 4
                ? new D2DInterop.D2D1_COLOR_F { R = background[2] / 255f, G = background[1] / 255f, B = background[0] / 255f, A = 1f }
                : new D2DInterop.D2D1_COLOR_F { A = 1f };
            _clearTarget(_renderTarget, ref color);
        }

        var area = new D2DInterop.D2D1_RECT_F { Left = x0, Top = y0, Right = width, Bottom = height };
        _drawBitmap!(_renderTarget, _bitmap, ref area, 1f, 1, ref area);

        if (_endDraw!(_renderTarget, out _, out _) == D2DInterop.D2DERR_RECREATE_TARGET) Recreate();
    }

    /// <summary>释放全部 COM 对象</summary>
    public void Dispose()
    {
        ReleaseBitmap();
        ReleaseCom(ref _renderTarget);
        ReleaseCom(ref _factory);
    }

    private Boolean Initialize()
    {
        var options = default(D2DInterop.D2D1_FACTORY_OPTIONS);
        var iid = D2DInterop.ID2D1Factory;
        if (D2DInterop.D2D1CreateFactory(D2DInterop.D2D1_FACTORY_TYPE_SINGLE_THREADED, ref iid, ref options, out _factory) < 0 || _factory == IntPtr.Zero)
            return false;

        BindFactoryMethods(_factory);
        return CreateTarget();
    }

    /// <summary>按 vtable 偏移取出工厂方法，避免启用 COM 互操作生成代码，AOT 下同样可用</summary>
    private void BindFactoryMethods(IntPtr factory)
    {
        var vtbl = *(IntPtr**)factory;
        _createTarget = Marshal.GetDelegateForFunctionPointer<D2DInterop.CreateHwndRenderTargetDelegate>(vtbl[14]);
    }

    private Boolean CreateTarget()
    {
        if (_createTarget == null) return false;

        // 客户区像素尺寸每次建目标时重新读取；监听 WM_SIZE 之前窗口尺寸可能已经变化，不能缓存初值
        NativeMethods.GetClientRect(_hwnd, out var rect);
        var size = new D2DInterop.D2D1_SIZE_U
        {
            Width = (UInt32)Math.Max(1, rect.Width),
            Height = (UInt32)Math.Max(1, rect.Height),
        };
        var properties = new D2DInterop.D2D1_RENDER_TARGET_PROPERTIES
        {
            Type = D2DInterop.D2D1_RENDER_TARGET_TYPE_DEFAULT,
            PixelFormat = new D2DInterop.D2D1_PIXEL_FORMAT { Format = 87 /* DXGI_FORMAT_B8G8R8A8_UNORM */, AlphaMode = 1 /* IGNORE */ },
            DpiX = 96,
            DpiY = 96,
            Usage = D2DInterop.D2D1_RENDER_TARGET_USAGE_NONE,
            MinLevel = D2DInterop.D2D1_FEATURE_LEVEL_DEFAULT,
        };
        var hwndProperties = new D2DInterop.D2D1_HWND_RENDER_TARGET_PROPERTIES
        {
            Hwnd = _hwnd,
            PixelSize = size,
            PresentOptions = 0,
        };

        var hr = _createTarget(_factory, ref properties, ref hwndProperties, out _renderTarget);
        if (hr < 0 || _renderTarget == IntPtr.Zero) return false;

        BindTargetMethods(_renderTarget);
        return true;
    }

    private void BindTargetMethods(IntPtr target)
    {
        // 渲染目标虚表：ID2D1Resource 占前 3 位，CreateBitmap 在 CreateResourceBitmap 之后，
        // CreateBitmapFromMemory 紧随 CreateBitmap；BeginDraw/EndDraw/DrawBitmap 按 ID2D1RenderTarget 声明顺序排列
        var vtbl = *(IntPtr**)target;
        _resize = Marshal.GetDelegateForFunctionPointer<D2DInterop.ResizeDelegate>(vtbl[4]);
        _createBitmapFromMemory = Marshal.GetDelegateForFunctionPointer<D2DInterop.CreateBitmapFromMemoryDelegate>(vtbl[9]);
        _beginDraw = Marshal.GetDelegateForFunctionPointer<D2DInterop.BeginDrawDelegate>(vtbl[15]);
        _endDraw = Marshal.GetDelegateForFunctionPointer<D2DInterop.EndDrawDelegate>(vtbl[16]);
        _drawBitmap = Marshal.GetDelegateForFunctionPointer<D2DInterop.DrawBitmapDelegate>(vtbl[23]);
        _clearTarget = Marshal.GetDelegateForFunctionPointer<D2DInterop.ClearDelegate>(vtbl[12]);
    }

    private Boolean EnsureResources(Int32 width, Int32 height)
    {
        if (_renderTarget == IntPtr.Zero && !CreateTarget()) return false;
        if (_createBitmapFromMemory == null || _copyFromMemory == null) return false;

        if (width != (Int32)_bitmapWidth || height != (Int32)_bitmapHeight)
        {
            // 位图按帧尺寸重建；渲染目标跟随客户区一起调整，窗口缩小后目标比帧大也不会让贴图落在旧区域
            NativeMethods.GetClientRect(_hwnd, out var clientRect);
            var targetSize = new D2DInterop.D2D1_SIZE_U
            {
                Width = (UInt32)Math.Max(1, clientRect.Width),
                Height = (UInt32)Math.Max(1, clientRect.Height),
            };
            _resize?.Invoke(_renderTarget, ref targetSize);
            ReleaseBitmap();
            _bitmapWidth = width;
            _bitmapHeight = height;
        }

        if (_bitmap != IntPtr.Zero) return true;

        var size2 = new D2DInterop.D2D1_SIZE_U { Width = (UInt32)width, Height = (UInt32)height };
        var properties = new D2DInterop.D2D1_BITMAP_PROPERTIES
        {
            PixelFormat = new D2DInterop.D2D1_PIXEL_FORMAT { Format = 87, AlphaMode = 1 },
            DpiX = 96,
            DpiY = 96,
        };
        _createBitmapFromMemory!(_renderTarget, size2, IntPtr.Zero, 0, ref properties, out _bitmap);
        return _bitmap != IntPtr.Zero;
    }

    private void Recreate()
    {
        ReleaseBitmap();
        ReleaseCom(ref _renderTarget);
        CreateTarget();
    }

    private void ReleaseBitmap()
    {
        ReleaseCom(ref _bitmap);
        _bitmapWidth = 0;
        _bitmapHeight = 0;
    }

    private static void ReleaseCom(ref IntPtr pointer)
    {
        if (pointer == IntPtr.Zero) return;

        var vtbl = *(IntPtr**)pointer;
        var release = Marshal.GetDelegateForFunctionPointer<D2DInterop.ReleaseDelegate>(vtbl[2]);
        release(pointer);
        pointer = IntPtr.Zero;
    }
}
