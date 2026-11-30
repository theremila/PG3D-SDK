namespace FluentValidation.Validators;

public abstract class NoopPropertyValidator : IPropertyValidator
{
	[CompilerGenerated]
	private readonly PropertyValidatorOptions <Options>k__BackingField; //Field offset: 0x10

	public override PropertyValidatorOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected NoopPropertyValidator() { }

	[CompilerGenerated]
	public override PropertyValidatorOptions get_Options() { }

	public override bool ShouldValidateAsynchronously(IValidationContext context) { }

	public abstract IEnumerable<ValidationFailure> Validate(PropertyValidatorContext context) { }

	public override Task<IEnumerable`1<ValidationFailure>> ValidateAsync(PropertyValidatorContext context, CancellationToken cancellation) { }

}
