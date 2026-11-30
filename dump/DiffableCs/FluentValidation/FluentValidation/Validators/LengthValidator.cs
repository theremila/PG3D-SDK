namespace FluentValidation.Validators;

public class LengthValidator : PropertyValidator, IPropertyValidator
{
	[CompilerGenerated]
	private readonly int <Min>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Max>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Func<Object, Int32> <MinFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Func<Object, Int32> <MaxFunc>k__BackingField; //Field offset: 0x28

	public override int Max
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Func<Object, Int32> MaxFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int Min
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Func<Object, Int32> MinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public override int get_Max() { }

	[CompilerGenerated]
	public Func<Object, Int32> get_MaxFunc() { }

	[CompilerGenerated]
	public override int get_Min() { }

	[CompilerGenerated]
	public Func<Object, Int32> get_MinFunc() { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
