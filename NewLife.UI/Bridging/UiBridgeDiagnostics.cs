namespace NewLife.UI.Bridging;

/// <summary>桥接降级诊断：记录一次选择中发生的原生能力不可用原因</summary>
public sealed class UiBridgeDiagnostics
{
    private readonly List<String> _messages = [];

    /// <summary>诊断消息列表</summary>
    public IReadOnlyList<String> Messages => _messages;

    /// <summary>是否发生过降级</summary>
    public Boolean HasFallback => _messages.Count > 0;

    /// <summary>记录降级原因</summary>
    /// <param name="message">原因说明</param>
    public void Add(String message)
    {
        if (!String.IsNullOrEmpty(message)) _messages.Add(message);
    }

    /// <summary>清空诊断消息</summary>
    public void Clear() => _messages.Clear();
}
