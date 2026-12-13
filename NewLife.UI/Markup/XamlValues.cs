using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NewLife.Imaging.Drawing;
using NewLife.UI.Layout;
using NewLife.UI.Styling;

namespace NewLife.UI.Markup;

/// <summary>XAML 属性值转换器：把属性文本转成目标属性类型。
/// 布尔、数值、枚举、颜色、内边距在此处理，其余类型交给 <see cref="UiPropertyBinder"/> 的通用转换</summary>
public static class XamlValues
{
    /// <summary>把属性文本转换成指定类型的属性值</summary>
    /// <typeparam name="T">元素类型</typeparam>
    /// <param name="element">目标元素，仅用于推断类型</param>
    /// <param name="property">属性名，忽略大小写</param>
    /// <param name="text">属性文本</param>
    /// <param name="value">转换结果</param>
    /// <returns>属性存在且转换成功时为真</returns>
    public static Boolean TryConvert<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] T>(T element, String property, String text, out Object? value)
    {
        value = null;

        var type = UiPropertyBinder.PropertyType(typeof(T), property);
        if (type == null) return false;

        return TryConvert(type, text, out value);
    }

    /// <summary>把属性文本转换成指定类型</summary>
    /// <param name="type">目标类型</param>
    /// <param name="text">属性文本</param>
    /// <param name="value">转换结果</param>
    /// <returns>转换成功时为真</returns>
    public static Boolean TryConvert(Type type, String text, out Object? value)
    {
        value = null;

        var target = Nullable.GetUnderlyingType(type) ?? type;
        text = text.Trim();

        if (target == typeof(String))
        {
            value = text;
            return true;
        }
        if (target == typeof(Boolean))
        {
            if (!Boolean.TryParse(text, out var flag)) return false;
            value = flag;
            return true;
        }
        if (target == typeof(Int32))
        {
            if (!Int32.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)) return false;
            value = number;
            return true;
        }
        if (target == typeof(Double))
        {
            if (!Double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)) return false;
            value = number;
            return true;
        }
        if (target.IsEnum)
        {
            if (!Enum.TryParse(target, text, true, out var member)) return false;
            value = member;
            return true;
        }
        if (target == typeof(ImageColor))
        {
            if (!TryParseColor(text, out var color)) return false;
            value = color;
            return true;
        }
        if (target == typeof(UiThickness))
        {
            if (!TryParseThickness(text, out var thickness)) return false;
            value = thickness;
            return true;
        }
        if (target == typeof(UiSize))
        {
            var parts = Split(text);
            if (parts.Length != 2) return false;
            value = new UiSize(parts[0], parts[1]);
            return true;
        }

        return false;
    }

    /// <summary>解析颜色：支持 #RGB/#RRGGBB/#AARRGGBB 与常用颜色名</summary>
    /// <param name="text">颜色文本</param>
    /// <param name="color">颜色</param>
    /// <returns>解析成功时为真</returns>
    public static Boolean TryParseColor(String text, out ImageColor color)
    {
        color = default;
        if (text.IsNullOrEmpty()) return false;

        if (text[0] != '#')
        {
            switch (text.ToLowerInvariant())
            {
                case "transparent": color = ImageColor.Transparent; return true;
                case "white": color = ImageColor.White; return true;
                case "black": color = ImageColor.Black; return true;
                case "red": color = ImageColor.Red; return true;
                case "green": color = ImageColor.Green; return true;
                case "blue": color = ImageColor.Blue; return true;
                default: return false;
            }
        }

        var hex = text[1..];
        if (!UInt32.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value)) return false;

        switch (hex.Length)
        {
            case 3:
                // #RGB 每位扩展成两位，如 #f80 → #ff8800
                var r = (Byte)(((value >> 8) & 0xF) * 17);
                var g = (Byte)(((value >> 4) & 0xF) * 17);
                var b = (Byte)((value & 0xF) * 17);
                color = ImageColor.FromRgb(r, g, b);
                return true;
            case 6:
                color = ImageColor.FromRgb((Byte)((value >> 16) & 0xFF), (Byte)((value >> 8) & 0xFF), (Byte)(value & 0xFF));
                return true;
            case 8:
                color = ImageColor.FromArgb((Byte)((value >> 24) & 0xFF), (Byte)((value >> 16) & 0xFF), (Byte)((value >> 8) & 0xFF), (Byte)(value & 0xFF));
                return true;
            default:
                return false;
        }
    }

    /// <summary>解析内边距：支持 1 值（四边相同）与 4 值（左 上 右 下）</summary>
    /// <param name="text">内边距文本</param>
    /// <param name="thickness">内边距</param>
    /// <returns>解析成功时为真</returns>
    public static Boolean TryParseThickness(String text, out UiThickness thickness)
    {
        thickness = default;
        var parts = Split(text);

        switch (parts.Length)
        {
            case 1:
                thickness = new UiThickness(parts[0]);
                return true;
            case 4:
                thickness = new UiThickness(parts[0], parts[1], parts[2], parts[3]);
                return true;
            case 2:
                // 水平 垂直，与 CSS 习惯一致
                thickness = new UiThickness(parts[0], parts[1], parts[0], parts[1]);
                return true;
            default:
                return false;
        }
    }

    private static Double[] Split(String text)
    {
        var items = text.Split([' ', ',', '\t'], StringSplitOptions.RemoveEmptyEntries);
        var numbers = new Double[items.Length];
        for (var i = 0; i < items.Length; i++)
        {
            if (!Double.TryParse(items[i], NumberStyles.Float, CultureInfo.InvariantCulture, out numbers[i]))
                return new Double[0];
        }
        return numbers;
    }
}
