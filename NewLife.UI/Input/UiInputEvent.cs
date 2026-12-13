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
    public UiPointerButton Button { get; set; }

    /// <summary>滚轮增量，正数向下</summary>
    public Double Delta { get; set; }

    /// <summary>虚拟键码或字符编码</summary>
    public Int32 KeyCode { get; init; }

    /// <summary>是否按下 Shift，用于扩展选区</summary>
    public Boolean IsShiftDown { get; init; }

    /// <summary>是否按下 Ctrl，用于快捷键组合</summary>
    public Boolean IsControlDown { get; init; }

    /// <summary>文本内容，仅 <see cref="UiInputEventType.TextInput"/> 使用</summary>
    public String? Text { get; init; }

    /// <summary>命中结果带来的局部纵坐标；非路由命中时为 -1，供控件免去二次换算</summary>
    public Double LocalY { get; set; } = -1;

    /// <summary>命中结果带来的局部横坐标；非路由命中时为 -1</summary>
    public Double LocalX { get; set; } = -1;

    /// <summary>本次事件的命中元素，供控件判断局部坐标属于哪个元素</summary>
    public UiElement? Source { get; set; }

    /// <summary>是否已被处理，用于冒泡阶段提前终止</summary>
    public Boolean Handled { get; set; }

    /// <summary>创建指针事件</summary>
    /// <param name="type">事件类型</param>
    /// <param name="x">横坐标</param>
    /// <param name="y">纵坐标</param>
    /// <param name="button">鼠标按键</param>
    /// <param name="delta">滚轮增量，正数向下；非滚轮事件忽略</param>
    /// <returns>输入事件</returns>
    public static UiInputEvent Pointer(UiInputEventType type, Double x, Double y, UiPointerButton button = UiPointerButton.None, Double delta = 0) =>
        new() { Type = type, X = x, Y = y, Button = button, Delta = delta };

    /// <summary>创建键盘事件，坐标沿用焦点元素的中心，便于既有冒泡逻辑复用</summary>
    /// <param name="type">事件类型，按键或文本输入</param>
    /// <param name="keyCode">虚拟键码</param>
    /// <param name="text">文本输入内容</param>
    /// <param name="shift">是否按下 Shift</param>
    /// <param name="control">是否按下 Ctrl</param>
    /// <returns>输入事件</returns>
    public static UiInputEvent Key(UiInputEventType type, Int32 keyCode, String? text = null, Boolean shift = false, Boolean control = false) =>
        new() { Type = type, KeyCode = keyCode, Text = text, IsShiftDown = shift, IsControlDown = control };
}

/// <summary>命中测试结果</summary>
/// <param name="Element">命中的元素</param>
/// <param name="X">相对该元素左上角的横坐标</param>
/// <param name="Y">相对该元素左上角的纵坐标</param>
public readonly record struct UiHitResult(UiElement Element, Double X, Double Y);
