namespace FluentValidation;

public interface IValidationRule
{

	public String[] RuleSets
	{
		 get { } //Length: 0
	}

	public void ApplyCondition(Func<PropertyValidatorContext, Boolean> predicate, ApplyConditionTo applyConditionTo = 0) { }

	public void ApplySharedCondition(Func<IValidationContext, Boolean> condition) { }

	public String[] get_RuleSets() { }

	public IEnumerable<ValidationFailure> Validate(IValidationContext context) { }

	public Task<IEnumerable`1<ValidationFailure>> ValidateAsync(IValidationContext context, CancellationToken cancellation) { }

}
