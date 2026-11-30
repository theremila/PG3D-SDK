namespace FluentValidation.Validators;

public class EmptyValidator : PropertyValidator, IPropertyValidator
{
	private readonly object _defaultValueForType; //Field offset: 0x18

	public EmptyValidator(object defaultValueForType) { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
