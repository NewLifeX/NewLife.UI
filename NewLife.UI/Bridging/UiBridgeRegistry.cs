namespace NewLife.UI.Bridging;

/// <summary>外部桥接注册表：按控件类型解析可选的外部桥接实现，不改变主包对第三方库的依赖边界</summary>
public sealed class UiBridgeRegistry
{
    private readonly Dictionary<String, List<IUiControlBridge>> _bridges = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>注册外部桥接</summary>
    /// <param name="bridge">桥接实现</param>
    public void Register(IUiControlBridge bridge)
    {
        if (bridge == null) throw new ArgumentNullException(nameof(bridge));
        if (!_bridges.TryGetValue(bridge.ControlType, out var list))
        {
            list = [];
            _bridges[bridge.ControlType] = list;
        }
        list.RemoveAll(x => x.Backend == bridge.Backend);
        list.Add(bridge);
    }

    /// <summary>按控件类型和来源查找桥接</summary>
    /// <param name="controlType">控件类型</param>
    /// <param name="backend">来源</param>
    /// <returns>桥接；未注册时返回 null</returns>
    public IUiControlBridge? Find(String controlType, UiControlBackend backend)
    {
        if (String.IsNullOrEmpty(controlType)) return null;
        return _bridges.TryGetValue(controlType, out var list) ? list.Find(x => x.Backend == backend) : null;
    }

    /// <summary>按控件类型列出已注册桥接</summary>
    /// <param name="controlType">控件类型</param>
    /// <returns>桥接列表</returns>
    public IReadOnlyList<IUiControlBridge> FindAll(String controlType)
    {
        if (String.IsNullOrEmpty(controlType)) return [];
        return _bridges.TryGetValue(controlType, out var list) ? list : [];
    }

    /// <summary>移除指定控件类型的外部桥接</summary>
    /// <param name="controlType">控件类型</param>
    /// <returns>移除数量</returns>
    public Int32 Remove(String controlType) => _bridges.Remove(controlType) ? 1 : 0;
}
