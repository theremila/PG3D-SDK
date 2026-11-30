namespace FluentValidation.Internal;

public interface IValidatorSelector
{

	public bool CanExecute(IValidationRule rule, string propertyPath, IValidationContext context) { }

}
