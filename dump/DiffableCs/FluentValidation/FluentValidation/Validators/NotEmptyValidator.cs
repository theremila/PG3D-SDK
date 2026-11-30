namespace FluentValidation.Validators;

public class NotEmptyValidator : PropertyValidator, IPropertyValidator
{
	private readonly object _defaultValueForType; //Field offset: 0x18

	public NotEmptyValidator(object defaultValueForType) { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
