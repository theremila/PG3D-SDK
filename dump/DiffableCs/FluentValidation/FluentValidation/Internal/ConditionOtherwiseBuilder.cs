namespace FluentValidation.Internal;

internal class ConditionOtherwiseBuilder : IConditionBuilder
{
	private TrackingCollection<IValidationRule> _rules; //Field offset: 0x10
	private readonly Func<IValidationContext, Boolean> _condition; //Field offset: 0x18

	public ConditionOtherwiseBuilder(TrackingCollection<IValidationRule> rules, Func<IValidationContext, Boolean> condition) { }

	[CompilerGenerated]
	private bool <Otherwise>b__3_0(IValidationContext ctx) { }

	public override void Otherwise(Action action) { }

}
