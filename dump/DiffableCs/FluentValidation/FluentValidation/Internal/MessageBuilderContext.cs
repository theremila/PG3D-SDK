namespace FluentValidation.Internal;

public class MessageBuilderContext : ICommonContext
{
	private PropertyValidatorContext _innerContext; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPropertyValidator <PropertyValidator>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IStringSource <ErrorSource>k__BackingField; //Field offset: 0x20

	public IStringSource ErrorSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private override ICommonContext FluentValidation.ICommonContext.ParentContext
	{
		private get { } //Length: 27
	}

	public override object InstanceToValidate
	{
		 get { } //Length: 76
	}

	public MessageFormatter MessageFormatter
	{
		 get { } //Length: 29
	}

	public IValidationContext ParentContext
	{
		 get { } //Length: 27
	}

	public override object PropertyValue
	{
		 get { } //Length: 74
	}

	public MessageBuilderContext(PropertyValidatorContext innerContext, IStringSource errorSource, IPropertyValidator propertyValidator) { }

	private override ICommonContext FluentValidation.ICommonContext.get_ParentContext() { }

	[CompilerGenerated]
	public IStringSource get_ErrorSource() { }

	public override object get_InstanceToValidate() { }

	public MessageFormatter get_MessageFormatter() { }

	public IValidationContext get_ParentContext() { }

	public override object get_PropertyValue() { }

	public string GetDefaultMessage() { }

}
