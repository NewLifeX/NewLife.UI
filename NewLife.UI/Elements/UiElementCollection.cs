using System.Collections;

namespace NewLife.UI;

/// <summary>子元素集合，增删时自动维护父元素引用并把布局失效传播到根</summary>
public sealed class UiElementCollection : IList<UiElement>
{
    private readonly List<UiElement> _items = [];
    private readonly UiElement _owner;

    internal UiElementCollection(UiElement owner) => _owner = owner;

    #region 索引器
    /// <summary>按索引读取或替换子元素</summary>
    /// <param name="index">索引</param>
    /// <returns>子元素</returns>
    public UiElement this[Int32 index]
    {
        get => _items[index];
        set
        {
            var old = _items[index];
            if (ReferenceEquals(old, value)) return;

            Detach(old);
            _items[index] = value;
            Attach(value);
            _owner.Invalidate(UiInvalidation.Measure);
        }
    }
    #endregion

    #region 成员
    /// <summary>元素数量</summary>
    public Int32 Count => _items.Count;

    /// <summary>只读集合</summary>
    public Boolean IsReadOnly => false;

    /// <summary>添加子元素</summary>
    /// <param name="item">子元素</param>
    public void Add(UiElement item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        if (!ReferenceEquals(item.Parent, null) && !ReferenceEquals(item.Parent, _owner))
            throw new InvalidOperationException("Element already has a parent");

        _items.Add(item);
        Attach(item);
        _owner.Invalidate(UiInvalidation.Measure);
    }

    /// <summary>清空子元素</summary>
    public void Clear()
    {
        for (var i = 0; i < _items.Count; i++) Detach(_items[i]);
        _items.Clear();
        _owner.Invalidate(UiInvalidation.Measure);
    }

    /// <summary>是否包含指定元素</summary>
    /// <param name="item">元素</param>
    /// <returns>包含时为真</returns>
    public Boolean Contains(UiElement item) => _items.Contains(item);

    /// <summary>复制到数组</summary>
    /// <param name="array">目标数组</param>
    /// <param name="arrayIndex">起始位置</param>
    public void CopyTo(UiElement[] array, Int32 arrayIndex) => _items.CopyTo(array, arrayIndex);

    /// <summary>枚举子元素</summary>
    /// <returns>枚举器</returns>
    public IEnumerator<UiElement> GetEnumerator() => _items.GetEnumerator();

    /// <summary>查找索引</summary>
    /// <param name="item">元素</param>
    /// <returns>索引，不存在为 -1</returns>
    public Int32 IndexOf(UiElement item) => _items.IndexOf(item);

    /// <summary>在指定位置插入</summary>
    /// <param name="index">索引</param>
    /// <param name="item">元素</param>
    public void Insert(Int32 index, UiElement item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));

        _items.Insert(index, item);
        Attach(item);
        _owner.Invalidate(UiInvalidation.Measure);
    }

    /// <summary>移除子元素</summary>
    /// <param name="item">元素</param>
    /// <returns>移除成功为真</returns>
    public Boolean Remove(UiElement item)
    {
        var index = _items.IndexOf(item);
        if (index < 0) return false;

        RemoveAt(index);
        return true;
    }

    /// <summary>移除指定位置的子元素</summary>
    /// <param name="index">索引</param>
    public void RemoveAt(Int32 index)
    {
        var old = _items[index];
        Detach(old);
        _items.RemoveAt(index);
        _owner.Invalidate(UiInvalidation.Measure);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    #endregion

    #region 辅助
    private void Attach(UiElement element)
    {
        element.Parent = _owner;
        if (element.Context == null) element.Context = _owner.Context;
    }

    private void Detach(UiElement element) => element.Parent = null;
    #endregion
}
