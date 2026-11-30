namespace FluentValidation.Validators;

public class LessThanOrEqualValidator : AbstractComparisonValidator
{

	public LessThanOrEqualValidator(IComparable value) { }

	public virtual bool IsValid(IComparable value, IComparable valueToCompare) { }

}
