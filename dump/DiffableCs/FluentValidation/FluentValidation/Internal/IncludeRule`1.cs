namespace FluentValidation.Internal;

public class IncludeRule : PropertyRule, IIncludeRule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<Object, Object> <>9__0_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal object <.ctor>b__0_0(object x) { }

	}

	[CompilerGenerated]
	private struct <ValidateAsync>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEnumerable`1<ValidationFailure>> <>t__builder; //Field offset: 0x0
		public IValidationContext context; //Field offset: 0x0
		public IncludeRule<T> <>4__this; //Field offset: 0x0
		public CancellationToken cancellation; //Field offset: 0x0
		private TaskAwaiter<IEnumerable`1<ValidationFailure>> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public IncludeRule`1(IValidator<T> validator, Func<CascadeMode> cascadeModeThunk, Type typeToValidate, Type containerType) { }

	[CompilerGenerated]
	[DebuggerHidden]
	private Task<IEnumerable`1<ValidationFailure>> <>n__0(IValidationContext context, CancellationToken cancellation) { }

	public static IncludeRule<T> Create(IValidator<T> validator, Func<CascadeMode> cascadeModeThunk) { }

	public virtual IEnumerable<ValidationFailure> Validate(IValidationContext context) { }

	[AsyncStateMachine(typeof(<ValidateAsync>d__5))]
	public virtual Task<IEnumerable`1<ValidationFailure>> ValidateAsync(IValidationContext context, CancellationToken cancellation) { }

}
