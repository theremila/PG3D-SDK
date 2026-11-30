namespace FluentValidation.Internal;

public class RuleBuilder : IRuleBuilderOptions<T, TProperty>, IRuleBuilder<T, TProperty>, IConfigurable<PropertyRule, IRuleBuilderOptions`2<T, TProperty>>, IRuleBuilderInitial<T, TProperty>, IConfigurable<PropertyRule, IRuleBuilderInitial`2<T, TProperty>>, IRuleBuilderInitialCollection<T, TProperty>, IConfigurable<CollectionPropertyRule`2<T, TProperty>, IRuleBuilderInitialCollection`2<T, TProperty>>
{
	[CompilerGenerated]
	private readonly PropertyRule <Rule>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IValidator<T> <ParentValidator>k__BackingField; //Field offset: 0x0

	public PropertyRule Rule
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RuleBuilder`2(PropertyRule rule, IValidator<T> parent) { }

	private override IRuleBuilderInitialCollection<T, TProperty> FluentValidation.Internal.IConfigurable<FluentValidation.Internal.CollectionPropertyRule<T,TProperty>,FluentValidation.IRuleBuilderInitialCollection<T,TProperty>>.Configure(Action<CollectionPropertyRule`2<T, TProperty>> configurator) { }

	private override IRuleBuilderInitial<T, TProperty> FluentValidation.Internal.IConfigurable<FluentValidation.Internal.PropertyRule,FluentValidation.IRuleBuilderInitial<T,TProperty>>.Configure(Action<PropertyRule> configurator) { }

	private override IRuleBuilderOptions<T, TProperty> FluentValidation.Internal.IConfigurable<FluentValidation.Internal.PropertyRule,FluentValidation.IRuleBuilderOptions<T,TProperty>>.Configure(Action<PropertyRule> configurator) { }

	[CompilerGenerated]
	public PropertyRule get_Rule() { }

	public override IRuleBuilderOptions<T, TProperty> SetValidator(IPropertyValidator validator) { }

	public override IRuleBuilderOptions<T, TProperty> SetValidator(IValidator<TProperty> validator, String[] ruleSets) { }

}
