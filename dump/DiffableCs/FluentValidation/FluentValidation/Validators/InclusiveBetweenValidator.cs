namespace FluentValidation.Validators;

public class InclusiveBetweenValidator : PropertyValidator, IPropertyValidator
{
	[CompilerGenerated]
	private readonly IComparable <From>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IComparable <To>k__BackingField; //Field offset: 0x20

	public override IComparable From
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IComparable To
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InclusiveBetweenValidator(IComparable from, IComparable to) { }

	[CompilerGenerated]
	public override IComparable get_From() { }

	[CompilerGenerated]
	public override IComparable get_To() { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
