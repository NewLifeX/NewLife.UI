namespace NewLife.UI.Accessibility;

/// <summary>无障碍语义角色，描述元素在辅助技术中的用途</summary>
public enum UiAccessibilityRole
{
    /// <summary>无特定语义</summary>
    None,
    /// <summary>按钮</summary>
    Button,
    /// <summary>文本输入</summary>
    TextBox,
    /// <summary>标签</summary>
    Label,
    /// <summary>列表</summary>
    List,
    /// <summary>列表项</summary>
    ListItem,
}

/// <summary>元素的无障碍语义：名称、角色、说明与是否可由辅助技术访问</summary>
public sealed class UiAccessibilitySemantics
{
    /// <summary>元素</summary>
    public UiElement Element { get; }

    /// <summary>可访问名称</summary>
    public String Name { get; set; } = "";

    /// <summary>语义角色</summary>
    public UiAccessibilityRole Role { get; set; }

    /// <summary>辅助说明</summary>
    public String Description { get; set; } = "";

    /// <summary>是否对辅助技术可用</summary>
    public Boolean IsAccessible { get; set; } = true;

    /// <summary>实例化语义</summary>
    /// <param name="element">元素</param>
    public UiAccessibilitySemantics(UiElement element)
    {
        Element = element ?? throw new ArgumentNullException(nameof(element));
    }
}
