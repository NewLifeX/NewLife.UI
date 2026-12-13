using NewLife.UI.Layout;

namespace NewLife.UI.Styling;

/// <summary>样式选择器，支持类型、类名与名称三种匹配方式及其组合</summary>
public sealed class UiSelector
{
    /// <summary>目标类型；为空表示任意类型</summary>
    public Type? TargetType { get; init; }

    /// <summary>必须包含的样式类名</summary>
    public String? ClassName { get; init; }

    /// <summary>必须匹配的元素名称</summary>
    public String? ElementName { get; init; }

    /// <summary>判断元素是否匹配当前选择器</summary>
    /// <param name="element">待匹配元素</param>
    /// <returns>全部条件满足时为真</returns>
    public Boolean Matches(UiElement element)
    {
        if (element == null) throw new ArgumentNullException(nameof(element));

        if (TargetType != null && !TargetType.IsInstanceOfType(element)) return false;
        if (!ContainsClass(element, ClassName)) return false;
        if (ElementName != null && !String.Equals(ElementName, element.Name, StringComparison.Ordinal)) return false;
        return true;
    }

    private static Boolean ContainsClass(UiElement element, String? className)
    {
        if (className == null) return true;

        foreach (var item in element.Classes)
        {
            if (String.Equals(item, className, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    /// <summary>特定类型的默认选择器</summary>
    /// <typeparam name="T">元素类型</typeparam>
    /// <returns>选择器</returns>
    public static UiSelector For<T>() where T : UiElement => new() { TargetType = typeof(T) };

    /// <summary>指定类型与样式类的选择器</summary>
    /// <typeparam name="T">元素类型</typeparam>
    /// <param name="className">样式类名</param>
    /// <returns>选择器</returns>
    public static UiSelector For<T>(String className) where T : UiElement => new()
    {
        TargetType = typeof(T),
        ClassName = className,
    };
}

/// <summary>属性设置项，描述"给某个属性赋某个值"</summary>
public sealed class UiSetter
{
    /// <summary>属性名，例如 "Width"</summary>
    public String Property { get; init; } = "";

    /// <summary>属性值，支持 Int32、Double、String、Boolean 与枚举</summary>
    public Object? Value { get; init; }
}

/// <summary>样式规则，选择器命中后按顺序应用设置项</summary>
public sealed class UiStyle
{
    /// <summary>选择器</summary>
    public UiSelector Selector { get; init; } = new();

    /// <summary>设置项集合</summary>
    public IList<UiSetter> Setters { get; } = [];
}

/// <summary>样式表，按注册顺序级联；后注册的规则覆盖先注册的规则</summary>
public sealed class UiStyleSheet
{
    /// <summary>全部规则，按注册顺序</summary>
    public IList<UiStyle> Rules { get; } = [];

    /// <summary>添加一条规则</summary>
    /// <param name="selector">选择器</param>
    /// <param name="setters">设置项</param>
    /// <returns>本样式表，便于链式调用</returns>
    public UiStyleSheet Add(UiSelector selector, params UiSetter[] setters)
    {
        if (selector == null) throw new ArgumentNullException(nameof(selector));

        var style = new UiStyle { Selector = selector };
        foreach (var item in setters) style.Setters.Add(item);
        Rules.Add(style);
        return this;
    }

    /// <summary>按级联顺序选出匹配元素的设置项，并写入元素的属性</summary>
    /// <param name="element">目标元素</param>
    /// <returns>实际应用的设置项数量</returns>
    public Int32 Apply(UiElement element)
    {
        if (element == null) throw new ArgumentNullException(nameof(element));

        var applied = 0;
        foreach (var style in Rules)
        {
            if (!style.Selector.Matches(element)) continue;

            foreach (var setter in style.Setters)
            {
                if (UiPropertyBinder.Apply(element, setter)) applied++;
            }
        }
        return applied;
    }
}
