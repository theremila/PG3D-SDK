namespace FluentValidation.Validators;

public abstract class AbstractComparisonValidator : PropertyValidator, IPropertyValidator
{
	private readonly Func<Object, Object> _valueToCompareFunc; //Field offset: 0x18
	private readonly string _comparisonMemberDisplayName; //Field offset: 0x20
	[CompilerGenerated]
	private MemberInfo <MemberToCompare>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private object <ValueToCompare>k__BackingField; //Field offset: 0x30

	private MemberInfo MemberToCompare
	{
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override object ValueToCompare
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected AbstractComparisonValidator(IComparable value, IStringSource errorSource) { }

	protected AbstractComparisonValidator(Func<Object, Object> valueToCompareFunc, MemberInfo member, string memberDisplayName, IStringSource errorSource) { }

	[CompilerGenerated]
	public override object get_ValueToCompare() { }

	public IComparable GetComparisonValue(PropertyValidatorContext context) { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

	public abstract bool IsValid(IComparable value, IComparable valueToCompare) { }

	[CompilerGenerated]
	private void set_MemberToCompare(MemberInfo value) { }

	[CompilerGenerated]
	private void set_ValueToCompare(object value) { }

}
