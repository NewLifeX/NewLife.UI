using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace NewLife.UI.Styling;

/// <summary>属性绑定器：把样式设置项按属性名写入元素。
/// 只接受 public 可写实例属性，值先按属性类型转换；属性查找按类型缓存，样式应用不在每帧热点路径上</summary>
public static class UiPropertyBinder
{
    private static readonly ConcurrentDictionary<(Type, String), PropertyInfo?> _cache = new();

    /// <summary>把设置项写入目标元素的指定属性</summary>
    /// <typeparam name="T">元素类型</typeparam>
    /// <param name="element">目标元素</param>
    /// <param name="property">属性名，忽略大小写</param>
    /// <param name="value">属性值</param>
    /// <returns>属性存在且转换成功时为真</returns>
    public static Boolean TrySet<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] T>(T element, String property, Object? value)
    {
        if (element == null || property.IsNullOrEmpty()) return false;

        var info = FindCached(typeof(T), property);
        if (info == null || !info.CanWrite) return false;

        if (value == null)
        {
            if (info.PropertyType.IsValueType && Nullable.GetUnderlyingType(info.PropertyType) == null) return false;
            info.SetValue(element, null);
            return true;
        }

        if (!TryConvert(value, info.PropertyType, out var converted)) return false;

        info.SetValue(element, converted);
        return true;
    }

    /// <summary>把一条样式设置项应用到元素</summary>
    /// <param name="element">目标元素</param>
    /// <param name="setter">设置项</param>
    /// <returns>应用成功时为真</returns>
    public static Boolean Apply(UiElement element, UiSetter setter)
    {
        if (element == null || setter == null || setter.Property.IsNullOrEmpty()) return false;

        var value = setter.Value;
        if (value == null) return false;

        // 类型明确后再做转换：具体控件类型由调用方给出，反射才能定位到控件的自有属性
        return element switch
        {
            Controls.Label label => ApplyTyped(label, setter.Property, value),
            Controls.Button button => ApplyTyped(button, setter.Property, value),
            Controls.TextBox textBox => ApplyTyped(textBox, setter.Property, value),
            Controls.Panel panel => ApplyTyped(panel, setter.Property, value),
            _ => ApplyTyped(element, setter.Property, value),
        };
    }

    private static Boolean ApplyTyped<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] T>(T element, String property, Object value) =>
        TrySet(element, property, value);

    /// <summary>查询属性的类型，供解析器等调用方决定取值方式</summary>
    /// <param name="elementType">元素类型</param>
    /// <param name="property">属性名，忽略大小写</param>
    /// <returns>可写实例属性的类型，不存在时返回 null</returns>
    public static Type? PropertyType([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] Type elementType, String property)
    {
        if (elementType == null || property.IsNullOrEmpty()) return null;

        var info = FindCached(elementType, property);
        return info?.CanWrite == true ? info.PropertyType : null;
    }

    /// <summary>按属性名读取元素属性值</summary>
    /// <typeparam name="T">元素类型</typeparam>
    /// <param name="element">目标元素</param>
    /// <param name="property">属性名，忽略大小写</param>
    /// <returns>属性值，属性不存在时返回 null</returns>
    public static Object? Get<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] T>(T element, String property)
    {
        if (element == null || property.IsNullOrEmpty()) return null;

        var info = FindCached(typeof(T), property);
        return info?.CanRead == true ? info.GetValue(element) : null;
    }

    private static PropertyInfo? FindCached([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] Type type, String property)
    {
        if (_cache.TryGetValue((type, property), out var info)) return info;

        info = type.GetProperty(property, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase | BindingFlags.NonPublic);
        _cache.TryAdd((type, property), info);
        return info;
    }

    private static Boolean TryConvert(Object value, Type targetType, out Object? result)
    {
        result = null;
        if (targetType.IsInstanceOfType(value))
        {
            result = value;
            return true;
        }

        var type = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (type.IsEnum)
        {
            if (value is String name && Enum.TryParse(type, name, true, out var parsed))
            {
                result = parsed;
                return true;
            }
            if (value is JsonElement json && json.ValueKind == JsonValueKind.String && Enum.TryParse(type, json.GetString(), true, out parsed))
            {
                result = parsed;
                return true;
            }
            return false;
        }

        switch (value)
        {
            case JsonElement json:
                if (json.ValueKind == JsonValueKind.Number && json.TryGetDouble(out var number))
                    return TryChange(number, type, out result);
                if (json.ValueKind == JsonValueKind.String)
                    return TryConvertString(json.GetString()!, type, out result);
                if (json.ValueKind == JsonValueKind.True || json.ValueKind == JsonValueKind.False)
                    return TryChange(json.GetBoolean(), type, out result);
                return false;
            case String text:
                return TryConvertString(text, type, out result);
            default:
                return TryChange(value, type, out result);
        }
    }

    private static Boolean TryConvertString(String text, Type type, out Object? result)
    {
        if (type == typeof(String))
        {
            result = text;
            return true;
        }

        return TryChange(text.Trim(), type, out result);
    }

    private static Boolean TryChange(Object value, Type type, out Object? result)
    {
        result = null;
        try
        {
            result = Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
            return result != null;
        }
        catch
        {
            return false;
        }
    }
}
