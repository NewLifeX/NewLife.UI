using System.ComponentModel;
using NewLife.UI.Android;
using Xunit;

namespace XUnitTest;

[DisplayName("移动后端探测")]
public class AndroidProbeTests
{
    [Fact]
    [DisplayName("桌面环境判定为非 Android")]
    public void IsAndroid_FalseOnDesktop()
    {
        Assert.False(Jni.IsAndroid);
    }

    [Fact]
    [DisplayName("桌面环境没有 JVM，探测安全返回 false")]
    public void TryGetCreatedVm_FalseWithoutJvm()
    {
        Assert.False(Jni.TryGetCreatedVm(out var vm));
        Assert.Equal(IntPtr.Zero, vm);
    }

    [Fact]
    [DisplayName("缺少 libandroid 时从 Surface 取窗口返回零而不抛异常")]
    public void FromSurface_WithoutAndroidLib_ReturnsZero()
    {
        Assert.Equal(IntPtr.Zero, Jni.FromSurface(new IntPtr(1), new IntPtr(2)));
    }

    [Fact]
    [DisplayName("空指针输入直接返回零")]
    public void FromSurface_NullInput_ReturnsZero()
    {
        Assert.Equal(IntPtr.Zero, Jni.FromSurface(IntPtr.Zero, IntPtr.Zero));
    }

    [Fact]
    [DisplayName("释放零窗口与设置尺寸在无原生库时安全返回")]
    public void NativeWindow_Helpers_AreSafe()
    {
        Jni.ReleaseNativeWindow(IntPtr.Zero);

        Assert.Equal(-1, Jni.SetBuffersGeometry(IntPtr.Zero, 100, 100));
    }
}
