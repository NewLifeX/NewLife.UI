using System.Runtime.InteropServices;

namespace NewLife.UI.Windows;

/// <summary>Windows 平台能力：系统图形库是否可用，供界面层决定呈现方式</summary>
public sealed class WindowsCapabilities
{
    /// <summary>GDI32 可用，用于软件光栅结果直接贴窗口</summary>
    public Boolean Gdi { get; init; }

    /// <summary>Direct2D 可用，可作为硬件加速呈现的后端</summary>
    public Boolean Direct2D { get; init; }

    /// <summary>DirectWrite 可用，用于系统文字排版</summary>
    public Boolean DirectWrite { get; init; }

    /// <summary>D3D11 可用，可作为合成与呈现的 GPU 后端</summary>
    public Boolean D3D11 { get; init; }

    /// <summary>逐个探测系统库并汇总能力</summary>
    /// <returns>能力快照</returns>
    public static WindowsCapabilities Probe() => new()
    {
        Gdi = TryLoad("gdi32.dll"),
        Direct2D = TryLoad("d2d1.dll"),
        DirectWrite = TryLoad("dwrite.dll"),
        D3D11 = TryLoad("d3d11.dll"),
    };

    /// <summary>当前是否运行在 Windows 上</summary>
    public static Boolean IsWindows => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

    /// <summary>把进程设为 Per-Monitor V2 DPI 感知，返回是否已处于正确状态。
    /// 必须在创建任何窗口之前、进程启动最早期调用：进程一旦由清单或系统默认定下感知级别，
    /// <c>SetProcessDpiAwarenessContext</c> 就只返回失败或静默不生效，界面会被系统位图拉伸而发虚。
    /// 重复调用是安全的</summary>
    /// <returns>进程当前为 Per-Monitor V2 感知时为真</returns>
    public static Boolean EnsureDpiAwareness()
    {
        if (!IsWindows) return false;
        if (_dpiAware >= 0) return _dpiAware == 1;

        try
        {
            // -4 = DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2
            var ok = NativeMethods.SetProcessDpiAwarenessContext(-4);
            if (!ok)
            {
                // 已经被其他地方设过：直接查实际级别，已是 Per-Monitor 就接受
                var current = NativeMethods.GetThreadDpiAwarenessContext();
                ok = NativeMethods.AreDpiAwarenessContextsEqual((IntPtr)(-3), current)
                    || NativeMethods.AreDpiAwarenessContextsEqual((IntPtr)(-4), current);

                // 进程级已被清单定成系统感知时进程级设置会失败，但线程级仍可提升；
                // D2D 呈现与窗口尺寸换算都依赖真实 DPI，系统感知下客户区会被系统位图缩放，必须按线程再设一次
                if (!ok && NativeMethods.SetThreadDpiAwarenessContextEx(-4))
                {
                    current = NativeMethods.GetThreadDpiAwarenessContext();
                    ok = NativeMethods.AreDpiAwarenessContextsEqual((IntPtr)(-4), current);
                }
            }
            _dpiAware = ok ? 1 : 0;
            return ok;
        }
        catch
        {
            _dpiAware = 0;
            return false;
        }
    }
    private static Int32 _dpiAware = -1;

    /// <summary>按名称加载系统库并判断是否可用；缺失不抛异常</summary>
    /// <param name="name">库名</param>
    /// <returns>可用时为真</returns>
    public static Boolean TryLoad(String name)
    {
        if (!IsWindows) return false;

        if (NativeLibrary.TryLoad(name, out var handle))
        {
            NativeLibrary.Free(handle);
            return true;
        }
        return false;
    }
}
