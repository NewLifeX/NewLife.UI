using NewLife.UI.Controls;
using NewLife.UI.Layout;

namespace NewLife.UI.Scenes;

/// <summary>报警级别</summary>
public enum UiAlarmLevel
{
    /// <summary>信息</summary>
    Info,
    /// <summary>警告</summary>
    Warning,
    /// <summary>严重</summary>
    Critical,
}

/// <summary>设备事件条目</summary>
/// <param name="Time">时间文字</param>
/// <param name="Message">事件内容</param>
/// <param name="Level">报警级别</param>
public readonly record struct UiDeviceEvent(String Time, String Message, UiAlarmLevel Level);

/// <summary>操作类 HMI 场景：设备状态指示、报警条、参数表单与设备事件区</summary>
public sealed class UiHmiScene
{
    /// <summary>标题</summary>
    public String Title { get; set; } = "操作面板";

    /// <summary>设备状态文字</summary>
    public String Status { get; set; } = "运行中";

    /// <summary>当前报警</summary>
    public String? Alarm { get; set; }

    /// <summary>报警级别</summary>
    public UiAlarmLevel AlarmLevel { get; set; } = UiAlarmLevel.Info;

    /// <summary>参数键值</summary>
    public IDictionary<String, String> Parameters { get; } = new Dictionary<String, String>(StringComparer.OrdinalIgnoreCase);

    /// <summary>设备事件列表</summary>
    public IList<UiDeviceEvent> Events { get; } = [];

    /// <summary>构建界面树</summary>
    /// <returns>根元素</returns>
    public UiElement Build()
    {
        var root = new StackPanel { Spacing = 8, Padding = new UiThickness(12) };
        root.Children.Add(new Label { Text = Title, FontSize = 20, FontWeight = 600 });
        root.Children.Add(new Label { Text = "状态：" + Status });

        var alarmText = String.IsNullOrEmpty(Alarm) ? "无报警" : $"报警：{Alarm}";
        root.Children.Add(new Label
        {
            Text = alarmText,
            Background = AlarmLevel == UiAlarmLevel.Critical ? NewLife.Imaging.Drawing.ImageColor.FromRgb(0xC6, 0x28, 0x28) : null,
            Foreground = AlarmLevel == UiAlarmLevel.Critical ? NewLife.Imaging.Drawing.ImageColor.FromRgb(0xFF, 0xFF, 0xFF) : null,
        });

        foreach (var item in Parameters)
        {
            var row = new StackPanel { Orientation = UiOrientation.Horizontal, Spacing = 8 };
            row.Children.Add(new Label { Text = item.Key, Width = 80 });
            row.Children.Add(new TextBox { Text = item.Value, Grow = 1 });
            root.Children.Add(row);
        }

        var events = new ListBox { IsVirtualized = true };
        foreach (var item in Events) events.AddItem($"[{item.Time}] {item.Message}");
        root.Children.Add(events);
        return root;
    }
}
