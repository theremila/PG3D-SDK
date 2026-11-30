namespace FluentValidation.Validators;

public class GreaterThanValidator : AbstractComparisonValidator
{

	public GreaterThanValidator(IComparable value) { }

	public GreaterThanValidator(Func<Object, Object> valueToCompareFunc, MemberInfo member, string memberDisplayName) { }

	public virtual bool IsValid(IComparable value, IComparable valueToCompare) { }

}
