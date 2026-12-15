using NewLife.UI.Controls;

namespace NewLife.UI.Accessibility;

/// <summary>无障碍节点快照：从界面树提取的名称、角色与可用状态</summary>
/// <param name="Element">对应元素</param>
/// <param name="Name">可访问名称</param>
/// <param name="Role">语义角色</param>
/// <param name="IsEnabled">是否可用</param>
public readonly record struct UiAccessibilityNode(UiElement Element, String Name, UiAccessibilityRole Role, Boolean IsEnabled);

/// <summary>无障碍树查询：按现有界面树生成辅助技术可消费的语义节点</summary>
public static class UiAccessibilityTree
{
    /// <summary>深度优先收集可见的无障碍节点</summary>
    /// <param name="root">根元素</param>
    /// <returns>语义节点列表</returns>
    public static IReadOnlyList<UiAccessibilityNode> Collect(UiElement root)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));
        var list = new List<UiAccessibilityNode>();
        CollectCore(root, list);
        return list;
    }

    /// <summary>获取元素应暴露的可访问名称；显式名称优先，其次由控件文本推导</summary>
    /// <param name="element">目标元素</param>
    /// <returns>名称，可能为空</returns>
    public static String GetName(UiElement element)
    {
        if (element == null) throw new ArgumentNullException(nameof(element));
        if (!String.IsNullOrEmpty(element.Accessibility.Name)) return element.Accessibility.Name;
        if (!String.IsNullOrEmpty(element.Name)) return element.Name!;
        return element switch
        {
            Button button => button.Content,
            Label label => label.Text,
            TextBox box => box.Text,
            ListBoxItem item => item.Text,
            _ => "",
        };
    }

    /// <summary>获取元素语义角色；显式角色优先，否则按控件类型推断</summary>
    /// <param name="element">目标元素</param>
    /// <returns>语义角色</returns>
    public static UiAccessibilityRole GetRole(UiElement element)
    {
        if (element?.Accessibility.Role != UiAccessibilityRole.None) return element!.Accessibility.Role;
        return element switch
        {
            Button => UiAccessibilityRole.Button,
            TextBox => UiAccessibilityRole.TextBox,
            Label => UiAccessibilityRole.Label,
            ListBox => UiAccessibilityRole.List,
            ListBoxItem => UiAccessibilityRole.ListItem,
            _ => UiAccessibilityRole.None,
        };
    }

    private static void CollectCore(UiElement element, List<UiAccessibilityNode> list)
    {
        if (!element.IsLayoutVisible || !element.Accessibility.IsAccessible) return;
        var enabled = element is not Control { IsEnabled: false };
        list.Add(new(element, GetName(element), GetRole(element), enabled));
        foreach (var child in element.Children) CollectCore(child, list);
    }
}
