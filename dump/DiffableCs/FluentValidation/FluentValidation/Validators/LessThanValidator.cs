namespace FluentValidation.Validators;

public class LessThanValidator : AbstractComparisonValidator
{

	public LessThanValidator(Func<Object, Object> valueToCompareFunc, MemberInfo member, string memberDisplayName) { }

	public virtual bool IsValid(IComparable value, IComparable valueToCompare) { }

}
