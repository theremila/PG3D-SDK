namespace FluentValidation.Internal;

internal class ConditionBuilder
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public string id; //Field offset: 0x0
		public Func<T, ValidationContext`1<T>, Boolean> predicate; //Field offset: 0x0

		public <>c__DisplayClass2_0() { }

		internal bool <When>g__Condition|0(IValidationContext context) { }

	}

	private TrackingCollection<IValidationRule> _rules; //Field offset: 0x0

	public ConditionBuilder`1(TrackingCollection<IValidationRule> rules) { }

	public IConditionBuilder When(Func<T, ValidationContext`1<T>, Boolean> predicate, Action action) { }

}
