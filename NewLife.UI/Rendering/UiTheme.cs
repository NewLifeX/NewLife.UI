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
    public Double CornerRadius { get; set; } = 4;

    /// <summary>默认字号，单位逻辑像素</summary>
    public Double FontSize { get; set; } = 14;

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
        Accent = ImageColor.FromRgb(0x2B, 0x88, 0xD8),
        Border = ImageColor.FromRgb(0x3D, 0x3D, 0x3D),
        Hover = ImageColor.FromRgb(0x3A, 0x3A, 0x3A),
    };
}
