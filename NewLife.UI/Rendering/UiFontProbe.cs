using NewLife.Imaging.Fonts;
using NewLife.Imaging.Rendering;

namespace NewLife.UI.Rendering;

/// <summary>界面字体探测：按操作系统常见字体路径挑选可用的 TrueType 字体。
/// 主包不携带字体文件，缺失时返回 null，由调用方决定是否改用点阵字或直接跳过文字</summary>
public static class UiFontProbe
{
    private static readonly String[] _windowsFonts =
    [
        // 与设计稿字体族一致：优先 Segoe UI，其次 Microsoft YaHei UI；TTC 集合由 UiFontLibrary 按面切分，
        // Load 时优先选名为 "Microsoft YaHei UI"/"Microsoft YaHei" 的面（msyh.ttc 首面是 YaHei，第二面才是 YaHei UI）
        @"C:\Windows\Fonts\seguisb.ttf",
        @"C:\Windows\Fonts\msyhbd.ttc",
        @"C:\Windows\Fonts\msyh.ttc",
        @"C:\Windows\Fonts\segoeui.ttf",
        @"C:\Windows\Fonts\simhei.ttf",
        @"C:\Windows\Fonts\msyh.ttf",
        @"C:\Windows\Fonts\arialuni.ttf",
        @"C:\Windows\Fonts\ARIALUNI.TTF",
        @"C:\Windows\Fonts\arial.ttf",
        @"C:\Windows\Fonts\seguisym.ttf",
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

    private static readonly String[] _androidFonts =
    [
        // Android 的中文字形只在 NotoSansCJK 里，TTC 由 Imaging 按集合解析取第一个字体
        "/system/fonts/NotoSansCJK-Regular.ttc",
        "/system/fonts/DroidSans.ttf",
        "/system/fonts/Roboto-Regular.ttf",
    ];

    /// <summary>按当前操作系统探测一个可用的默认字体集合；中文字形所在的字体排在最前</summary>
    /// <param name="size">字号，逻辑像素</param>
    /// <returns>字体集合；找不到任何字体时返回 null</returns>
    public static RenderFontCollection? Detect(Double size = 14)
    {
        // 中文字形不一定在首个候选中（Android 的 CJK 集合、Linux 的多语言字体），先按实际字形排序；
        // Windows 上 Segoe UI 排第一（拉丁字母），Microsoft YaHei UI 紧随其后做中文与符号回退，
        // 对应设计稿字体族 Segoe UI / Microsoft YaHei UI
        var ordered = Candidates()
            .Where(File.Exists)
            .OrderByDescending(path => Path.GetFileName(path).StartsWith("segoeui", StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(path => HasChineseGlyph(path))
            .ToArray();

        return Load(ordered, size, null);
    }

    /// <summary>探测半粗体字体集合，用于标题与数字层级；系统没有可解析的粗体字面时返回 null，由合成加粗兜底</summary>
    /// <param name="size">字号，逻辑像素</param>
    /// <returns>粗体字体集合；不可用时为 null</returns>
    public static RenderFontCollection? DetectBold(Double size = 14)
    {
        var ordered = Candidates()
            .Where(File.Exists)
            // Windows 粗体与设计稿一致：拉丁字母优先 Segoe UI Semibold，汉字回退 Microsoft YaHei UI Bold
            .OrderByDescending(path => Path.GetFileName(path).StartsWith("seguisb", StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(path => HasChineseGlyph(path))
            .ToArray();

        return Load(ordered, size, null, bold: true);
    }

    private static String[] Candidates() => Environment.OSVersion.Platform switch
    {
        PlatformID.Win32NT => _windowsFonts,
        PlatformID.MacOSX => _macFonts,
        // Android 底层是 Linux，靠系统字体目录区分
        PlatformID.Unix when IsAndroid() => _androidFonts,
        PlatformID.Unix => _linuxFonts,
        _ => [],
    };

    /// <summary>找出带汉字字形、但轮廓类型当前渲染器无法解析的字体。
    /// 这类字体需要调用方改走平台栅格化，否则只能得到缺字形方框</summary>
    /// <param name="paths">待检查字体路径，默认取当前平台候选项</param>
    /// <returns>需要平台栅格化的字体路径</returns>
    public static IReadOnlyList<String> FindPlatformOnlyFonts(IEnumerable<String>? paths = null)
    {
        var candidates = paths ?? Environment.OSVersion.Platform switch
        {
            PlatformID.Win32NT => _windowsFonts,
            PlatformID.MacOSX => _macFonts,
            PlatformID.Unix when IsAndroid() => _androidFonts,
            PlatformID.Unix => _linuxFonts,
            _ => [],
        };

        var result = new List<String>();
        foreach (var path in candidates)
        {
            if (path.IsNullOrEmpty() || !File.Exists(path)) continue;

            // 只有"渲染器不支持其轮廓"才需要降级；有 glyf/loca 的字体正常走托管渲染
            if (!HasTrueTypeOutlinesOrUnknown(path)) result.Add(path);
        }

        return result;
    }

    /// <summary>字体是否含 glyf/loca 轮廓；无法判断时按含轮廓处理，避免误降级</summary>
    /// <param name="path">字体路径</param>
    /// <returns>含 TrueType 轮廓为真</returns>
    private static Boolean HasTrueTypeOutlinesOrUnknown(String path)
    {
        try
        {
            return UiFontLibrary.HasTrueTypeOutlines(path);
        }
        catch
        {
            return true;
        }
    }

    /// <summary>判断字体是否含有汉字字形，用于把中文字体排在前面</summary>
    /// <param name="path">字体路径</param>
    /// <returns>含汉字字形为真</returns>
    private static Boolean HasChineseGlyph(String path)
    {
        try
        {
            // 逐个面检查，任一面含汉字即认为该字体可用于中文
            var faces = UiFontLibrary.CountFaces(path);
            for (var i = 0; i < faces; i++)
            {
                var font = UiFontLibrary.LoadFace(path, i, 14);
                if (font != null && font.GetGlyphIndex('中') > 0) return true;
            }
        }
        catch
        {
            // 无法读取时按不含汉字处理
        }

        return false;
    }

    /// <summary>当前是否运行在 Android 上</summary>
    private static Boolean IsAndroid()
    {
        try
        {
            return Directory.Exists("/system/fonts") && File.Exists("/system/build.prop");
        }
        catch
        {
            return false;
        }
    }

    /// <summary>按给定路径列表加载字体集合，供宿主指定自有字体或测试注入</summary>
    /// <param name="paths">字体文件路径，按顺序尝试，缺失或解析失败自动跳过</param>
    /// <param name="size">字号，逻辑像素</param>
    /// <param name="register">每加载成功一个字体就回调一次，可为空</param>
    /// <param name="bold">是否合成加粗；系统字体文件未打包粗体字面时用描边加粗近似</param>
    /// <returns>字体集合；一个都没加载成功时返回 null</returns>
    public static RenderFontCollection? Load(IEnumerable<String> paths, Double size, Action<RenderFont>? register, Boolean bold = false)
    {
        if (paths == null) throw new ArgumentNullException(nameof(paths));

        var list = new List<RenderFont>();
        foreach (var path in paths)
        {
            if (path.IsNullOrEmpty() || !File.Exists(path)) continue;

            // TTC 集合按面逐个加载：优先取设计稿字体族中的 Microsoft YaHei UI 面（msyh.ttc 第 2 面），
            // 找不到时回退到首个可解析成功的面。单字体文件只有一个面，行为不变
            var faces = UiFontLibrary.CountFaces(path);
            RenderFont? chosen = null;
            for (var i = 0; i < faces; i++)
            {
                // 粗体字面（如 msyhbd.ttc）本身已有粗字形，再叠加合成加粗会明显发黑，与设计稿 600 字重不符
                var isBoldFace = Path.GetFileName(path).Contains("bd", StringComparison.OrdinalIgnoreCase) || Path.GetFileName(path).Contains("bold", StringComparison.OrdinalIgnoreCase);
                var font = UiFontLibrary.LoadFace(path, i, size, bold && !isBoldFace);
                if (font == null) continue;
                if (chosen == null) chosen = font;
                if (font.Font.FamilyName == "Microsoft YaHei UI") { chosen = font; break; }
            }
            if (chosen != null)
            {
                list.Add(chosen);
                register?.Invoke(chosen);
            }
        }

        return list.Count > 0 ? new RenderFontCollection([.. list]) : null;
    }
}
