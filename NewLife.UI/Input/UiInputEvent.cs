namespace NewLife.UI.Input;

/// <summary>输入事件类型</summary>
public enum UiInputEventType
{
    /// <summary>指针（鼠标或触摸）按下</summary>
    PointerDown,

    /// <summary>指针移动</summary>
    PointerMove,

    /// <summary>指针抬起</summary>
    PointerUp,

    /// <summary>指针进入元素</summary>
    PointerEnter,

    /// <summary>指针离开元素</summary>
    PointerLeave,

    /// <summary>滚轮滚动</summary>
    Wheel,

    /// <summary>按键按下</summary>
    KeyDown,

    /// <summary>按键抬起</summary>
    KeyUp,

    /// <summary>文本输入</summary>
    TextInput,
}

/// <summary>鼠标按键</summary>
public enum UiPointerButton
{
    /// <summary>无按键，移动事件使用</summary>
    None,

    /// <summary>左键</summary>
    Left,

    /// <summary>右键</summary>
    Right,

    /// <summary>中键</summary>
    Middle,
}

/// <summary>界面输入事件，坐标统一为逻辑像素；由平台后端采集后交给界面树派发</summary>
public sealed class UiInputEvent
{
    /// <summary>事件类型</summary>
    public UiInputEventType Type { get; init; }

    /// <summary>窗口逻辑像素坐标，键盘事件忽略</summary>
    public Double X { get; init; }

    /// <summary>窗口逻辑像素坐标，键盘事件忽略</summary>
    public Double Y { get; init; }

    /// <summary>鼠标按键</summary>
    public UiPointerButton Button { get; init; }

    /// <summary>滚轮增量，正数向下</summary>
    public Double Delta { get; init; }

    /// <summary>虚拟键码或字符编码</summary>
    public Int32 KeyCode { get; init; }

    /// <summary>文本内容，仅 <see cref="UiInputEventType.TextInput"/> 使用</summary>
    public String? Text { get; init; }

    /// <summary>是否已被处理，用于冒泡阶段提前终止</summary>
    public Boolean Handled { get; set; }

    /// <summary>创建指针事件</summary>
    /// <param name="type">事件类型</param>
    /// <param name="x">横坐标</param>
    /// <param name="y">纵坐标</param>
    /// <param name="button">鼠标按键</param>
    /// <returns>输入事件</returns>
    public static UiInputEvent Pointer(UiInputEventType type, Double x, Double y, UiPointerButton button = UiPointerButton.None) =>
        new() { Type = type, X = x, Y = y, Button = button };
}

/// <summary>命中测试结果</summary>
/// <param name="Element">命中的元素</param>
/// <param name="X">相对该元素左上角的横坐标</param>
/// <param name="Y">相对该元素左上角的纵坐标</param>
public readonly record struct UiHitResult(UiElement Element, Double X, Double Y);
