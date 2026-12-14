using System.ComponentModel;
using NewLife.UI.Rendering;
using Xunit;

namespace XUnitTest;

[DisplayName("字体集合字面加载")]
public class FontLibraryTests
{
    [Fact]
    [DisplayName("普通 TTF 视为单面字体")]
    public void CountFaces_SingleTtf_ReturnsOne()
    {
        var path = @"C:\Windows\Fonts\arial.ttf";
        if (!File.Exists(path)) return;

        Assert.Equal(1, UiFontLibrary.CountFaces(path));
    }

    [Fact]
    [DisplayName("普通 TTF 可按面加载并返回字体")]
    public void LoadFace_SingleTtf_ReturnsFont()
    {
        var path = @"C:\Windows\Fonts\arial.ttf";
        if (!File.Exists(path)) return;

        var font = UiFontLibrary.LoadFace(path, 0, 14);

        Assert.NotNull(font);
    }

    [Fact]
    [DisplayName("TTC 集合可枚举多个面")]
    public void CountFaces_Collection_ReturnsMultiple()
    {
        var path = @"C:\Windows\Fonts\simsun.ttc";
        if (!File.Exists(path)) return;

        Assert.True(UiFontLibrary.CountFaces(path) >= 2);
    }

    [Fact]
    [DisplayName("TTC 集合按面加载出的字体可查到汉字字形")]
    public void LoadFace_Collection_HasChineseGlyph()
    {
        var path = @"C:\Windows\Fonts\simsun.ttc";
        if (!File.Exists(path)) return;

        var faces = UiFontLibrary.CountFaces(path);
        var found = false;
        for (var i = 0; i < faces; i++)
        {
            var font = UiFontLibrary.LoadFace(path, i, 14);
            if (font != null && font.GetGlyphIndex('中') > 0) found = true;
        }

        Assert.True(found);
    }

    [Fact]
    [DisplayName("缺失文件与越界面序号安全返回")]
    public void LoadFace_InvalidInputs_ReturnsNull()
    {
        Assert.Null(UiFontLibrary.LoadFace(@"Z:\nonexistent.ttf", 0, 14));

        // 面序号越界时回落到第 0 面，因此仍返回可用字体而不是 null；系统字体仅 Windows 提供此绝对路径
        var path = @"C:\Windows\Fonts\arial.ttf";
        if (File.Exists(path)) Assert.NotNull(UiFontLibrary.LoadFace(path, 99, 14));
    }
}
