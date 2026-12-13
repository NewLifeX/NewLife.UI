using System.ComponentModel;
using NewLife.UI.Rendering;
using Xunit;

namespace XUnitTest;

[DisplayName("字体轮廓能力探测")]
public class FontOutlineTests
{
    private static String? FindFont() => new[] { @"C:\Windows\Fonts\arial.ttf", @"C:\Windows\Fonts\simsun.ttc" }.FirstOrDefault(File.Exists);

    [Fact]
    [DisplayName("TrueType 字体判定为含 glyf/loca 轮廓")]
    public void HasTrueTypeOutlines_TrueTypeFont_ReturnsTrue()
    {
        var path = FindFont();
        if (path == null) return;

        Assert.True(UiFontLibrary.HasTrueTypeOutlines(path));
    }

    [Fact]
    [DisplayName("TTF 集合判定为含 TrueType 轮廓")]
    public void HasTrueTypeOutlines_Collection_ReturnsTrue()
    {
        var path = @"C:\Windows\Fonts\simsun.ttc";
        if (!File.Exists(path)) return;

        Assert.True(UiFontLibrary.HasTrueTypeOutlines(path));
    }

    [Fact]
    [DisplayName("文件不存在时返回否，不抛异常")]
    public void HasTrueTypeOutlines_MissingFile_ReturnsFalse()
    {
        Assert.False(UiFontLibrary.HasTrueTypeOutlines(@"C:\not-exists\font.ttf"));
    }

    [Fact]
    [DisplayName("空路径返回否，不抛异常")]
    public void HasTrueTypeOutlines_EmptyPath_ReturnsFalse()
    {
        Assert.False(UiFontLibrary.HasTrueTypeOutlines(""));
    }

    [Fact]
    [DisplayName("截断字体数据返回否，不抛异常")]
    public void HasTrueTypeOutlines_TruncatedFile_ReturnsFalse()
    {
        var path = Path.Combine(Path.GetTempPath(), $"truncated-{Guid.NewGuid():N}.ttf");
        try
        {
            File.WriteAllBytes(path, [0x00, 0x01, 0x00]);
            Assert.False(UiFontLibrary.HasTrueTypeOutlines(path));
        }
        finally
        {
            try { File.Delete(path); } catch { }
        }
    }
}
