using NewLife.UI.Layout;

namespace NewLife.UI.Diagnostics;

/// <summary>诊断开关：控制是否收集元素树、布局框与失效原因等诊断信息</summary>
public static class UiDiagnosticsOptions
{
    /// <summary>是否启用诊断收集；默认开启，可在发布热路径关闭</summary>
    public static Boolean Enabled { get; set; } = true;
}

/// <summary>布局框诊断节点</summary>
/// <param name="Name">元素名称</param>
/// <param name="Bounds">窗口坐标</param>
public readonly record struct UiLayoutBox(String? Name, UiRect Bounds);

/// <summary>元素失效原因记录</summary>
/// <param name="Name">元素名称</param>
/// <param name="Flags">失效标记</param>
public readonly record struct UiInvalidationRecord(String? Name, UiInvalidation Flags);

/// <summary>诊断快照：收集元素树、布局框、失效标记与平台能力信息</summary>
public sealed class UiDiagnosticsSnapshot
{
    /// <summary>元素总数</summary>
    public Int32 ElementCount { get; init; }

    /// <summary>布局框列表</summary>
    public IReadOnlyList<UiLayoutBox> Boxes { get; init; } = [];

    /// <summary>当前存在失效标记的元素</summary>
    public IReadOnlyList<UiInvalidationRecord> Invalidations { get; init; } = [];

    /// <summary>平台能力</summary>
    public Bridging.UiPlatformCapabilities? Capabilities { get; init; }
}

/// <summary>运行时诊断：按需快照界面树，开发模式可关闭</summary>
public static class UiDiagnostics
{
    /// <summary>采集当前界面诊断快照</summary>
    /// <param name="root">根元素</param>
    /// <param name="capabilities">平台能力，可为空</param>
    /// <returns>诊断快照；诊断未启用时返回空快照</returns>
    public static UiDiagnosticsSnapshot Capture(UiElement root, Bridging.UiPlatformCapabilities? capabilities = null)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));
        if (!UiDiagnosticsOptions.Enabled) return new() { Capabilities = capabilities };

        var count = 0;
        var boxes = new List<UiLayoutBox>();
        var invalidations = new List<UiInvalidationRecord>();
        Walk(root, ref count, boxes, invalidations);
        return new() { ElementCount = count, Boxes = boxes, Invalidations = invalidations, Capabilities = capabilities };
    }

    private static void Walk(UiElement element, ref Int32 count, List<UiLayoutBox> boxes, List<UiInvalidationRecord> invalidations)
    {
        count++;
        boxes.Add(new(element.Name, element.GetBoundsInWindow()));
        if (element.Invalidation != UiInvalidation.None) invalidations.Add(new(element.Name, element.Invalidation));
        foreach (var child in element.Children) Walk(child, ref count, boxes, invalidations);
    }
}
