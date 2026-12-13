using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using System.Xml.Linq;
using NewLife.UI.Controls;
using NewLife.UI.Styling;

namespace NewLife.UI.Markup;

/// <summary>XAML 子集解析器：把一段 XAML 文本构建成界面树。
/// 支持元素节点、常用类型属性（字符串/数字/布尔/枚举/颜色/内边距）、标签简写文本、x:Name 命名与事件挂接。
/// 附加属性、标记扩展、资源和样式表不在支持范围，遇到时抛 <see cref="XamlException"/>，不静默忽略</summary>
/// <example><code>
/// var root = UiXaml.Parse("""
/// &lt;StackPanel Spacing="8"&gt;
///   &lt;Label Text="你好" FontSize="20" /&gt;
///   &lt;Button x:Name="ok"&gt;确定&lt;/Button&gt;
/// &lt;/StackPanel&gt;
/// """, new Dictionary&lt;String, Action&lt;Object, EventArgs&gt;&gt; { ["Click"] = OnOk });
/// </code></example>
public static class UiXaml
{
    /// <summary>XAML 语言命名空间</summary>
    public static readonly XNamespace Language = "http://schemas.microsoft.com/winfx/2006/xaml";

    /// <summary>解析 XAML 文本，返回界面根元素</summary>
    /// <param name="xaml">XAML 文本</param>
    /// <param name="handlers">事件处理器表，键为事件名（如 Click），解析到同名属性时优先按事件挂接，可为空</param>
    /// <returns>根元素</returns>
    /// <exception cref="XamlException">XAML 格式错误，或引用了不支持的元素/属性</exception>
    public static UiElement Parse(String xaml, IReadOnlyDictionary<String, Action<Object, EventArgs>>? handlers = null)
    {
        if (xaml.IsNullOrEmpty()) throw new XamlException("XAML 内容为空");

        XDocument document;
        try
        {
            // 禁止 DTD 与外部解析器，避免解析不可信文本时被利用
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using var reader = XmlReader.Create(new StringReader(xaml), settings);
            document = XDocument.Load(reader);
        }
        catch (XmlException ex)
        {
            throw new XamlException($"XAML 格式错误：{ex.Message}", ex);
        }

        var node = document.Root ?? throw new XamlException("XAML 缺少根元素");
        return Build(node, handlers);
    }

    /// <summary>解析 XAML 文本并把根元素转成指定类型</summary>
    /// <typeparam name="T">根元素类型</typeparam>
    /// <param name="xaml">XAML 文本</param>
    /// <param name="handlers">事件处理器表</param>
    /// <returns>根元素</returns>
    /// <exception cref="XamlException">XAML 格式错误，或根元素类型不符</exception>
    public static T Parse<T>(String xaml, IReadOnlyDictionary<String, Action<Object, EventArgs>>? handlers = null) where T : UiElement
    {
        var root = Parse(xaml, handlers);
        return root as T ?? throw new XamlException($"根元素应为 {typeof(T).Name}，实际为 {root.GetType().Name}");
    }

    private static UiElement Build(XElement node, IReadOnlyDictionary<String, Action<Object, EventArgs>>? handlers)
    {
        var name = node.Name.LocalName;
        var element = CreateElement(name);

        foreach (var attribute in node.Attributes())
        {
            if (attribute.IsNamespaceDeclaration) continue;

            var key = attribute.Name.LocalName;
            var text = attribute.Value;

            if (attribute.Name.Namespace == Language)
            {
                if (key != "Name") throw new XamlException($"暂不支持 XAML 指令 x:{key}");
                element.Name = text;
                continue;
            }

            if (handlers != null && handlers.TryGetValue(key, out var handler))
            {
                Attach(element, key, handler);
                continue;
            }

            if (!Apply(element, key, text)) throw new XamlException($"元素 {name} 不支持属性 {key}=\"{text}\"");
        }

        // 简写文本：<Label>你好</Label> 直接写内容文本
        var content = node.Nodes().OfType<XText>().Select(t => t.Value.Trim()).Where(t => t.Length > 0).Join(" ");
        if (content.Length > 0 && !ApplyContent(element, content))
            throw new XamlException($"元素 {name} 的文本内容无处可放（既没有 Text 也没有 Content 属性）");

        foreach (var child in node.Elements()) AddChild(element, Build(child, handlers), name);

        return element;
    }

