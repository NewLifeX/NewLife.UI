namespace NewLife.UI.Controls;

/// <summary>按钮外观档位，对应 Fluent 的主按钮、次按钮与文字按钮</summary>
public enum UiButtonVariant
{
    /// <summary>主按钮：强调色填充，用于页面主操作</summary>
    Primary,

    /// <summary>次按钮：表面色填充加边框，用于并列的次要操作</summary>
    Secondary,

    /// <summary>文字按钮：无底色，强调色文字与悬停底色，用于轻量操作</summary>
    Ghost,
}
