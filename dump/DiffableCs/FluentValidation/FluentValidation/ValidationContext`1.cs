namespace FluentValidation;

public class ValidationContext : IValidationContext, ICommonContext
{
	private ICommonContext _parentContext; //Field offset: 0x0
	[CompilerGenerated]
	private T <InstanceToValidate>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IDictionary<String, Object> <RootContextData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private PropertyChain <PropertyChain>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IValidatorSelector <Selector>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsChildContext>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsChildCollectionContext>k__BackingField; //Field offset: 0x0

	private override object FluentValidation.ICommonContext.InstanceToValidate
	{
		private get { } //Length: 42
	}

	private override ICommonContext FluentValidation.ICommonContext.ParentContext
	{
		private get { } //Length: 5
	}

	private override object FluentValidation.ICommonContext.PropertyValue
	{
		private get { } //Length: 3
	}

	public private T InstanceToValidate
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 18
	}

	public internal override bool IsChildCollectionContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal override bool IsChildContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public private override PropertyChain PropertyChain
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override IDictionary<String, Object> RootContextData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private override IValidatorSelector Selector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ValidationContext`1(T instanceToValidate) { }

	public ValidationContext`1(T instanceToValidate, PropertyChain propertyChain, IValidatorSelector validatorSelector) { }

	public ValidationContext<TNew> CloneForChildCollectionValidator(TNew instanceToValidate, bool preserveParentContext = false) { }

	public ValidationContext<TChild> CloneForChildValidator(TChild instanceToValidate, bool preserveParentContext = false, IValidatorSelector selector = null) { }

	private override object FluentValidation.ICommonContext.get_InstanceToValidate() { }

	private override ICommonContext FluentValidation.ICommonContext.get_ParentContext() { }

	private override object FluentValidation.ICommonContext.get_PropertyValue() { }

	[CompilerGenerated]
	public T get_InstanceToValidate() { }

	[CompilerGenerated]
	public override bool get_IsChildCollectionContext() { }

	[CompilerGenerated]
	public override bool get_IsChildContext() { }

	[CompilerGenerated]
	public override PropertyChain get_PropertyChain() { }

	[CompilerGenerated]
	public override IDictionary<String, Object> get_RootContextData() { }

	[CompilerGenerated]
	public override IValidatorSelector get_Selector() { }

	public static ValidationContext<T> GetFromNonGenericContext(IValidationContext context) { }

	[CompilerGenerated]
	private void set_InstanceToValidate(T value) { }

	[CompilerGenerated]
	internal override void set_IsChildCollectionContext(bool value) { }

	[CompilerGenerated]
	internal override void set_IsChildContext(bool value) { }

	[CompilerGenerated]
	private void set_PropertyChain(PropertyChain value) { }

	[CompilerGenerated]
	 void set_RootContextData(IDictionary<String, Object> value) { }

	[CompilerGenerated]
	private void set_Selector(IValidatorSelector value) { }

}
