namespace NewLife.UI.Bridging;

/// <summary>控件实现来源：系统原生控件或 Imaging 自绘</summary>
public enum UiControlBackend
{
    /// <summary>Imaging 自绘</summary>
    Imaging,

    /// <summary>系统原生控件</summary>
    Native,
}

/// <summary>控件桥接契约：统一原生控件与 Imaging 自绘控件的创建和生命周期边界</summary>
public interface IUiControlBridge
{
    /// <summary>控件类型名称</summary>
    String ControlType { get; }

    /// <summary>实际实现来源</summary>
    UiControlBackend Backend { get; }

    /// <summary>桥接是否可用</summary>
    Boolean IsAvailable { get; }

    /// <summary>创建对应控件；原生不可用时返回自绘控件</summary>
    /// <returns>界面元素</returns>
    UiElement Create();
}

/// <summary>控件适配边界：按平台能力和桥接可用性在原生控件与自绘控件之间选择</summary>
public sealed class UiControlBridge
{
    /// <summary>当前平台能力</summary>
    public UiPlatformCapabilities Capabilities { get; }

    /// <summary>最近一次选择的诊断信息</summary>
    public UiBridgeDiagnostics Diagnostics { get; } = new();

    /// <summary>实例化适配边界</summary>
    /// <param name="capabilities">平台能力；为空时使用全能力</param>
    public UiControlBridge(UiPlatformCapabilities? capabilities = null)
    {
        Capabilities = capabilities ?? UiPlatformCapabilities.All;
    }

    /// <summary>选择桥接实现：原生可用且平台声明原生控件能力时使用原生，否则回退 Imaging</summary>
    /// <param name="native">原生桥接</param>
    /// <param name="fallback">自绘桥接</param>
    /// <returns>选中的桥接</returns>
    public IUiControlBridge Select(IUiControlBridge? native, IUiControlBridge fallback)
    {
        if (fallback == null) throw new ArgumentNullException(nameof(fallback));
        Diagnostics.Clear();
        if (native == null)
        {
            Diagnostics.Add("native bridge missing; fallback to Imaging");
            return fallback;
        }
        if (!Capabilities.IsAvailable(UiPlatformCapability.NativeControl))
        {
            Diagnostics.Add("platform native control capability unavailable; fallback to Imaging");
            return fallback;
        }
        if (!native.IsAvailable)
        {
            Diagnostics.Add($"{native.ControlType} native bridge unavailable; fallback to Imaging");
            return fallback;
        }
        return native;
    }

    /// <summary>按控件类型创建元素；原生不可用时回退到 Imaging</summary>
    /// <param name="type">控件类型</param>
    /// <param name="native">原生桥接</param>
    /// <param name="fallback">自绘桥接</param>
    /// <returns>界面元素</returns>
    public UiElement Create(String type, IUiControlBridge? native, IUiControlBridge fallback)
    {
        if (String.IsNullOrEmpty(type)) throw new ArgumentException("控件类型不能为空", nameof(type));
        var bridge = Select(native, fallback);
        try
        {
            return bridge.Create();
        }
        catch (Exception ex) when (!ReferenceEquals(bridge, fallback))
        {
            Diagnostics.Add($"{type} native creation failed: {ex.Message}; fallback to Imaging");
            return fallback.Create();
        }
    }
}

/// <summary>基于工厂的通用桥接实现，供平台或外部扩展注册</summary>
public sealed class UiFactoryControlBridge : IUiControlBridge
{
    private readonly Func<UiElement> _factory;

    /// <inheritdoc/>
    public String ControlType { get; }

    /// <inheritdoc/>
    public UiControlBackend Backend { get; }

    /// <inheritdoc/>
    public Boolean IsAvailable { get; }

    /// <summary>实例化工厂桥接</summary>
    /// <param name="controlType">控件类型</param>
    /// <param name="backend">实现来源</param>
    /// <param name="factory">创建工厂</param>
    /// <param name="isAvailable">是否可用</param>
    public UiFactoryControlBridge(String controlType, UiControlBackend backend, Func<UiElement> factory, Boolean isAvailable = true)
    {
        ControlType = controlType;
        Backend = backend;
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        IsAvailable = isAvailable;
    }

    /// <inheritdoc/>
    public UiElement Create() => _factory();
}
