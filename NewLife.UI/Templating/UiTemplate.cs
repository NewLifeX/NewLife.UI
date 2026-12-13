namespace NewLife.UI.Templating;

/// <summary>模板基类。模板把元素转换成一段界面子树，由宿主在需要时实例化。
/// 模板本身不持有界面树，可重复应用；每次 <see cref="Build"/> 都创建新元素，避免同一元素挂到多个父节点</summary>
public abstract class UiTemplate
{
    /// <summary>构建新的界面子树</summary>
    /// <returns>子树根元素</returns>
    public abstract UiElement Build();
}

/// <summary>控件模板：用一个委托从零搭建控件外观，适合把外观与逻辑拆开</summary>
public sealed class UiControlTemplate : UiTemplate
{
    private readonly Func<UiElement> _factory;

    /// <summary>实例化控件模板</summary>
    /// <param name="factory">构建子树的委托，每次调用都应返回新元素</param>
    public UiControlTemplate(Func<UiElement> factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    /// <summary>构建新的界面子树</summary>
    /// <returns>子树根元素</returns>
    public override UiElement Build() => _factory();
}

/// <summary>数据模板：按数据对象生成界面子树；数据为空时返回占位元素</summary>
/// <typeparam name="T">数据类型</typeparam>
public sealed class UiDataTemplate<T> : UiTemplate
{
    private readonly Func<T?, UiElement> _factory;

    /// <summary>实例化数据模板</summary>
    /// <param name="factory">由数据构建子树的委托</param>
    public UiDataTemplate(Func<T?, UiElement> factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    /// <summary>绑定到模板的数据对象</summary>
    public T? Data { get; set; }

    /// <summary>构建新的界面子树</summary>
    /// <returns>子树根元素</returns>
    public override UiElement Build() => _factory(Data);

    /// <summary>新建一个绑定到指定数据的数据模板</summary>
    /// <param name="data">数据对象</param>
    /// <returns>新的数据模板</returns>
    public UiDataTemplate<T> With(T? data) => new(_factory) { Data = data };
}

/// <summary>模板内容宿主：按模板构建一次子元素并保留，可随时换模板重建</summary>
public class UiContentPresenter : Controls.Control
{
    private UiElement? _content;

    /// <summary>当前内容元素，未应用模板时为 null</summary>
    public UiElement? Content => _content;

    /// <summary>当前模板，赋值时立即重建内容</summary>
    public UiTemplate? Template
    {
        get => _template;
        set
        {
            _template = value;
            Apply();
        }
    }
    private UiTemplate? _template;

    /// <summary>把模板构建结果挂为唯一子元素；旧内容先摘除，避免同一元素出现在两处</summary>
    public void Apply()
    {
        Children.Clear();
        _content = null;

        if (_template == null)
        {
            Invalidate(UiInvalidation.Measure | UiInvalidation.Render);
            return;
        }

        var element = _template.Build();
        if (element != null)
        {
            Children.Add(element);
            _content = element;
        }
        Invalidate(UiInvalidation.Measure | UiInvalidation.Render);
    }

    /// <summary>内容尺寸按子元素外扩</summary>
    /// <param name="available">可用尺寸</param>
    /// <returns>内容尺寸</returns>
    protected override Layout.UiSize MeasureCore(Layout.UiSize available) => base.MeasureCore(available);
}
