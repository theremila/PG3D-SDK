namespace FluentValidation.Validators;

public class RegularExpressionValidator : PropertyValidator, IPropertyValidator
{
	private readonly Func<Object, Regex> _regexFunc; //Field offset: 0x18

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
