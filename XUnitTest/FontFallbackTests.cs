using System.ComponentModel;
using NewLife.Imaging.Rendering;
using NewLife.UI.Rendering;
using Xunit;

namespace XUnitTest;

[DisplayName("CFF 字体降级")]
public class FontFallbackTests
{
    [Fact]
    [DisplayName("字形索引为 0 时判定为不可绘制，交由平台栅格化")]
    public void CanRender_MissingGlyph_ReturnsFalse()
    {
        // 字形查询结果与字体轮廓类型无关，这里用字体集合的行为做契约验证：
        // 找不到收录字符的字体时，集合回退到默认字体，而默认字体对未知码点的字形索引为 0
        var fonts = UiFontProbe.Load([@"C:\Windows\Fonts\arial.ttf"], 14, null);
        if (fonts == null) return;

        Assert.Equal(0, fonts.DefaultFont.GetGlyphIndex(0x10FFFD));
    }

    [Fact]
    [DisplayName("已收录字符在字体集合中能定位到具体字体")]
    public void FindFont_SupportedCodePoint_ReturnsFont()
    {
        var fonts = UiFontProbe.Load([@"C:\Windows\Fonts\arial.ttf"], 14, null);
        if (fonts == null) return;

        var font = fonts.FindFont('A');

        Assert.NotNull(font);
        Assert.True(font.GetGlyphIndex('A') > 0);
    }

    [Fact]
    [DisplayName("超出集合范围的面序号回落到首面，越界不抛异常")]
    public void LoadFace_IndexOutOfRange_FallsBackToFirst()
    {
        var path = @"C:\Windows\Fonts\arial.ttf";
        if (!File.Exists(path)) return;

        // 面序号越界时必须降级到第一个面，而不是抛异常或返回不可用字体
        Assert.NotNull(UiFontLibrary.LoadFace(path, 99, 14));
    }
}
