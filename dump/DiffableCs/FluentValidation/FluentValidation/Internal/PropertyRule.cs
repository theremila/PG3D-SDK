namespace FluentValidation.Internal;

public class PropertyRule : IValidationRule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CascadeMode> <>9__41_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal CascadeMode <.ctor>b__41_1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public Type containerType; //Field offset: 0x10
		public MemberInfo member; //Field offset: 0x18
		public LambdaExpression expression; //Field offset: 0x20

		public <>c__DisplayClass41_0() { }

		internal string <.ctor>b__0(ICommonContext x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass72_0
	{
		public Func<IValidationContext, Boolean> condition; //Field offset: 0x10
		public Func<IValidationContext, Boolean> original; //Field offset: 0x18

		public <>c__DisplayClass72_0() { }

		internal bool <ApplySharedCondition>b__0(IValidationContext ctx) { }

	}

	[CompilerGenerated]
	private struct <InvokePropertyValidatorAsync>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEnumerable`1<ValidationFailure>> <>t__builder; //Field offset: 0x8
		public IValidationContext context; //Field offset: 0x20
		public PropertyRule <>4__this; //Field offset: 0x28
		public string propertyName; //Field offset: 0x30
		public IPropertyValidator validator; //Field offset: 0x38
		public CancellationToken cancellation; //Field offset: 0x40
		private PropertyValidatorContext <propertyContext>5__2; //Field offset: 0x48
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x50
		private TaskAwaiter<IEnumerable`1<ValidationFailure>> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RunDependentRulesAsync>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEnumerable`1<ValidationFailure>> <>t__builder; //Field offset: 0x8
		public PropertyRule <>4__this; //Field offset: 0x20
		public CancellationToken cancellation; //Field offset: 0x28
		public IValidationContext context; //Field offset: 0x30
		private List<ValidationFailure> <failures>5__2; //Field offset: 0x38
		private Enumerator<IValidationRule> <>7__wrap2; //Field offset: 0x40
		private List<ValidationFailure> <>7__wrap3; //Field offset: 0x58
		private TaskAwaiter<IEnumerable`1<ValidationFailure>> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <Validate>d__65 : IEnumerable<ValidationFailure>, IEnumerable, IEnumerator<ValidationFailure>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private ValidationFailure <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public PropertyRule <>4__this; //Field offset: 0x28
		private IValidationContext context; //Field offset: 0x30
		public IValidationContext <>3__context; //Field offset: 0x38
		private string <propertyName>5__2; //Field offset: 0x40
		private CascadeMode <cascade>5__3; //Field offset: 0x48
		private List<ValidationFailure> <failures>5__4; //Field offset: 0x50
		private Enumerator<IPropertyValidator> <>7__wrap4; //Field offset: 0x58
		private bool <hasFailure>5__6; //Field offset: 0x70
		private IEnumerator<ValidationFailure> <>7__wrap6; //Field offset: 0x78
		private Enumerator<IValidationRule> <>7__wrap7; //Field offset: 0x80

		private override ValidationFailure System.Collections.Generic.IEnumerator<FluentValidation.Results.ValidationFailure>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <Validate>d__65(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ValidationFailure> System.Collections.Generic.IEnumerable<FluentValidation.Results.ValidationFailure>.GetEnumerator() { }

		[DebuggerHidden]
		private override ValidationFailure System.Collections.Generic.IEnumerator<FluentValidation.Results.ValidationFailure>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <ValidateAsync>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEnumerable`1<ValidationFailure>> <>t__builder; //Field offset: 0x8
		public IValidationContext context; //Field offset: 0x20
		public PropertyRule <>4__this; //Field offset: 0x28
		public CancellationToken cancellation; //Field offset: 0x30
		private string <propertyName>5__2; //Field offset: 0x38
		private CascadeMode <cascade>5__3; //Field offset: 0x40
		private List<ValidationFailure> <failures>5__4; //Field offset: 0x48
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x50
		private Enumerator<IPropertyValidator> <>7__wrap4; //Field offset: 0x58
		private TaskAwaiter<IEnumerable`1<ValidationFailure>> <>u__2; //Field offset: 0x70
		private List<ValidationFailure> <>7__wrap5; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly List<IPropertyValidator> _validators; //Field offset: 0x10
	private Func<CascadeMode> _cascadeModeThunk; //Field offset: 0x18
	private string _propertyDisplayName; //Field offset: 0x20
	private string _propertyName; //Field offset: 0x28
	private String[] _ruleSet; //Field offset: 0x30
	private Func<IValidationContext, Boolean> _condition; //Field offset: 0x38
	private Func<IValidationContext, CancellationToken, Task`1<Boolean>> _asyncCondition; //Field offset: 0x40
	[CompilerGenerated]
	private readonly MemberInfo <Member>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<Object, Object> <PropertyFunc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly LambdaExpression <Expression>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IStringSource <DisplayName>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Action<Object, IEnumerable`1<ValidationFailure>> <OnFailure>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Type <TypeToValidate>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Func<MessageBuilderContext, String> <MessageBuilder>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private List<IValidationRule> <DependentRules>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Func<Object, Object> <Transformer>k__BackingField; //Field offset: 0x88

	public IPropertyValidator CurrentValidator
	{
		 get { } //Length: 58
	}

	public private List<IValidationRule> DependentRules
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public IStringSource DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LambdaExpression Expression
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<MessageBuilderContext, String> MessageBuilder
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Action<Object, IEnumerable`1<ValidationFailure>> OnFailure
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<Object, Object> PropertyFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string PropertyName
	{
		 get { } //Length: 5
		 set { } //Length: 54
	}

	public override String[] RuleSets
	{
		 get { } //Length: 5
	}

	public Func<Object, Object> Transformer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IEnumerable<IPropertyValidator> Validators
	{
		 get { } //Length: 5
	}

	public PropertyRule(MemberInfo member, Func<Object, Object> propertyFunc, LambdaExpression expression, Func<CascadeMode> cascadeModeThunk, Type typeToValidate, Type containerType) { }

	public void AddValidator(IPropertyValidator validator) { }

	public override void ApplyCondition(Func<PropertyValidatorContext, Boolean> predicate, ApplyConditionTo applyConditionTo = 0) { }

	public override void ApplySharedCondition(Func<IValidationContext, Boolean> condition) { }

	public static PropertyRule Create(Expression<Func`2<T, TProperty>> expression, Func<CascadeMode> cascadeModeThunk, bool bypassCache = false) { }

	public IPropertyValidator get_CurrentValidator() { }

	[CompilerGenerated]
	public List<IValidationRule> get_DependentRules() { }

	[CompilerGenerated]
	public IStringSource get_DisplayName() { }

	[CompilerGenerated]
	public LambdaExpression get_Expression() { }

	[CompilerGenerated]
	public Func<MessageBuilderContext, String> get_MessageBuilder() { }

	[CompilerGenerated]
	public Action<Object, IEnumerable`1<ValidationFailure>> get_OnFailure() { }

	[CompilerGenerated]
	public Func<Object, Object> get_PropertyFunc() { }

	public string get_PropertyName() { }

	public override String[] get_RuleSets() { }

	[CompilerGenerated]
	public Func<Object, Object> get_Transformer() { }

	public override IEnumerable<IPropertyValidator> get_Validators() { }

	public string GetDisplayName(ICommonContext context) { }

	protected override IEnumerable<ValidationFailure> InvokePropertyValidator(IValidationContext context, IPropertyValidator validator, string propertyName) { }

	[AsyncStateMachine(typeof(<InvokePropertyValidatorAsync>d__68))]
	protected override Task<IEnumerable`1<ValidationFailure>> InvokePropertyValidatorAsync(IValidationContext context, IPropertyValidator validator, string propertyName, CancellationToken cancellation) { }

	[AsyncStateMachine(typeof(<RunDependentRulesAsync>d__67))]
	private Task<IEnumerable`1<ValidationFailure>> RunDependentRulesAsync(IValidationContext context, CancellationToken cancellation) { }

	[CompilerGenerated]
	private void set_DependentRules(List<IValidationRule> value) { }

	[CompilerGenerated]
	public void set_DisplayName(IStringSource value) { }

	public void set_PropertyName(string value) { }

	[IteratorStateMachine(typeof(<Validate>d__65))]
	public override IEnumerable<ValidationFailure> Validate(IValidationContext context) { }

	[AsyncStateMachine(typeof(<ValidateAsync>d__66))]
	public override Task<IEnumerable`1<ValidationFailure>> ValidateAsync(IValidationContext context, CancellationToken cancellation) { }

}
