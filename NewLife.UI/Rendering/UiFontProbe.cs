using NewLife.Imaging.Rendering;

namespace NewLife.UI.Rendering;

/// <summary>界面字体探测：按操作系统常见字体路径挑选可用的 TrueType 字体。
/// 主包不携带字体文件，缺失时返回 null，由调用方决定是否改用点阵字或直接跳过文字</summary>
public static class UiFontProbe
{
    private static readonly String[] _windowsFonts =
    [
        // msyh.ttc / simsun.ttc 是 TTC 集合，Imaging 的 TrueType 解析器暂不支持；优先选单一 TTF
        @"C:\Windows\Fonts\simhei.ttf",
        @"C:\Windows\Fonts\msyh.ttf",
        @"C:\Windows\Fonts\arialuni.ttf",
        @"C:\Windows\Fonts\ARIALUNI.TTF",
        @"C:\Windows\Fonts\arial.ttf",
    ];

    private static readonly String[] _linuxFonts =
    [
        "/usr/share/fonts/truetype/droid/DroidSansFallbackFull.ttf",
        "/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
        "/usr/share/fonts/truetype/noto/NotoSansCJK-Regular.ttc",
        "/usr/share/fonts/truetype/wqy/wqy-microhei.ttc",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
    ];

    private static readonly String[] _macFonts =
    [
        "/System/Library/Fonts/PingFang.ttc",
        "/System/Library/Fonts/STHeiti Light.ttc",
        "/System/Library/Fonts/Hiragino Sans GB.ttc",
        "/Library/Fonts/Arial Unicode.ttf",
    ];

    /// <summary>按当前操作系统探测一个可用的默认字体集合</summary>
    /// <param name="size">字号，逻辑像素</param>
    /// <returns>字体集合；找不到任何字体时返回 null</returns>
    public static RenderFontCollection? Detect(Double size = 14)
    {
        var candidates = Environment.OSVersion.Platform switch
        {
            PlatformID.Win32NT => _windowsFonts,
            PlatformID.MacOSX => _macFonts,
            PlatformID.Unix => _linuxFonts,
            _ => [],
        };

        return Load(candidates, size, null);
    }

    /// <summary>按给定路径列表加载字体集合，供宿主指定自有字体或测试注入</summary>
    /// <param name="paths">字体文件路径，按顺序尝试，缺失或解析失败自动跳过</param>
    /// <param name="size">字号，逻辑像素</param>
    /// <param name="register">每加载成功一个字体就回调一次，可为空</param>
    /// <returns>字体集合；一个都没加载成功时返回 null</returns>
    public static RenderFontCollection? Load(IEnumerable<String> paths, Double size, Action<RenderFont>? register)
    {
        if (paths == null) throw new ArgumentNullException(nameof(paths));

        var list = new List<RenderFont>();
        foreach (var path in paths)
        {
            if (path.IsNullOrEmpty() || !File.Exists(path)) continue;

            try
            {
                // TTC 集合暂按第一个字体读取；字体族选择留给后续按书写系统补全
                var font = RenderFont.FromFile(path, (Single)size);
                list.Add(font);
                register?.Invoke(font);
            }
            catch
            {
                // 字体文件存在但解析失败时继续尝试下一个候选，探测不应中断界面渲染
            }
        }

        return list.Count > 0 ? new RenderFontCollection([.. list]) : null;
    }
}
