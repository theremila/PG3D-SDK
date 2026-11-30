namespace FluentValidation.Results;

public class ValidationResult
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ValidationFailure, Boolean> <>9__10_0; //Field offset: 0x8
		public static Func<ValidationFailure, String> <>9__12_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__10_0(ValidationFailure failure) { }

		internal string <ToString>b__12_0(ValidationFailure failure) { }

	}

	private readonly IList<ValidationFailure> errors; //Field offset: 0x10
	[CompilerGenerated]
	private String[] <RuleSetsExecuted>k__BackingField; //Field offset: 0x18

	public IList<ValidationFailure> Errors
	{
		 get { } //Length: 5
	}

	public override bool IsValid
	{
		 get { } //Length: 76
	}

	internal String[] RuleSetsExecuted
	{
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public ValidationResult() { }

	public ValidationResult(IEnumerable<ValidationFailure> failures) { }

	public IList<ValidationFailure> get_Errors() { }

	public override bool get_IsValid() { }

	[CompilerGenerated]
	internal void set_RuleSetsExecuted(String[] value) { }

	public virtual string ToString() { }

	public string ToString(string separator) { }

}
