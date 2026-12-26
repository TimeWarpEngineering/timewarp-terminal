namespace TimeWarp.Terminal;

#region Purpose
// Fluent builder for flexbox layouts of terminal widgets and text.
#endregion

/// <summary>
/// Fluent builder for composing <see cref="Layout"/> trees from panels, tables, rules, and text.
/// </summary>
public sealed class LayoutBuilder
{
  private FlexDirection FlexDirection = FlexDirection.Column;
  private int GapValue;
  private TimeWarp.Flexbox.Wrap WrapValueWrap = TimeWarp.Flexbox.Wrap.NoWrap;
  private Align Align = Align.Stretch;
  private Justify Justify = Justify.FlexStart;
  private readonly List<LayoutChild> Children = [];

  /// <summary>
  /// Sets the flex direction for this container.
  /// </summary>
  /// <param name="direction">Row or column direction.</param>
  /// <returns>This builder for chaining.</returns>
  public LayoutBuilder Direction([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] FlexDirection direction)
  {
    FlexDirection = direction;
    return this;
  }

  /// <summary>
  /// Sets the gap between items in character cells.
  /// </summary>
  /// <param name="cells">Gap size in cells.</param>
  /// <returns>This builder for chaining.</returns>
  public LayoutBuilder Gap(int cells)
  {
    ArgumentOutOfRangeException.ThrowIfNegative(cells);
    GapValue = cells;
    return this;
  }

  /// <summary>
  /// Sets flex-wrap behavior.
  /// </summary>
  /// <param name="wrap">Wrap mode.</param>
  /// <returns>This builder for chaining.</returns>
  public LayoutBuilder Wrap(TimeWarp.Flexbox.Wrap wrap)
  {
    WrapValueWrap = wrap;
    return this;
  }

  /// <summary>
  /// Sets align-items for the cross axis.
  /// </summary>
  /// <param name="align">Alignment value.</param>
  /// <returns>This builder for chaining.</returns>
  public LayoutBuilder AlignItems(Align align)
  {
    Align = align;
    return this;
  }

  /// <summary>
  /// Sets justify-content for the main axis.
  /// </summary>
  /// <param name="justify">Justification value.</param>
  /// <returns>This builder for chaining.</returns>
  public LayoutBuilder JustifyContent(Justify justify)
  {
    Justify = justify;
    return this;
  }

  /// <summary>
  /// Adds a panel item with flex options.
  /// </summary>
  public LayoutBuilder Item(Action<FlexItemBuilder> flex, Action<PanelBuilder> panel)
  {
    ArgumentNullException.ThrowIfNull(flex);
    ArgumentNullException.ThrowIfNull(panel);
    PanelBuilder panelBuilder = new();
    panel(panelBuilder);
    return AddLeaf(ConfigureFlex(flex), panelBuilder.Build());
  }

  /// <summary>
  /// Adds a table item with flex options.
  /// </summary>
  public LayoutBuilder Item(Action<FlexItemBuilder> flex, Action<TableBuilder> table)
  {
    ArgumentNullException.ThrowIfNull(flex);
    ArgumentNullException.ThrowIfNull(table);
    TableBuilder tableBuilder = new();
    table(tableBuilder);
    return AddLeaf(ConfigureFlex(flex), tableBuilder.Build());
  }

  /// <summary>
  /// Adds a rule item with flex options.
  /// </summary>
  public LayoutBuilder Item(Action<FlexItemBuilder> flex, Action<RuleBuilder> rule)
  {
    ArgumentNullException.ThrowIfNull(flex);
    ArgumentNullException.ThrowIfNull(rule);
    RuleBuilder ruleBuilder = new();
    rule(ruleBuilder);
    return AddLeaf(ConfigureFlex(flex), ruleBuilder.Build());
  }

  /// <summary>
  /// Adds a text item with flex options.
  /// </summary>
  public LayoutBuilder Item(Action<FlexItemBuilder> flex, string text)
  {
    ArgumentNullException.ThrowIfNull(flex);
    ArgumentNullException.ThrowIfNull(text);
    return AddLeaf(ConfigureFlex(flex), new TextWidget(text));
  }

