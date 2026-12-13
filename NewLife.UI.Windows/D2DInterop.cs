using System.Runtime.InteropServices;

namespace NewLife.UI.Windows;

/// <summary>Direct2D 最小互操作声明：只覆盖“把 BGRA32 位图贴到窗口”所需的部分。
/// 全部通过 vtable 显式布局声明，避免依赖 COM 互操作生成代码，AOT 下可用</summary>
internal static class D2DInterop
{
    internal const Int32 D2DERR_RECREATE_TARGET = unchecked((Int32)0x8899000C);
    internal const Int32 D2D1_FACTORY_TYPE_SINGLE_THREADED = 0;
    internal const UInt32 D2D1_RENDER_TARGET_TYPE_DEFAULT = 0;
    internal const UInt32 D2D1_RENDER_TARGET_TYPE_SOFTWARE = 1;
    internal const UInt32 D2D1_RENDER_TARGET_TYPE_HARDWARE = 2;
    internal const UInt32 D2D1_RENDER_TARGET_USAGE_NONE = 0;
    internal const UInt32 D2D1_FEATURE_LEVEL_DEFAULT = 0;

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_FACTORY_OPTIONS
    {
        public Int32 DebugLevel;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_PIXEL_FORMAT
    {
        public Int32 Format;
        public Int32 AlphaMode;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_RENDER_TARGET_PROPERTIES
    {
        public UInt32 Type;
        public D2D1_PIXEL_FORMAT PixelFormat;
        public Single DpiX;
        public Single DpiY;
        public UInt32 Usage;
        public UInt32 MinLevel;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_HWND_RENDER_TARGET_PROPERTIES
    {
        public IntPtr Hwnd;
        public D2D1_SIZE_U PixelSize;
        public UInt32 PresentOptions;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_SIZE_U
    {
        public UInt32 Width;
        public UInt32 Height;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_BITMAP_PROPERTIES
    {
        public D2D1_PIXEL_FORMAT PixelFormat;
        public Single DpiX;
        public Single DpiY;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_RECT_U
    {
        public UInt32 Left;
        public UInt32 Top;
        public UInt32 Right;
        public UInt32 Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_POINT_2U
    {
        public UInt32 X;
        public UInt32 Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_RECT_F
    {
        public Single Left;
        public Single Top;
        public Single Right;
        public Single Bottom;
    }

    /// <summary>工厂虚表：方法顺序与 d2d1.h 中 ID2D1Factory 的声明顺序一致</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct FactoryVtbl
    {
        public IntPtr QueryInterface;
        public IntPtr AddRef;
        public IntPtr Release;
        public IntPtr ReloadSystemMetrics;
        public IntPtr GetDesktopDpi;
        public IntPtr CreateRectangleGeometry;
        public IntPtr CreateRoundedRectangleGeometry;
        public IntPtr CreateEllipseGeometry;
        public IntPtr CreateGeometryGroup;
        public IntPtr CreateTransformedGeometry;
        public IntPtr CreatePathGeometry;
        public IntPtr CreateStrokeStyle;
        public IntPtr CreateDrawingStateBlock;
        public IntPtr CreateWicBitmapRenderTarget;
        public IntPtr CreateHwndRenderTarget;
    }

    /// <summary>窗口渲染目标虚表：在 ID2D1RenderTarget 基础上扩展窗口相关方法</summary>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate Int32 CreateHwndRenderTargetDelegate(
        IntPtr self,
        ref D2D1_RENDER_TARGET_PROPERTIES renderTargetProperties,
        ref D2D1_HWND_RENDER_TARGET_PROPERTIES hwndRenderTargetProperties,
        out IntPtr hwndRenderTarget);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate Int32 CreateBitmapDelegate(IntPtr self, D2D1_SIZE_U size, IntPtr source, UInt32 pitch, ref D2D1_BITMAP_PROPERTIES properties, out IntPtr bitmap);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate Int32 CreateBitmapFromMemoryDelegate(IntPtr self, D2D1_SIZE_U size, IntPtr source, UInt32 pitch, ref D2D1_BITMAP_PROPERTIES properties, out IntPtr bitmap);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate Int32 ResizeDelegate(IntPtr self, ref D2D1_SIZE_U size);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate Int32 BeginDrawDelegate(IntPtr self);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate Int32 EndDrawDelegate(IntPtr self, out Int64 tag1, out Int64 tag2);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate void DrawBitmapDelegate(IntPtr self, IntPtr bitmap, ref D2D1_RECT_F destination, Single opacity, Int32 interpolationMode, ref D2D1_RECT_F source);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate Int32 CopyFromMemoryDelegate(IntPtr self, ref D2D1_RECT_U destination, IntPtr source, UInt32 pitch);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate void ClearDelegate(IntPtr self, ref D2D1_COLOR_F color);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate UInt32 ReleaseDelegate(IntPtr self);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate void SetTransformDelegate(IntPtr self, ref D2D1_MATRIX_3X2_F transform);

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_COLOR_F
    {
        public Single R;
        public Single G;
        public Single B;
        public Single A;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct D2D1_MATRIX_3X2_F
    {
        public Single M11;
        public Single M12;
        public Single M21;
        public Single M22;
        public Single M31;
        public Single M32;

        public static D2D1_MATRIX_3X2_F Identity => new() { M11 = 1, M22 = 1 };
    }

    [DllImport("d2d1.dll", ExactSpelling = true)]
    internal static extern Int32 D2D1CreateFactory(Int32 factoryType, ref Guid riid, ref D2D1_FACTORY_OPTIONS options, out IntPtr factory);

    internal static readonly Guid ID2D1Factory = new("06152247-6f50-465a-9245-118bfd3b6007");
}
