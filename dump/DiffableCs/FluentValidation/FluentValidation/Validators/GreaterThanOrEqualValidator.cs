namespace FluentValidation.Validators;

public class GreaterThanOrEqualValidator : AbstractComparisonValidator
{

	public GreaterThanOrEqualValidator(IComparable value) { }

	public GreaterThanOrEqualValidator(Func<Object, Object> valueToCompareFunc, MemberInfo member, string memberDisplayName) { }

	public virtual bool IsValid(IComparable value, IComparable valueToCompare) { }

}
