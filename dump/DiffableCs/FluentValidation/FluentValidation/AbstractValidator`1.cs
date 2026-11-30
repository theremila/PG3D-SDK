namespace FluentValidation;

public abstract class AbstractValidator : IValidator<T>, IValidator, IEnumerable<IValidationRule>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<ValidationFailure, Boolean> <>9__11_1; //Field offset: 0x0
		public static Func<ValidationFailure, Boolean> <>9__12_0; //Field offset: 0x0
		public static Func<HashSet`1<String>> <>9__13_0; //Field offset: 0x0
		public static Func<CascadeMode> <>9__34_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CascadeMode <.ctor>b__34_0() { }

		internal HashSet<String> <SetExecutedRulesets>b__13_0() { }

		internal bool <Validate>b__11_1(ValidationFailure failure) { }

		internal bool <ValidateAsync>b__12_0(ValidationFailure f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public ValidationContext<T> context; //Field offset: 0x0

		public <>c__DisplayClass11_0() { }

		internal IEnumerable<ValidationFailure> <Validate>b__0(IValidationRule x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public Func<T, Boolean> predicate; //Field offset: 0x0

		public <>c__DisplayClass20_0() { }

		internal bool <When>b__0(T x, ValidationContext<T> ctx) { }

	}

	[CompilerGenerated]
	private struct <ValidateAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ValidationResult> <>t__builder; //Field offset: 0x0
		public ValidationContext<T> context; //Field offset: 0x0
		public AbstractValidator<T> <>4__this; //Field offset: 0x0
		public CancellationToken cancellation; //Field offset: 0x0
		private ValidationResult <result>5__2; //Field offset: 0x0
		private IEnumerator<IValidationRule> <>7__wrap2; //Field offset: 0x0
		private TaskAwaiter<IEnumerable`1<ValidationFailure>> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly TrackingCollection<IValidationRule> <Rules>k__BackingField; //Field offset: 0x0
	private Func<CascadeMode> _cascadeMode; //Field offset: 0x0

	public override CascadeMode CascadeMode
	{
		 get { } //Length: 37
	}

	internal TrackingCollection<IValidationRule> Rules
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	protected AbstractValidator`1() { }

	[CompilerGenerated]
	private CascadeMode <Include>b__28_0() { }

	[CompilerGenerated]
	private CascadeMode <RuleFor>b__17_0() { }

	[CompilerGenerated]
	private CascadeMode <RuleForEach>b__18_0() { }

	protected void AddRule(IValidationRule rule) { }

	protected override void EnsureInstanceNotNull(object instanceToValidate) { }

	private override ValidationResult FluentValidation.IValidator.Validate(IValidationContext context) { }

	private override Task<ValidationResult> FluentValidation.IValidator.ValidateAsync(IValidationContext context, CancellationToken cancellation) { }

	public override CascadeMode get_CascadeMode() { }

	[CompilerGenerated]
	internal TrackingCollection<IValidationRule> get_Rules() { }

	public override IEnumerator<IValidationRule> GetEnumerator() { }

	public void Include(IValidator<T> rulesToInclude) { }

	protected override bool PreValidate(ValidationContext<T> context, ValidationResult result) { }

	public IRuleBuilderInitial<T, TProperty> RuleFor(Expression<Func`2<T, TProperty>> expression) { }

	public IRuleBuilderInitialCollection<T, TElement> RuleForEach(Expression<Func`2<T, IEnumerable`1<TElement>>> expression) { }

	private void SetExecutedRulesets(ValidationResult result, ValidationContext<T> context) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override ValidationResult Validate(ValidationContext<T> context) { }

	[AsyncStateMachine(typeof(<ValidateAsync>d__12))]
	public override Task<ValidationResult> ValidateAsync(ValidationContext<T> context, CancellationToken cancellation = null) { }

	public IConditionBuilder When(Func<T, ValidationContext`1<T>, Boolean> predicate, Action action) { }

	public IConditionBuilder When(Func<T, Boolean> predicate, Action action) { }

}
