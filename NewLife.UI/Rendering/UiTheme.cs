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

    /// <summary>悬停态背景色，列表项、可点击区域使用</summary>
    public ImageColor Hover { get; set; } = ImageColor.FromRgb(0xEA, 0xEA, 0xEA);

    /// <summary>主文字颜色</summary>
    public ImageColor Foreground { get; set; } = ImageColor.FromRgb(0x1F, 0x1F, 0x1F);

    /// <summary>次要文字颜色</summary>
    public ImageColor MutedForeground { get; set; } = ImageColor.FromRgb(0x75, 0x75, 0x75);

    /// <summary>强调色，按钮与选中态使用</summary>
    public ImageColor Accent { get; set; } = ImageColor.FromRgb(0x00, 0x78, 0xD4);

    /// <summary>强调色上的文字颜色</summary>
    public ImageColor AccentForeground { get; set; } = ImageColor.FromRgb(0xFF, 0xFF, 0xFF);

    /// <summary>边框颜色</summary>
    public ImageColor Border { get; set; } = ImageColor.FromRgb(0xD9, 0xD9, 0xD9);

    /// <summary>控件默认圆角半径，单位逻辑像素</summary>
    public Double CornerRadius { get; set; } = 8;

    /// <summary>默认字号，单位逻辑像素</summary>
    public Double FontSize { get; set; } = 14;

    /// <summary>字号缩放倍率，用于按显示器 DPI 或用户偏好整体放大/缩小文字；1 表示不缩放</summary>
    public Double FontScale { get; set; } = 1;

    /// <summary>按倍率换算后的字号，供绘制时直接使用</summary>
    /// <param name="size">设计稿字号，逻辑像素</param>
    /// <returns>缩放后的字号</returns>
    public Double ScaleFont(Double size) => FontScale <= 0 || Math.Abs(FontScale - 1) < 0.0001 ? size : size * FontScale;

    /// <summary>默认字体集合，为空时回退到系统字体探测</summary>
    public RenderFontCollection? Fonts { get; set; }

    /// <summary>浅色主题（默认值即为浅色）</summary>
    /// <returns>新的主题实例</returns>
    public static UiTheme CreateLight() => new();

    /// <summary>深色主题</summary>
    /// <returns>新的主题实例</returns>
    public static UiTheme CreateDark() => new()
    {
        Background = ImageColor.FromRgb(0x1E, 0x1E, 0x1E),
        Surface = ImageColor.FromRgb(0x2D, 0x2D, 0x2D),
        Foreground = ImageColor.FromRgb(0xF0, 0xF0, 0xF0),
        MutedForeground = ImageColor.FromRgb(0xA0, 0xA0, 0xA0),
        Accent = ImageColor.FromRgb(0x4C, 0xC2, 0xFF),
        AccentForeground = ImageColor.FromRgb(0x00, 0x24, 0x3D),
        Border = ImageColor.FromRgb(0x3D, 0x3D, 0x3D),
        Hover = ImageColor.FromRgb(0x3A, 0x3A, 0x3A),
        CornerRadius = 8,
    };

    /// <summary>按倍率复制主题：字号整体缩放，其余配色与字体保持不变</summary>
    /// <param name="scale">字号倍率</param>
    /// <returns>新的主题实例</returns>
    public UiTheme WithFontScale(Double scale) => this with { FontScale = scale };
}
