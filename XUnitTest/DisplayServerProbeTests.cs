using System.ComponentModel;
using NewLife.UI.Linux;
using Xunit;

namespace XUnitTest;

[DisplayName("Linux 显示服务器探测")]
public class DisplayServerProbeTests
{
    [Fact]
    [DisplayName("存在 WAYLAND_DISPLAY 时判定为 Wayland")]
    public void Resolve_WaylandEnv_ReturnsWayland()
    {
        Assert.Equal(DisplayServer.Wayland, DisplayServerProbe.Resolve(true, false, null));
    }

    [Fact]
    [DisplayName("只有 DISPLAY 时判定为 X11")]
    public void Resolve_X11EnvOnly_ReturnsX11()
    {
        Assert.Equal(DisplayServer.X11, DisplayServerProbe.Resolve(false, true, null));
    }

    [Fact]
    [DisplayName("两者同时存在时优先 Wayland")]
    public void Resolve_BothEnv_PrefersWayland()
    {
        Assert.Equal(DisplayServer.Wayland, DisplayServerProbe.Resolve(true, true, null));
    }

    [Fact]
    [DisplayName("没有任何环境变量且无套接字时判定为 Unknown")]
    public void Resolve_NoEnvNoSocket_ReturnsUnknown()
    {
        Assert.Equal(DisplayServer.Unknown, DisplayServerProbe.Resolve(false, false, null));
        Assert.Equal(DisplayServer.Unknown, DisplayServerProbe.Resolve(false, false, ""));
    }

    [Fact]
    [DisplayName("只有 Wayland 套接字文件时判定为 Wayland")]
    public void Resolve_WaylandSocketOnly_ReturnsWayland()
    {
        var socket = Path.Combine(Path.GetTempPath(), $"wayland-test-{Guid.NewGuid():N}");
        try
        {
            File.WriteAllBytes(socket, []);
            Assert.Equal(DisplayServer.Wayland, DisplayServerProbe.Resolve(false, false, socket));
        }
        finally
        {
            try { File.Delete(socket); } catch { }
        }
    }

    [Fact]
    [DisplayName("套接字路径不存在时不算 Wayland")]
    public void Resolve_MissingSocket_ReturnsUnknown()
    {
        var socket = Path.Combine(Path.GetTempPath(), $"wayland-missing-{Guid.NewGuid():N}");
        Assert.Equal(DisplayServer.Unknown, DisplayServerProbe.Resolve(false, false, socket));
    }

    [Fact]
    [DisplayName("Detect 在无图形环境下返回确定类型而不抛异常")]
    public void Detect_NoDisplay_DoesNotThrow()
    {
        var value = DisplayServerProbe.Detect();
        Assert.True(Enum.IsDefined(value));
    }
}
