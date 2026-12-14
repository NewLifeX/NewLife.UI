using NewLife.Imaging.Rendering;

namespace NewLife.UI.Rendering;

/// <summary>字体集合字面加载：Android、macOS 与部分 Linux 的中文字体以 TTC（'ttcf'）形式发布，
/// 而 Imaging 的 TrueType 解析器只接受单字体。这里按集合表定位到具体面，再交给 Imaging 解析</summary>
public static class UiFontLibrary
{
    /// <summary>集合内字体数量；普通字体返回 1</summary>
    /// <param name="path">字体文件路径</param>
    /// <returns>字体数量</returns>
    public static Int32 CountFaces(String path)
    {
        if (path == null) throw new ArgumentNullException(nameof(path));

        var data = File.ReadAllBytes(path);
        return data.Length < 12 || !IsCollection(data) ? 1 : (Int32)ReadUInt32(data, 8);
    }

    /// <summary>从字体文件（可为 TTC 集合）加载指定面的字体，并在失败时返回 null</summary>
    /// <param name="path">字体文件路径</param>
    /// <param name="index">面序号，从 0 开始</param>
    /// <param name="size">字号</param>
    /// <param name="bold">是否合成加粗</param>
    /// <returns>字体；文件缺失、解析失败时返回 null</returns>
    public static RenderFont? LoadFace(String path, Int32 index, Double size, Boolean bold = false)
    {
        if (path == null) throw new ArgumentNullException(nameof(path));
        if (!File.Exists(path)) return null;

        var temp = Path.Combine(Path.GetTempPath(), $"newlife-ui-{Guid.NewGuid():N}.ttf");
        try
        {
            var face = ExtractFace(File.ReadAllBytes(path), index);
            File.WriteAllBytes(temp, face);

            return RenderFont.FromFile(temp, (Single)size, bold);
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return null;
        }
        finally
        {
            try { File.Delete(temp); } catch { }
        }
    }

    /// <summary>判断字体文件是否含 TrueType 轮廓（glyf/loca）。CFF 轮廓（OTTO/Type1）当前渲染器不支持，
    /// 调用方可据此改走平台栅格化，而不是直接得到缺字形方框</summary>
    /// <param name="path">字体文件路径</param>
    /// <returns>含 TrueType 轮廓为真；文件缺失或无法解析时为否</returns>
    public static Boolean HasTrueTypeOutlines(String path)
    {
        if (String.IsNullOrEmpty(path)) return false;

        try
        {
            if (!File.Exists(path)) return false;

            var data = File.ReadAllBytes(path);
            if (data.Length < 12) return false;

            // TTC 集合按首面判断：面之间共享轮廓表类型
            // TTC 头为 ttcf + 版本(4) + 面数(4)，第一个面的偏移在第 12 字节；普通字体面目录从 0 开始
            var faceOffset = IsCollection(data) ? (Int32)ReadUInt32(data, 12) : 0;
            if (faceOffset < 0 || faceOffset + 12 > data.Length) return false;

            return HasTable(data, faceOffset, "glyf") && HasTable(data, faceOffset, "loca");
        }
        catch
        {
            return false;
        }
    }

    /// <summary>判断指定面是否含有某张表</summary>
    /// <param name="data">字体数据</param>
    /// <param name="faceOffset">面目录偏移</param>
    /// <param name="tag">表名，4 个 ASCII 字符</param>
    /// <returns>存在为真</returns>
    private static Boolean HasTable(Byte[] data, Int32 faceOffset, String tag)
    {
        var count = (data[faceOffset + 4] << 8) | data[faceOffset + 5];
        for (var i = 0; i < count; i++)
        {
            var p = faceOffset + 12 + i * 16;
            if (p + 4 > data.Length) return false;

            if (data[p] == tag[0] && data[p + 1] == tag[1] && data[p + 2] == tag[2] && data[p + 3] == tag[3]) return true;
        }

        return false;
    }

    /// <summary>最近一次加载失败的原因，便于诊断</summary>
    public static String? LastError { get; private set; }

    /// <summary>取集合中第 index 个面的完整单字体数据；普通字体原样返回</summary>
    /// <param name="data">字体文件内容</param>
    /// <param name="index">面序号</param>
    /// <returns>单字体数据</returns>
    private static Byte[] ExtractFace(Byte[] data, Int32 index)
    {
        if (data.Length < 12 || !IsCollection(data)) return data;

        var count = (Int32)ReadUInt32(data, 8);
        if (count <= 0) throw new InvalidDataException("Font collection is empty");
        if (index < 0 || index >= count) index = 0;

        var faceOffset = (Int32)ReadUInt32(data, 12 + index * 4);
        if (faceOffset <= 0 || faceOffset >= data.Length) throw new InvalidDataException("Font collection face offset is invalid");

        // 单字体数据从 faceOffset 起，长度取该面所有表的最大结尾；表偏移在 TTC 中是相对整个文件的绝对值
        var start = data.Length;
        var end = 0;
        var numTables = (data[faceOffset + 4] << 8) | data[faceOffset + 5];
        for (var i = 0; i < numTables; i++)
        {
            var p = faceOffset + 12 + i * 16;
            if (p + 16 > data.Length) break;

            var offset = (Int32)ReadUInt32(data, p + 8);
            var length = (Int32)ReadUInt32(data, p + 12);
            if (offset <= 0 || length <= 0 || offset + length > data.Length) continue;

            if (offset < start) start = offset;
            if (offset + length > end) end = offset + length;
        }

        if (end <= start || start >= data.Length) throw new InvalidDataException("Font collection face has no tables");
        if (start > faceOffset)
        {
            // 极少数字体会把表放在面目录之前，缩小起点保证目录本身被包含
            start = faceOffset;
        }

        // 复制到起点相对 0 的新数组，并把表目录内的绝对偏移减去起点，使其成为单字体文件
        var face = new Byte[end - start];
        Buffer.BlockCopy(data, start, face, 0, face.Length);

        var relativeFace = faceOffset - start;
        if (relativeFace < 0) throw new InvalidDataException("Font collection face offset is invalid");

        var tables = (face[relativeFace + 4] << 8) | face[relativeFace + 5];
        for (var i = 0; i < tables; i++)
        {
            var p = relativeFace + 12 + i * 16;
            if (p + 16 > face.Length) break;

            var offset = (Int32)ReadUInt32(face, p + 8);
            var length = (Int32)ReadUInt32(face, p + 12);
            var fixedOffset = offset - start;
            face[p + 8] = (Byte)(fixedOffset >> 24);
            face[p + 9] = (Byte)(fixedOffset >> 16);
            face[p + 10] = (Byte)(fixedOffset >> 8);
            face[p + 11] = (Byte)fixedOffset;
        }

        return face;
    }

    private static Boolean IsCollection(Byte[] data) => data[0] == (Byte)'t' && data[1] == (Byte)'t' && data[2] == (Byte)'c' && data[3] == (Byte)'f';

    private static UInt32 ReadUInt32(Byte[] data, Int32 offset) => offset + 4 > data.Length
        ? 0
        : ((UInt32)data[offset] << 24) | ((UInt32)data[offset + 1] << 16) | ((UInt32)data[offset + 2] << 8) | data[offset + 3];
}
