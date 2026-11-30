namespace FluentValidation;

public interface IRuleBuilder
{

	public IRuleBuilderOptions<T, TProperty> SetValidator(IPropertyValidator validator) { }

	public IRuleBuilderOptions<T, TProperty> SetValidator(IValidator<TProperty> validator, String[] ruleSets) { }

}
