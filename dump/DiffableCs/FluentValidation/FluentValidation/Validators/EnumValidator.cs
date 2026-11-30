namespace FluentValidation.Validators;

public class EnumValidator : PropertyValidator
{
	private readonly Type _enumType; //Field offset: 0x18

	public EnumValidator(Type enumType) { }

	private static bool EvaluateFlagEnumValues(long value, Type enumType) { }

	private static bool IsFlagsEnumDefined(Type enumType, object value) { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
