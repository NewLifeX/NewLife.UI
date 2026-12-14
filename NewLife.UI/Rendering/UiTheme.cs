using NewLife.Imaging.Drawing;
using NewLife.Imaging.Rendering;

namespace NewLife.UI.Rendering;

/// <summary>界面主题：配色、字体与圆角等可替换的绘制参数</summary>
public sealed record UiTheme
{
    /// <summary>窗口背景色</summary>
    public ImageColor Background { get; set; } = ImageColor.FromRgb(0xF3, 0xF3, 0xF3);

    /// <summary>控件默认背景色</summary>
    public ImageColor Surface { get; set; } = ImageColor.FromRgb(0xFF, 0xFF, 0xFF);

    /// <summary>次级表面色，侧栏、统计块等比 <see cref="Surface"/> 稍暗的区域使用</summary>
    public ImageColor Subtle { get; set; } = ImageColor.FromRgb(0xFA, 0xFA, 0xFA);

    /// <summary>悬停态背景色，列表项、可点击区域使用</summary>
    public ImageColor Hover { get; set; } = ImageColor.FromRgb(0xEA, 0xEA, 0xEA);

    /// <summary>分隔线颜色，比 <see cref="Border"/> 更浅，用于卡片内行分隔</summary>
    public ImageColor Divider { get; set; } = ImageColor.FromRgb(0xED, 0xED, 0xED);

    /// <summary>成功色，状态徽章与正向指标使用</summary>
    public ImageColor Success { get; set; } = ImageColor.FromRgb(0x10, 0x7C, 0x10);

    /// <summary>成功色淡底，用于状态徽章背景</summary>
    public ImageColor SuccessSoft { get; set; } = ImageColor.FromArgb(0x1F, 0x10, 0x7C, 0x10);

    /// <summary>主文字颜色</summary>
    public ImageColor Foreground { get; set; } = ImageColor.FromRgb(0x1F, 0x1F, 0x1F);

    /// <summary>次要文字颜色</summary>
    public ImageColor MutedForeground { get; set; } = ImageColor.FromRgb(0x75, 0x75, 0x75);

    /// <summary>强调色，按钮与选中态使用</summary>
    public ImageColor Accent { get; set; } = ImageColor.FromRgb(0x00, 0x78, 0xD4);

    /// <summary>强调色悬停态，比 <see cref="Accent"/> 略深；为空时按强调色压暗</summary>
    public ImageColor? AccentHover { get; set; } = ImageColor.FromRgb(0x10, 0x6E, 0xBE);

    /// <summary>强调色上的文字颜色</summary>
    public ImageColor AccentForeground { get; set; } = ImageColor.FromRgb(0xFF, 0xFF, 0xFF);

    /// <summary>边框颜色</summary>
    public ImageColor Border { get; set; } = ImageColor.FromRgb(0xD9, 0xD9, 0xD9);

    /// <summary>控件默认圆角半径，单位逻辑像素</summary>
    public Double CornerRadius { get; set; } = 8;

    /// <summary>默认字号，单位逻辑像素</summary>
    public Double FontSize { get; set; } = 14;

    /// <summary>按主题字体集合探测粗细两套字面；<see cref="Fonts"/> 已存在时不覆盖</summary>
    /// <returns>当前主题实例</returns>
    public UiTheme EnsureFonts()
    {
        if (Fonts != null && BoldFonts != null) return this;

        var fonts = UiFontProbe.Detect(FontSize);
        Fonts ??= fonts;
        BoldFonts ??= UiFontProbe.DetectBold(FontSize) ?? fonts;
        return this;
    }

    /// <summary>字号缩放倍率，用于按显示器 DPI 或用户偏好整体放大/缩小文字；1 表示不缩放</summary>
    public Double FontScale { get; set; } = 1;

    /// <summary>按倍率换算后的字号，供绘制时直接使用</summary>
    /// <param name="size">设计稿字号，逻辑像素</param>
    /// <returns>缩放后的字号</returns>
    public Double ScaleFont(Double size) => FontScale <= 0 || Math.Abs(FontScale - 1) < 0.0001 ? size : size * FontScale;

    /// <summary>默认字体集合，为空时回退到系统字体探测</summary>
    public RenderFontCollection? Fonts { get; set; }

    private readonly System.Collections.Concurrent.ConcurrentDictionary<(Double Size, Boolean Bold), RenderFontCollection?> _sizedFonts = new();

    /// <summary>半粗体字体集合，供标题、数字等字重 600 的文本使用；为空时回退到合成加粗</summary>
    public RenderFontCollection? BoldFonts { get; set; }

    /// <summary>按逻辑字号取一组与基准字面无差别、但像素尺寸匹配的字形集合；RenderFont 的 Size 在创建时固定，不能把 14px 字面直接拿去画 22px 标题</summary>
    public RenderFontCollection? FontsAt(Double size, Boolean bold = false)
    {
        if (size <= 0) size = 14;
        EnsureFonts();
        var baseFonts = bold ? BoldFonts ?? Fonts : Fonts;
        if (baseFonts == null) return null;
        if (Math.Abs(baseFonts.DefaultFont.Size - size) < 0.01 && (bold || Math.Abs(baseFonts.DefaultFont.Size - size) < 0.01)) return baseFonts;
        return _sizedFonts.GetOrAdd((size, bold), _ => {
            var fonts = new List<RenderFont>(baseFonts.Fonts.Count);
            foreach (var font in baseFonts.Fonts) fonts.Add(new RenderFont(font.Font, (Single)size, bold ? font.Bold : false, font.Italic));
            return new RenderFontCollection([.. fonts]);
        });
    }

    /// <summary>浅色主题（默认值即为浅色）</summary>
    /// <returns>新的主题实例</returns>
    public static UiTheme CreateLight() => new();

    /// <summary>深色主题</summary>
    /// <returns>新的主题实例</returns>
    public static UiTheme CreateDark() => new()
    {
        Background = ImageColor.FromRgb(0x1E, 0x1E, 0x1E),
        Surface = ImageColor.FromRgb(0x2D, 0x2D, 0x2D),
        Subtle = ImageColor.FromRgb(0x25, 0x25, 0x25),
        Foreground = ImageColor.FromRgb(0xF0, 0xF0, 0xF0),
        MutedForeground = ImageColor.FromRgb(0xA0, 0xA0, 0xA0),
        Accent = ImageColor.FromRgb(0x4C, 0xC2, 0xFF),
        AccentHover = ImageColor.FromRgb(0x6F, 0xD0, 0xFF),
        AccentForeground = ImageColor.FromRgb(0x00, 0x24, 0x3D),
        Border = ImageColor.FromRgb(0x3D, 0x3D, 0x3D),
        Divider = ImageColor.FromRgb(0x38, 0x38, 0x38),
        Hover = ImageColor.FromRgb(0x3A, 0x3A, 0x3A),
        Success = ImageColor.FromRgb(0x6C, 0xCB, 0x5F),
        SuccessSoft = ImageColor.FromArgb(0x24, 0x6C, 0xCB, 0x5F),
        CornerRadius = 8,
    };

    /// <summary>按倍率复制主题：字号整体缩放，其余配色与字体保持不变</summary>
    /// <param name="scale">字号倍率</param>
    /// <returns>新的主题实例</returns>
    public UiTheme WithFontScale(Double scale) => this with { FontScale = scale };
}
