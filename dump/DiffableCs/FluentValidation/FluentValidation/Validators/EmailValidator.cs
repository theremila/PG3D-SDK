namespace FluentValidation.Validators;

[Obsolete("Regex-based email validation is not recommended and is no longer supported.")]
public class EmailValidator : PropertyValidator, IPropertyValidator
{
	private static readonly Regex _regex; //Field offset: 0x0

	private static EmailValidator() { }

	private static Regex CreateRegEx() { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
