namespace FluentValidation.Internal;

public class CollectionPropertyRule : PropertyRule
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		private struct <<InvokePropertyValidatorAsync>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<IEnumerable`1<ValidationFailure>> <>t__builder; //Field offset: 0x0
			public <>c__DisplayClass10_0<T, TElement> <>4__this; //Field offset: 0x0
			public TElement v; //Field offset: 0x0
			public int index; //Field offset: 0x0
			private TaskAwaiter<IEnumerable`1<ValidationFailure>> <>u__1; //Field offset: 0x0

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public CollectionPropertyRule<T, TElement> <>4__this; //Field offset: 0x0
		public IValidationContext context; //Field offset: 0x0
		public IEnumerable<TElement> collectionPropertyValue; //Field offset: 0x0
		public string propertyName; //Field offset: 0x0
		public IPropertyValidator validator; //Field offset: 0x0
		public CancellationToken cancellation; //Field offset: 0x0
		public ValidationContext<T> actualContext; //Field offset: 0x0

		public <>c__DisplayClass10_0() { }

		[AsyncStateMachine(typeof(<<InvokePropertyValidatorAsync>b__0>d))]
		internal Task<IEnumerable`1<ValidationFailure>> <InvokePropertyValidatorAsync>b__0(TElement v, int index) { }

	}

	[CompilerGenerated]
	private struct <InvokePropertyValidatorAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEnumerable`1<ValidationFailure>> <>t__builder; //Field offset: 0x0
		public CollectionPropertyRule<T, TElement> <>4__this; //Field offset: 0x0
		public IValidationContext context; //Field offset: 0x0
		public string propertyName; //Field offset: 0x0
		public IPropertyValidator validator; //Field offset: 0x0
		public CancellationToken cancellation; //Field offset: 0x0
		private <>c__DisplayClass10_0<T, TElement> <>8__1; //Field offset: 0x0
		private PropertyValidatorContext <propertyContext>5__2; //Field offset: 0x0
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x0
		private List<ValidationFailure> <results>5__3; //Field offset: 0x0
		private IEnumerator<Task`1<IEnumerable`1<ValidationFailure>>> <>7__wrap3; //Field offset: 0x0
		private TaskAwaiter<IEnumerable`1<ValidationFailure>> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Func<TElement, Boolean> <Filter>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Func<Object, IEnumerable`1<TElement>, TElement, Int32, String> <IndexBuilder>k__BackingField; //Field offset: 0x0

	public Func<TElement, Boolean> Filter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Func<Object, IEnumerable`1<TElement>, TElement, Int32, String> IndexBuilder
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CollectionPropertyRule`2(MemberInfo member, Func<Object, Object> propertyFunc, LambdaExpression expression, Func<CascadeMode> cascadeModeThunk, Type typeToValidate, Type containerType) { }

	public static CollectionPropertyRule<T, TElement> Create(Expression<Func`2<T, IEnumerable`1<TElement>>> expression, Func<CascadeMode> cascadeModeThunk) { }

	[CompilerGenerated]
	public Func<TElement, Boolean> get_Filter() { }

	[CompilerGenerated]
	public Func<Object, IEnumerable`1<TElement>, TElement, Int32, String> get_IndexBuilder() { }

	private string InferPropertyName(LambdaExpression expression) { }

	protected virtual IEnumerable<ValidationFailure> InvokePropertyValidator(IValidationContext context, IPropertyValidator validator, string propertyName) { }

	[AsyncStateMachine(typeof(<InvokePropertyValidatorAsync>d__10))]
	protected virtual Task<IEnumerable`1<ValidationFailure>> InvokePropertyValidatorAsync(IValidationContext context, IPropertyValidator validator, string propertyName, CancellationToken cancellation) { }

}
