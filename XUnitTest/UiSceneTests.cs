using System.ComponentModel;
using NewLife.UI.Controls;
using NewLife.UI.Scenes;
using Xunit;

namespace XUnitTest;

[DisplayName("工控与办公场景")]
public class UiSceneTests
{
    [Fact]
    [DisplayName("HMI 场景包含状态、报警、参数与事件区")]
    public void Hmi_Build_ContainsExpectedControls()
    {
        var scene = new UiHmiScene { Alarm = "超温", AlarmLevel = UiAlarmLevel.Critical };
        scene.Parameters["速度"] = "100";
        scene.Events.Add(new UiDeviceEvent("10:00", "启动", UiAlarmLevel.Info));

        var root = scene.Build();

        Assert.IsType<StackPanel>(root);
        Assert.True(root.Children.Count >= 4);
        Assert.Contains(root.Children.OfType<Label>(), l => l.Text.Contains("超温"));
    }

    [Fact]
    [DisplayName("监控面板包含状态卡片、指标与日志")]
    public void Monitoring_Build_ContainsMetricsAndLogs()
    {
        var scene = new UiMonitoringScene { GaugeValue = 42 };
        scene.Cards.Add("温度");
        scene.Metrics.Add(new UiMetricPoint("10:00", 12.5));
        scene.Logs.Add("启动完成");

        var root = scene.Build();

        Assert.IsType<StackPanel>(root);
        Assert.Contains(root.Children.OfType<Label>(), l => l.Text.Contains("42"));
    }

    [Fact]
    [DisplayName("日志屏支持过滤与导出")]
    public void Log_FilterAndExport()
    {
        var scene = new UiLogScene();
        scene.Append("error: overload");
        scene.Append("info: boot");

        scene.SetFilter("error");

        Assert.Single(scene.Entries);
        Assert.Contains("error", scene.Export());
        scene.SetFilter("");
        Assert.Equal(2, scene.Entries.Count);
    }

    [Fact]
    [DisplayName("报表场景生成网格并能导出 PNG")]
    public void Report_ExportPng_ReturnsPng()
    {
        var scene = new UiReportScene();
        scene.Headers.Add("名称");
        scene.Headers.Add("值");
        scene.Rows.Add(["A", "1"]);

        var root = scene.Build();
        var png = scene.ExportPng(320, 240);

        Assert.IsType<StackPanel>(root);
        Assert.True(png.Length > 8);
        Assert.Equal(new Byte[] { 0x89, 0x50, 0x4E, 0x47 }, png.Take(4).ToArray());
    }

    [Fact]
    [DisplayName("办公场景构建表单、文件列表与对话框")]
    public void Office_Build_ContainsFormAndDialog()
    {
        var scene = new UiOfficeScene();
        scene.Files.Add("a.txt");
        var root = scene.Build();

        Assert.Contains(root.Children, c => c is Dialog);
        Assert.Contains(root.Children.OfType<ListBox>(), l => l.Children.Count == 1);
    }
}