    /// <summary>把简写文本写入控件自有属性</summary>
    private static Boolean ApplyContent(UiElement element, String text) => element switch
    {
        Label label => Set(label, nameof(Label.Text), text),
        Button button => Set(button, nameof(Button.Content), text),
        ListBoxItem item => Set(item, nameof(ListBoxItem.Text), text),
        TextBox box => Set(box, nameof(TextBox.Text), text),
        _ => false,
    };

    private static void AddChild(UiElement parent, UiElement child, String name)
    {
        // 列表项交给 ListBox.AddItem，保证选择态、虚拟化等内部集合一致
        if (parent is ListBox list && child is ListBoxItem item)
        {
            list.AddItem(item.Text);
            return;
        }

        // 其余只有容器能装子元素，Label/Button/Spacer 之类叶子节点装子元素属于书写错误
        if (parent is not Panel && parent is not ContentControl && parent is not ListBox)
            throw new XamlException($"元素 {name} 不能包含子元素");

        parent.Children.Add(child);
    }

    private static UiElement CreateElement(String name) => name switch
    {
        "StackPanel" => new StackPanel(),
        "Grid" => new Grid(),
        "DockPanel" => new DockPanel(),
        "Dialog" => new Dialog(),
        "ContentControl" => new ContentControl(),
        "Label" => new Label(),
        "Button" => new Button(),
        "TextBox" => new TextBox(),
        "ListBox" => new ListBox(),
        "ListBoxItem" => new ListBoxItem(),
        "Spacer" => new Spacer(),
        _ => throw new XamlException($"不支持的元素 {name}"),
    };

    private static Boolean Apply(UiElement element, String property, String text) => element switch
    {
        Label label => Set(label, property, text),
        Button button => Set(button, property, text),
        TextBox box => Set(box, property, text),
        ListBox list => Set(list, property, text),
        ListBoxItem item => Set(item, property, text),
        StackPanel stack => Set(stack, property, text),
        Grid grid => Set(grid, property, text),
        DockPanel dock => Set(dock, property, text),
        Dialog dialog => Set(dialog, property, text),
        Spacer spacer => Set(spacer, property, text),
        ContentControl content => Set(content, property, text),
        _ => Set(element, property, text),
    };

    /// <summary>把属性文本写入元素，属性不存在或取值非法时返回假</summary>
    private static Boolean Set<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] T>(T element, String property, String text)
    {
        if (!XamlValues.TryConvert(element, property, text, out var value)) return false;

        return UiPropertyBinder.TrySet(element, property, value);
    }

    private static void Attach(UiElement element, String name, Action<Object, EventArgs> handler)
    {
        switch (element)
        {
            case Button button when name.Equals(nameof(Button.Click), StringComparison.OrdinalIgnoreCase):
                button.Click += (sender, e) => handler(sender!, e);
                break;
            case ListBox list when name.Equals(nameof(ListBox.SelectionChanged), StringComparison.OrdinalIgnoreCase):
                list.SelectionChanged += (sender, e) => handler(sender!, e);
                break;
            case TextBox box when name.Equals(nameof(TextBox.SelectionChanged), StringComparison.OrdinalIgnoreCase):
                box.SelectionChanged += (sender, e) => handler(sender!, e);
                break;
            case Dialog dialog when name.Equals(nameof(Dialog.CloseRequested), StringComparison.OrdinalIgnoreCase):
                dialog.CloseRequested += (sender, e) => handler(sender!, e);
                break;
            default:
                throw new XamlException($"元素 {element.GetType().Name} 没有可挂接的事件 {name}");
        }
    }
}

/// <summary>XAML 解析异常</summary>
public class XamlException : Exception
{
    /// <summary>实例化解析异常</summary>
    /// <param name="message">错误信息</param>
    public XamlException(String message) : base(message) { }

    /// <summary>实例化解析异常</summary>
    /// <param name="message">错误信息</param>
    /// <param name="inner">触发本次异常的内部异常</param>
    public XamlException(String message, Exception inner) : base(message, inner) { }
}