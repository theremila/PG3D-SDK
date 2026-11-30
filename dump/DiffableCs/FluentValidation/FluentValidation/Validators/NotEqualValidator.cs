namespace FluentValidation.Validators;

public class NotEqualValidator : PropertyValidator, IPropertyValidator
{
	private readonly IEqualityComparer _comparer; //Field offset: 0x18
	private readonly Func<Object, Object> _func; //Field offset: 0x20
	private readonly string _memberDisplayName; //Field offset: 0x28
	[CompilerGenerated]
	private object <ValueToCompare>k__BackingField; //Field offset: 0x30

	public private override object ValueToCompare
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public NotEqualValidator(object comparisonValue, IEqualityComparer equalityComparer = null) { }

	protected bool Compare(object comparisonValue, object propertyValue) { }

	[CompilerGenerated]
	public override object get_ValueToCompare() { }

	private object GetComparisonValue(PropertyValidatorContext context) { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

	[CompilerGenerated]
	private void set_ValueToCompare(object value) { }

}
