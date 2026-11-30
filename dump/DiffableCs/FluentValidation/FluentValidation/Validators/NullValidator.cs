namespace FluentValidation.Validators;

public class NullValidator : PropertyValidator, IPropertyValidator
{

	public NullValidator() { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
