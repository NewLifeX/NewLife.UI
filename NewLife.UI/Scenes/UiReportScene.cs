using NewLife.UI.Controls;
using NewLife.UI.Layout;

namespace NewLife.UI.Scenes;

/// <summary>报表场景：网格、分组与预览导出入口</summary>
public sealed class UiReportScene
{
    /// <summary>报表标题</summary>
    public String Title { get; set; } = "报表";

    /// <summary>表头</summary>
    public IList<String> Headers { get; } = [];

    /// <summary>行数据</summary>
    public IList<IList<String>> Rows { get; } = [];

    /// <summary>构建界面树</summary>
    /// <returns>根元素</returns>
    public UiElement Build()
    {
        var root = new StackPanel { Spacing = 8, Padding = new UiThickness(12) };
        root.Children.Add(new Label { Text = Title, FontSize = 20, FontWeight = 600 });

        var columns = Math.Max(1, Headers.Count);
        var grid = new Grid { Columns = columns, RowSpacing = 4, ColumnSpacing = 8 };
        foreach (var header in Headers) grid.Children.Add(new Label { Text = header, FontWeight = 600 });
        foreach (var row in Rows)
        {
            for (var i = 0; i < columns; i++) grid.Children.Add(new Label { Text = i < row.Count ? row[i] : "" });
        }
        root.Children.Add(grid);

        var actions = new StackPanel { Orientation = Layout.UiOrientation.Horizontal, Spacing = 8 };
        actions.Children.Add(new Button { Content = "打印预览", Variant = UiButtonVariant.Secondary });
        actions.Children.Add(new Button { Content = "导出 PNG", Variant = UiButtonVariant.Secondary });
        root.Children.Add(actions);
        return root;
    }

    /// <summary>把当前报表导出为 PNG 字节</summary>
    /// <param name="width">逻辑宽度</param>
    /// <param name="height">逻辑高度</param>
    /// <returns>PNG 字节</returns>
    public Byte[] ExportPng(Int32 width = 800, Int32 height = 600) =>
        Drawing.UiRenderer.RenderToPng(Build(), width, height);
}