  /// <summary>
  /// Adds a pre-built widget with flex options.
  /// </summary>
  public LayoutBuilder Item(Action<FlexItemBuilder> flex, IWidget widget)
  {
    ArgumentNullException.ThrowIfNull(flex);
    ArgumentNullException.ThrowIfNull(widget);
    return AddLeaf(ConfigureFlex(flex), widget);
  }

  /// <summary>
  /// Adds a panel item with default flex options.
  /// </summary>
  public LayoutBuilder Item(Action<PanelBuilder> panel)
  {
    ArgumentNullException.ThrowIfNull(panel);
    PanelBuilder panelBuilder = new();
    panel(panelBuilder);
    return AddLeaf(new FlexItemOptions(), panelBuilder.Build());
  }

  /// <summary>
  /// Adds a table item with default flex options.
  /// </summary>
  public LayoutBuilder Item(Action<TableBuilder> table)
  {
    ArgumentNullException.ThrowIfNull(table);
    TableBuilder tableBuilder = new();
    table(tableBuilder);
    return AddLeaf(new FlexItemOptions(), tableBuilder.Build());
  }

  /// <summary>
  /// Adds a rule item with default flex options.
  /// </summary>
  public LayoutBuilder Item(Action<RuleBuilder> rule)
  {
    ArgumentNullException.ThrowIfNull(rule);
    RuleBuilder ruleBuilder = new();
    rule(ruleBuilder);
    return AddLeaf(new FlexItemOptions(), ruleBuilder.Build());
  }

  /// <summary>
  /// Adds a text item with default flex options.
  /// </summary>
  public LayoutBuilder Item(string text)
  {
    ArgumentNullException.ThrowIfNull(text);
    return AddLeaf(new FlexItemOptions(), new TextWidget(text));
  }

  /// <summary>
  /// Adds a pre-built widget with default flex options.
  /// </summary>
  public LayoutBuilder Item(IWidget widget)
  {
    ArgumentNullException.ThrowIfNull(widget);
    return AddLeaf(new FlexItemOptions(), widget);
  }

  /// <summary>
  /// Adds a nested row container (direction set to <see cref="FlexDirection.Row"/>).
  /// </summary>
  /// <param name="configure">Configures the nested row builder.</param>
  /// <returns>This builder for chaining.</returns>
  public LayoutBuilder Row(Action<LayoutBuilder> configure)
  {
    ArgumentNullException.ThrowIfNull(configure);
    LayoutBuilder layoutBuilder = new();
    layoutBuilder.FlexDirection = FlexDirection.Row;
    configure(layoutBuilder);
    Children.Add(new LayoutChild
    {
      FlexItemOptions = new FlexItemOptions(),
      LayoutContainer = layoutBuilder.ToContainer()
    });
    return this;
  }

  /// <summary>
  /// Adds a nested column container (direction set to <see cref="FlexDirection.Column"/>).
  /// </summary>
  /// <param name="configure">Configures the nested column builder.</param>
  /// <returns>This builder for chaining.</returns>
  public LayoutBuilder Column(Action<LayoutBuilder> configure)
  {
    ArgumentNullException.ThrowIfNull(configure);
    LayoutBuilder layoutBuilder = new();
    layoutBuilder.FlexDirection = FlexDirection.Column;
    configure(layoutBuilder);
    Children.Add(new LayoutChild
    {
      FlexItemOptions = new FlexItemOptions(),
      LayoutContainer = layoutBuilder.ToContainer()
    });
    return this;
  }

  /// <summary>
  /// Builds the configured <see cref="Layout"/>.
  /// </summary>
  public Layout Build() => new(ToContainer());

  private LayoutBuilder AddLeaf(FlexItemOptions flexItemOptions, IWidget widget)
  {
    Children.Add(new LayoutChild { FlexItemOptions = flexItemOptions, Widget = widget });
    return this;
  }

  private static FlexItemOptions ConfigureFlex(Action<FlexItemBuilder> flex)
  {
    FlexItemBuilder flexItemBuilder = new();
    flex(flexItemBuilder);
    return flexItemBuilder.ToOptions();
  }

  private LayoutContainer ToContainer() => new()
  {
    FlexDirection = FlexDirection,
    Gap = GapValue,
    Wrap = WrapValueWrap,
    Align = Align,
    Justify = Justify,
    Children = [.. Children]
  };
}
