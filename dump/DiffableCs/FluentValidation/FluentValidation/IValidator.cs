namespace FluentValidation;

public interface IValidator
{

	public ValidationResult Validate(IValidationContext context) { }

	public Task<ValidationResult> ValidateAsync(IValidationContext context, CancellationToken cancellation = null) { }

}
