namespace NewLife.UI.Layout;

/// <summary>布局尺寸。界面坐标统一使用双精度浮点，避免平台 DPI 换算时反复取整</summary>
/// <param name="Width">宽度</param>
/// <param name="Height">高度</param>
public readonly record struct UiSize(Double Width, Double Height)
{
    /// <summary>0×0 尺寸</summary>
    public static UiSize Zero => new(0, 0);

    /// <summary>无穷大尺寸，用于无约束测量</summary>
    public static UiSize Infinite => new(Double.PositiveInfinity, Double.PositiveInfinity);

    /// <summary>是否为零尺寸</summary>
    public Boolean IsZero => Width == 0 && Height == 0;

    /// <summary>宽度是否为无穷大或非有限值</summary>
    public Boolean IsWidthInfinite => !Double.IsFinite(Width);

    /// <summary>高度是否为无穷大或非有限值</summary>
    public Boolean IsHeightInfinite => !Double.IsFinite(Height);

    /// <summary>是否在给定尺寸内</summary>
    /// <param name="value">待比较尺寸</param>
    /// <returns>宽高都不超过时为真</returns>
    public Boolean FitsWithin(UiSize value) => Width <= value.Width && Height <= value.Height;
}

/// <summary>矩形区域，原点在左上角</summary>
/// <param name="X">左上角横坐标</param>
/// <param name="Y">左上角纵坐标</param>
/// <param name="Width">宽度</param>
/// <param name="Height">高度</param>
public readonly record struct UiRect(Double X, Double Y, Double Width, Double Height)
{
    /// <summary>空矩形</summary>
    public static UiRect Empty => new(0, 0, 0, 0);

    /// <summary>右边界</summary>
    public Double Right => X + Width;

    /// <summary>下边界</summary>
    public Double Bottom => Y + Height;

    /// <summary>尺寸</summary>
    public UiSize Size => new(Width, Height);

    /// <summary>是否为空矩形</summary>
    public Boolean IsEmpty => Width <= 0 || Height <= 0;

    /// <summary>判断点是否落在矩形内，右边界与下边界不含</summary>
    /// <param name="x">横坐标</param>
    /// <param name="y">纵坐标</param>
    /// <returns>落在内部时为真</returns>
    public Boolean Contains(Double x, Double y) => x >= X && x < Right && y >= Y && y < Bottom;

    /// <summary>判断另一个矩形是否与当前矩形相交</summary>
    /// <param name="value">待比较矩形</param>
    /// <returns>相交时为真</returns>
    public Boolean IntersectsWith(UiRect value) => value.X < Right && X < value.Right && value.Y < Bottom && Y < value.Bottom;

    /// <summary>求两个矩形的并集</summary>
    /// <param name="value">另一个矩形</param>
    /// <returns>包含两者的最小外接矩形</returns>
    public UiRect Union(UiRect value)
    {
        if (IsEmpty) return value;
        if (value.IsEmpty) return this;

        var x = Math.Min(X, value.X);
        var y = Math.Min(Y, value.Y);
        return new UiRect(x, y, Math.Max(Right, value.Right) - x, Math.Max(Bottom, value.Bottom) - y);
    }

    /// <summary>求两个矩形的交集</summary>
    /// <param name="value">另一个矩形</param>
    /// <returns>无交集时返回空矩形</returns>
    public UiRect Intersect(UiRect value)
    {
        var x = Math.Max(X, value.X);
        var y = Math.Max(Y, value.Y);
        var r = Math.Min(Right, value.Right);
        var b = Math.Min(Bottom, value.Bottom);
        return r <= x || b <= y ? Empty : new UiRect(x, y, r - x, b - y);
    }
}

/// <summary>排列方向，堆叠容器与列表共同使用</summary>
public enum UiOrientation
{
    /// <summary>水平排列</summary>
    Horizontal,

    /// <summary>垂直排列</summary>
    Vertical,
}

/// <summary>四边内边距</summary>
/// <param name="Left">左</param>
/// <param name="Top">上</param>
/// <param name="Right">右</param>
/// <param name="Bottom">下</param>
public readonly record struct UiThickness(Double Left, Double Top, Double Right, Double Bottom)
{
    /// <summary>由统一数值构造四边内边距</summary>
    /// <param name="uniform">四边相同数值</param>
    public UiThickness(Double uniform) : this(uniform, uniform, uniform, uniform) { }

    /// <summary>水平方向合计</summary>
    public Double Horizontal => Left + Right;

    /// <summary>垂直方向合计</summary>
    public Double Vertical => Top + Bottom;
}
