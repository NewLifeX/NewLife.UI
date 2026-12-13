using System.Runtime.InteropServices;

namespace NewLife.UI.Android;

/// <summary>Android JNI 最小互操作声明：只覆盖构建 Surface 呈现所需的部分。
/// 使用 libandroid 或 libart 导出的 JNI 接口，不依赖 Android.Runtime，因此桌面 TFM 下也能编译</summary>
public static unsafe class Jni
{
    private const String AndroidLib = "libandroid.so";
    private const String ArtLib = "libart.so";

    /// <summary>当前进程内是否存在 JVM；桌面环境下为 false，移动后端据此判断是否可用</summary>
    public static Boolean IsAvailable => TryGetEnv(out _);
    [DllImport(AndroidLib, EntryPoint = "ANativeWindow_fromSurface", ExactSpelling = true)]
    private static extern IntPtr NativeWindowFromSurface(IntPtr env, IntPtr surface);

    [DllImport(AndroidLib, EntryPoint = "ANativeWindow_release", ExactSpelling = true)]
    private static extern void NativeWindowRelease(IntPtr window);

    [DllImport(AndroidLib, EntryPoint = "ANativeWindow_setBuffersGeometry", ExactSpelling = true)]
    private static extern Int32 NativeWindowSetBuffersGeometry(IntPtr window, Int32 width, Int32 height, Int32 format);

    [DllImport(ArtLib, EntryPoint = "JNI_GetCreatedJavaVMs", ExactSpelling = true)]
    private static extern Int32 GetCreatedJavaVms(out IntPtr vm, Int32 size, out Int32 count);

    /// <summary>从 Surface 对象取得原生窗口；调用方负责在结束时调用 <see cref="ReleaseNativeWindow"/></summary>
    /// <param name="env">JNI 环境指针</param>
    /// <param name="surface">android.view.Surface 的 jobject</param>
    /// <returns>原生窗口指针，失败时为 0</returns>
    public static IntPtr FromSurface(IntPtr env, IntPtr surface)
    {
        if (env == IntPtr.Zero || surface == IntPtr.Zero) return IntPtr.Zero;

        try
        {
            return NativeWindowFromSurface(env, surface);
        }
        catch (DllNotFoundException)
        {
            return IntPtr.Zero;
        }
        catch (EntryPointNotFoundException)
        {
            return IntPtr.Zero;
        }
    }

    /// <summary>释放原生窗口引用</summary>
    /// <param name="window">原生窗口指针</param>
    public static void ReleaseNativeWindow(IntPtr window)
    {
        if (window == IntPtr.Zero) return;

        try
        {
            NativeWindowRelease(window);
        }
        catch (DllNotFoundException)
        {
        }
        catch (EntryPointNotFoundException)
        {
        }
    }

    /// <summary>设置原生窗口的缓冲尺寸与像素格式；格式 1 为 WINDOW_FORMAT_RGBA_8888</summary>
    /// <param name="window">原生窗口指针</param>
    /// <param name="width">宽度</param>
    /// <param name="height">高度</param>
    /// <returns>0 表示成功</returns>
    public static Int32 SetBuffersGeometry(IntPtr window, Int32 width, Int32 height)
    {
        if (window == IntPtr.Zero) return -1;

        try
        {
            return NativeWindowSetBuffersGeometry(window, width, height, 1);
        }
        catch (DllNotFoundException)
        {
            return -1;
        }
        catch (EntryPointNotFoundException)
        {
            return -1;
        }
    }

    /// <summary>尝试取当前进程的 JavaVM；桌面环境下返回 false</summary>
    /// <param name="vm">虚拟机指针</param>
    /// <returns>取得 JVM 时为真</returns>
    public static Boolean TryGetCreatedVm(out IntPtr vm)
    {
        vm = IntPtr.Zero;
        if (!IsAndroid) return false;

        try
        {
            return GetCreatedJavaVms(out vm, 1, out var count) == 0 && count > 0;
        }
        catch (DllNotFoundException)
        {
            return false;
        }
        catch (EntryPointNotFoundException)
        {
            return false;
        }
    }

    /// <summary>取当前线程的 JNI 环境</summary>
    /// <param name="env">JNI 环境指针</param>
    /// <returns>取得环境时为真</returns>
    public static Boolean TryGetEnv(out IntPtr env)
    {
        env = IntPtr.Zero;
        if (!TryGetCreatedVm(out var vm) || vm == IntPtr.Zero) return false;

        // JNIInvokeInterface：DestroyJavaVM/AttachCurrentThread/DetachCurrentThread/GetEnv，GetEnv 位于第 6 个 SLOT
        var vtbl = *(IntPtr**)vm;
        var getEnv = (delegate* unmanaged[Cdecl]<IntPtr, IntPtr, Int32, Int32>)vtbl[6];
        var result = IntPtr.Zero;
        var hr = getEnv(vm, (IntPtr)(&result), 0x00010006 /* JNI_VERSION_1_6 */);
        env = result;
        return hr == 0;
    }

    /// <summary>当前是否运行在 Android 上</summary>
    public static Boolean IsAndroid =>
        RuntimeInformation.IsOSPlatform(OSPlatform.Create("ANDROID")) ||
        (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && File.Exists("/system/build.prop"));
}
