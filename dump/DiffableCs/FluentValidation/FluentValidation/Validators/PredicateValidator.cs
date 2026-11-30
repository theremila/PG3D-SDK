namespace FluentValidation.Validators;

public class PredicateValidator : PropertyValidator, IPropertyValidator
{
	internal sealed class Predicate : MulticastDelegate
	{

		public Predicate(object object, IntPtr method) { }

		public override bool Invoke(object instanceToValidate, object propertyValue, PropertyValidatorContext propertyValidatorContext) { }

	}

	private readonly Predicate _predicate; //Field offset: 0x18

	public PredicateValidator(Predicate predicate) { }

	protected virtual bool IsValid(PropertyValidatorContext context) { }

}
