namespace FluentValidation.Internal;

public class RulesetValidatorSelector : IValidatorSelector
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HashSet`1<String>> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal HashSet<String> <CanExecute>b__4_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public HashSet<String> executed; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal void <CanExecute>b__1(string r) { }

		internal void <CanExecute>b__2(string r) { }

	}

	private readonly String[] _rulesetsToExecute; //Field offset: 0x10

	public RulesetValidatorSelector(String[] rulesetsToExecute) { }

	public override bool CanExecute(IValidationRule rule, string propertyPath, IValidationContext context) { }

	protected bool IsIncludeRule(IValidationRule rule) { }

}
