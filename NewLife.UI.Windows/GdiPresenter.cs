using System.Runtime.InteropServices;
using NewLife.Imaging;

namespace NewLife.UI.Windows;

/// <summary>GDI 软件呈现器：把已经由 NewLife.Imaging 光栅好的图像帧贴到窗口客户区。
/// 复用内存设备上下文与位图，窗口尺寸与帧尺寸不一致时按客户区裁剪</summary>
public sealed class GdiPresenter : IDisposable
{
    private IntPtr _hdc;
    private IntPtr _hBitmap;
    private IntPtr _hOld;
    private BITMAPINFO _bmi;
    private Int32 _bitmapWidth;
    private Int32 _bitmapHeight;
    private Int32 _bitmapStride;
    private IntPtr _bits;

    /// <summary>目标窗口句柄</summary>
    public IntPtr WindowHandle { get; }

    /// <summary>实例化呈现器</summary>
    /// <param name="windowHandle">窗口句柄</param>
    public GdiPresenter(IntPtr windowHandle)
    {
        WindowHandle = windowHandle;
        _hdc = NativeMethods.CreateCompatibleDC(IntPtr.Zero);
    }

    /// <summary>把帧绘制到窗口</summary>
    /// <param name="frame">图像帧，像素格式必须为 BGRA32 或 RGBA32</param>
    /// <param name="targetDc">目标设备上下文，来自 WM_PAINT 的 HDC</param>
    public unsafe void Present(ImageFrame frame, IntPtr targetDc)
    {
        if (frame == null) throw new ArgumentNullException(nameof(frame));
        if (_hdc == IntPtr.Zero) throw new ObjectDisposedException(nameof(GdiPresenter));
        if (frame.Format != PixelFormat.Bgra32 && frame.Format != PixelFormat.Rgba32)
            throw new NotSupportedException($"GDI presentation requires BGRA32 or RGBA32, got {frame.Format}");

        var rect = new RECT();
        NativeMethods.GetClientRect(WindowHandle, out rect);

        // DIB 自上而下，与 ImageFrame 的行序一致；先按源帧整行拷入共享内存 DIB，
        // 再裁剪到客户区，窗口比帧小也不会因逐行错位而花屏
        EnsureBitmap(frame.Width, frame.Height);
        if (_hBitmap == IntPtr.Zero) return;

        var stride = frame.Stride;
        var rowBytes = frame.Width * 4;
        var swap = frame.Format == PixelFormat.Rgba32;

        // 源行够长、且源与目标跨距一致时整行直拷，否则退化为逐像素换序，避免越界读写
        var direct = !swap && stride == _bitmapStride && stride >= rowBytes;
        fixed (Byte* source = frame.Data.Span)
        {
            var dest = (Byte*)_bits;
            for (var y = 0; y < frame.Height; y++)
            {
                var src = source + y * stride;
                var dst = dest + y * _bitmapStride;
                if (direct)
                {
                    Buffer.MemoryCopy(src, dst, _bitmapStride, rowBytes);
                }
                else
                {
                    for (var x = 0; x < rowBytes; x += 4)
                    {
                        dst[x + 0] = src[x + 2];
                        dst[x + 1] = src[x + 1];
                        dst[x + 2] = src[x + 0];
                        dst[x + 3] = src[x + 3];
                    }
                }
            }
        }

        NativeMethods.BitBlt(targetDc, 0, 0, Math.Min(rect.Width, frame.Width), Math.Min(rect.Height, frame.Height), _hdc, 0, 0, NativeMethods.SRCCOPY);
    }

    /// <summary>释放 GDI 资源</summary>
    public void Dispose()
    {
        if (_hBitmap != IntPtr.Zero)
        {
            if (_hOld != IntPtr.Zero) NativeMethods.SelectObject(_hdc, _hOld);
            NativeMethods.DeleteObject(_hBitmap);
            _hBitmap = IntPtr.Zero;
        }
        if (_hdc != IntPtr.Zero)
        {
            NativeMethods.DeleteDC(_hdc);
            _hdc = IntPtr.Zero;
        }
    }

    private unsafe void EnsureBitmap(Int32 width, Int32 height)
    {
        if (width == _bitmapWidth && height == _bitmapHeight && _hBitmap != IntPtr.Zero) return;

        if (_hBitmap != IntPtr.Zero)
        {
            NativeMethods.SelectObject(_hdc, _hOld);
            NativeMethods.DeleteObject(_hBitmap);
        }

        _bitmapWidth = width;
        _bitmapHeight = height;

        // 32 位 DIB 的每行字节数按 4 字节对齐；帧的行跨距是驱动实现细节，不能假设两者相等
        _bitmapStride = (width * 32 + 31) / 32 * 4;
        _bmi = new BITMAPINFO
        {
            bmiHeader = new BITMAPINFOHEADER
            {
                biSize = (UInt32)Marshal.SizeOf<BITMAPINFOHEADER>(),
                biWidth = width,
                biHeight = -height,
                biPlanes = 1,
                biBitCount = 32,
                biCompression = 0,
            },
        };

        _hBitmap = NativeMethods.CreateDIBSection(_hdc, ref _bmi, 0, out var bits, IntPtr.Zero, 0);
        _hOld = _hBitmap != IntPtr.Zero ? NativeMethods.SelectObject(_hdc, _hBitmap) : IntPtr.Zero;

        // DIBSection 必须使用系统返回的位指针写入，不能按位图句柄当内存地址；
        // 部分环境下 GDI 句柄与映射地址并不相同，直接写句柄会踩坏受保护内存
        _bits = bits;
        if (_hBitmap == IntPtr.Zero || _bits == IntPtr.Zero) _hBitmap = IntPtr.Zero;
    }
}
