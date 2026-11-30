namespace FluentValidation.Validators;

public class NotNullValidator : PropertyValidator, IPropertyValidator
{

	public NotNullValidator() { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
