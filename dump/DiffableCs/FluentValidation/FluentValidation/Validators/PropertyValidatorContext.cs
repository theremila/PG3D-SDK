namespace FluentValidation.Validators;

public class PropertyValidatorContext : ICommonContext
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public PropertyRule rule; //Field offset: 0x10
		public IValidationContext parentContext; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal object <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public object propertyValue; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal object <.ctor>b__0() { }

	}

	private MessageFormatter _messageFormatter; //Field offset: 0x10
	private readonly Lazy<Object> _propertyValueContainer; //Field offset: 0x18
	[CompilerGenerated]
	private IValidationContext <ParentContext>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private PropertyRule <Rule>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <PropertyName>k__BackingField; //Field offset: 0x30

	public string DisplayName
	{
		 get { } //Length: 104
	}

	private override ICommonContext FluentValidation.ICommonContext.ParentContext
	{
		private get { } //Length: 5
	}

	public override object InstanceToValidate
	{
		 get { } //Length: 70
	}

	public MessageFormatter MessageFormatter
	{
		 get { } //Length: 255
	}

	public private IValidationContext ParentContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override object PropertyValue
	{
		 get { } //Length: 68
	}

	public private PropertyRule Rule
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PropertyValidatorContext(IValidationContext parentContext, PropertyRule rule, string propertyName) { }

	public PropertyValidatorContext(IValidationContext parentContext, PropertyRule rule, string propertyName, object propertyValue) { }

	private override ICommonContext FluentValidation.ICommonContext.get_ParentContext() { }

	public string get_DisplayName() { }

	public override object get_InstanceToValidate() { }

	public MessageFormatter get_MessageFormatter() { }

	[CompilerGenerated]
	public IValidationContext get_ParentContext() { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	public override object get_PropertyValue() { }

	[CompilerGenerated]
	public PropertyRule get_Rule() { }

	[CompilerGenerated]
	private void set_ParentContext(IValidationContext value) { }

	[CompilerGenerated]
	private void set_PropertyName(string value) { }

	[CompilerGenerated]
	private void set_Rule(PropertyRule value) { }

}
