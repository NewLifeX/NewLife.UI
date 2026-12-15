using NewLife.UI.Controls;
using NewLife.UI.Layout;

namespace NewLife.UI.Scenes;

/// <summary>监控数据点</summary>
/// <param name="Label">采样时间/标签</param>
/// <param name="Value">数值</param>
public readonly record struct UiMetricPoint(String Label, Double Value);

/// <summary>展示类监控面板：状态卡片、指标曲线、仪表和日志流</summary>
public sealed class UiMonitoringScene
{
    /// <summary>标题</summary>
    public String Title { get; set; } = "监控面板";

    /// <summary>状态卡片文字</summary>
    public IList<String> Cards { get; } = [];

    /// <summary>实时曲线数据</summary>
    public IList<UiMetricPoint> Metrics { get; } = [];

    /// <summary>仪表当前值（0-100）</summary>
    public Double GaugeValue { get; set; }

    /// <summary>日志流</summary>
    public IList<String> Logs { get; } = [];

    /// <summary>自动刷新间隔毫秒；0 表示关闭</summary>
    public Int32 RefreshInterval { get; set; }

    /// <summary>构建界面树</summary>
    /// <returns>根元素</returns>
    public UiElement Build()
    {
        var root = new StackPanel { Spacing = 8, Padding = new UiThickness(12) };
        root.Children.Add(new Label { Text = Title, FontSize = 20, FontWeight = 600 });

        var cards = new Grid { Columns = Math.Max(1, Cards.Count) };
        foreach (var card in Cards) cards.Children.Add(new Label { Text = card, Background = NewLife.Imaging.Drawing.ImageColor.FromRgb(0xF5, 0xF5, 0xF5), CornerRadius = 8 });
        root.Children.Add(cards);

        root.Children.Add(new Label { Text = $"当前值：{GaugeValue:0.#}" });
        foreach (var metric in Metrics) root.Children.Add(new Label { Text = $"{metric.Label}  {metric.Value:0.##}" });

        var logs = new ListBox { IsVirtualized = true };
        foreach (var log in Logs) logs.AddItem(log);
        root.Children.Add(logs);
        return root;
    }
}
