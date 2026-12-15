namespace NewLife.UI.Accessibility;

/// <summary>输入法组合状态：记录预编辑文本与光标位置</summary>
public sealed class UiImeComposition
{
    /// <summary>预编辑文本</summary>
    public String Text { get; private set; } = "";

    /// <summary>光标位置</summary>
    public Int32 Cursor { get; private set; }

    /// <summary>是否正在组合</summary>
    public Boolean IsComposing { get; private set; }

    /// <summary>开始或更新组合</summary>
    /// <param name="text">预编辑文本</param>
    /// <param name="cursor">光标位置</param>
    public void Update(String text, Int32 cursor = -1)
    {
        Text = text ?? "";
        Cursor = cursor < 0 ? Text.Length : Math.Clamp(cursor, 0, Text.Length);
        IsComposing = Text.Length > 0;
    }

    /// <summary>提交组合结果并结束组合</summary>
    /// <returns>提交的文本</returns>
    public String Commit()
    {
        var result = Text;
        Text = "";
        Cursor = 0;
        IsComposing = false;
        return result;
    }

    /// <summary>取消组合</summary>
    public void Cancel()
    {
        Text = "";
        Cursor = 0;
        IsComposing = false;
    }
}

/// <summary>剪贴板抽象：主包只定义契约，平台桥接包决定具体实现</summary>
public interface IUiClipboard
{
    /// <summary>读取文本；无内容时返回 null</summary>
    /// <returns>文本</returns>
    String? GetText();

    /// <summary>写入文本</summary>
    /// <param name="text">文本</param>
    void SetText(String text);
}

/// <summary>内存剪贴板，供无平台环境与测试使用</summary>
public sealed class UiMemoryClipboard : IUiClipboard
{
    private String _text = "";

    /// <inheritdoc/>
    public String? GetText() => _text;

    /// <inheritdoc/>
    public void SetText(String text) => _text = text ?? "";
}

/// <summary>语言服务：管理输入法、剪贴板与当前语言标记</summary>
public sealed class UiInputServices
{
    /// <summary>输入法组合状态</summary>
    public UiImeComposition Ime { get; } = new();

    /// <summary>剪贴板</summary>
    public IUiClipboard Clipboard { get; set; } = new UiMemoryClipboard();

    /// <summary>当前语言标记，如 zh-CN、en-US</summary>
    public String Language { get; set; } = "zh-CN";

    /// <summary>高 DPI 字体缩放倍数</summary>
    public Double FontScale { get; set; } = 1;

    /// <summary>处理文本输入；组合期间只更新预编辑，提交后返回最终文本</summary>
    /// <param name="text">输入文本</param>
    /// <param name="commit">是否提交</param>
    /// <returns>可插入到输入框的文本；组合中返回空串</returns>
    public String ProcessInput(String text, Boolean commit = true)
    {
        if (commit)
        {
            if (Ime.IsComposing)
            {
                Ime.Update(Ime.Text + text);
                return Ime.Commit();
            }
            return text ?? "";
        }

        Ime.Update(text);
        return "";
    }
}
