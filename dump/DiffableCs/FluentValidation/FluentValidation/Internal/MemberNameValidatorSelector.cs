namespace FluentValidation.Internal;

public class MemberNameValidatorSelector : IValidatorSelector
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CanExecute>b__5_0(string x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public string propertyPath; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal bool <CanExecute>b__1(string x) { }

	}

	private readonly IEnumerable<String> _memberNames; //Field offset: 0x10

	public MemberNameValidatorSelector(IEnumerable<String> memberNames) { }

	public override bool CanExecute(IValidationRule rule, string propertyPath, IValidationContext context) { }

}
