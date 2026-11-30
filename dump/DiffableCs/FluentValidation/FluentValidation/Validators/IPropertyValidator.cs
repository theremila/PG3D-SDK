namespace FluentValidation.Validators;

public interface IPropertyValidator
{

	public PropertyValidatorOptions Options
	{
		 get { } //Length: 0
	}

	public PropertyValidatorOptions get_Options() { }

	public bool ShouldValidateAsynchronously(IValidationContext context) { }

	public IEnumerable<ValidationFailure> Validate(PropertyValidatorContext context) { }

	public Task<IEnumerable`1<ValidationFailure>> ValidateAsync(PropertyValidatorContext context, CancellationToken cancellation) { }

}
