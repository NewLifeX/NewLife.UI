using NewLife.UI.Hosting;
using NewLife.UI.Layout;

namespace NewLife.UI.Rendering;

/// <summary>宿主布局驱动：管理离屏宿主与逻辑尺寸、缩放的同步。
/// 窗口类宿主（iOS、Mac Catalyst 等）在每次尺寸或缩放变化时调用，避免各自实现时漏掉缩放同步</summary>
public sealed class UiHostDriver
{
    private OffscreenHost? _host;

    /// <summary>底层离屏宿主，尚未初始化时为 null</summary>
    public OffscreenHost? Host => _host;

    /// <summary>当前逻辑尺寸</summary>
    public UiSize Size { get; private set; }

    /// <summary>当前缩放比例</summary>
    public Double Scaling { get; private set; } = 1;

    /// <summary>按新的逻辑尺寸与缩放驱动一次布局。
    /// 首次调用创建宿主，之后同步缩放并调整尺寸。尺寸或缩放非法时不做任何事并返回 false</summary>
    /// <param name="root">界面根元素</param>
    /// <param name="size">逻辑像素尺寸</param>
    /// <param name="scaling">设备缩放比例</param>
    /// <returns>宿主可用并完成布局时为真</returns>
    public Boolean Update(UiElement? root, UiSize size, Double scaling)
    {
        if (root == null) return false;
        if (size.Width <= 0 || size.Height <= 0) return false;

        if (!UiScaling.IsValid(scaling)) scaling = 1;

        Size = size;
        Scaling = scaling;

        if (_host == null)
        {
            _host = new OffscreenHost(root, size) { Scaling = scaling };
            _host.RunLayout();
            return true;
        }

        // 缩放可能随窗口跨屏拖动而变化，每次都要同步，否则帧尺寸会停在初值
        _host.Scaling = scaling;
        _host.Resize(size);
        _host.RunLayout();
        return true;
    }

    /// <summary>按当前尺寸与缩放算出渲染帧的物理像素宽高；宿主据此决定是否跳过渲染</summary>
    /// <param name="width">物理像素宽度</param>
    /// <param name="height">物理像素高度</param>
    /// <returns>尺寸有效、可以渲染时为真</returns>
    public Boolean TryGetFrameSize(out Int32 width, out Int32 height)
    {
        width = 0;
        height = 0;
        if (_host == null) return false;

        width = UiScaling.ToPhysical(_host.ClientSize.Width, Scaling);
        height = UiScaling.ToPhysical(_host.ClientSize.Height, Scaling);
        return width > 0 && height > 0;
    }
}
