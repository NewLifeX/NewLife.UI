using NewLife.Imaging.Drawing;

namespace NewLife.UI.Controls;

/// <summary>按钮，鼠标左键在按钮内抬起视为一次点击</summary>
public class Button : InteractiveControl
{
    /// <summary>按钮文字</summary>
    public String Content { get; set; } = "";

    /// <summary>点击事件</summary>
    public event EventHandler? Click;

    /// <summary>按钮主色；为空时跟随主题强调色</summary>
    public ImageColor? Accent { get; set; }

    /// <summary>按钮文字色；为空时跟随主题强调前景色</summary>
    public ImageColor? AccentForeground { get; set; }

    /// <summary>按钮高度，逻辑像素</summary>
    public Double MinHeight { get; set; } = 32;

    /// <summary>实例化按钮，默认挂接左键抬起触发点击</summary>
    public Button() => InputHandlers.Add(OnPointerUp);

    /// <summary>按文字长度估算内容尺寸；可用宽度有限时铺满，无限时取内容宽度</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available)
    {
        var width = 0d;
        foreach (var c in Content) width += c > 0x2E80 ? 14d : 7d;
        width += 24;

        // 按钮按内容取宽，不被父级可用宽度撑满：横排容器里靠 Grow 决定是否拉伸
        return new Layout.UiSize(available.IsWidthInfinite ? width : Math.Min(width, Math.Max(0, available.Width)), MinHeight);
    }

    private void OnPointerUp(UiElement sender, Input.UiInputEvent e)
    {
        if (e.Type != Input.UiInputEventType.PointerUp || e.Button != Input.UiPointerButton.Left) return;

        e.Handled = true;
        Click?.Invoke(this, EventArgs.Empty);
    }
}
