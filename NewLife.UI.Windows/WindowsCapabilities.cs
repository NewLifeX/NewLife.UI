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
