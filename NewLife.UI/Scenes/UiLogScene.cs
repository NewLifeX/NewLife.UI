using NewLife.UI.Controls;
using NewLife.UI.Layout;

namespace NewLife.UI.Scenes;

/// <summary>日志屏场景：虚拟化长列表、过滤、搜索、自动滚动与导出</summary>
public sealed class UiLogScene
{
    private readonly List<String> _all = [];

    /// <summary>显示中的日志条目</summary>
    public IList<String> Entries { get; } = [];

    /// <summary>过滤关键字</summary>
    public String Filter { get; private set; } = "";

    /// <summary>是否自动滚动到末尾</summary>
    public Boolean AutoScroll { get; set; } = true;

    /// <summary>追加日志</summary>
    /// <param name="line">日志文本</param>
    public void Append(String line)
    {
        _all.Add(line ?? "");
        if (Matches(line)) Entries.Add(line ?? "");
    }

    /// <summary>设置过滤关键字并重建可见条目</summary>
    /// <param name="keyword">关键字，为空表示不过滤</param>
    public void SetFilter(String? keyword)
    {
        Filter = keyword?.Trim() ?? "";
        Entries.Clear();
        foreach (var line in _all) if (Matches(line)) Entries.Add(line);
    }

    /// <summary>导出当前可见条目为多行文本</summary>
    /// <returns>文本</returns>
    public String Export() => String.Join(Environment.NewLine, Entries);

    /// <summary>构建界面树</summary>
    /// <returns>根元素</returns>
    public UiElement Build()
    {
        var root = new StackPanel { Spacing = 8, Padding = new UiThickness(12) };
        root.Children.Add(new TextBox { Placeholder = "搜索日志", Text = Filter });
        var list = new ListBox { IsVirtualized = true, ItemHeight = 24 };
        foreach (var line in Entries) list.AddItem(line);
        root.Children.Add(list);
        return root;
    }

    private Boolean Matches(String? line) => String.IsNullOrEmpty(Filter) || (line != null && line.Contains(Filter, StringComparison.OrdinalIgnoreCase));
}
