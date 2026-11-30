namespace UnityEngine.Purchasing.PaymentProviderService;

internal class PaymentProviderServiceExceptionMapper : IPaymentProviderServiceExceptionMapper
{
	[CompilerGenerated]
	private sealed class <>c__0
	{
		public static readonly <>c__0<T> <>9; //Field offset: 0x0
		public static Func<ValidationErrorBody, FieldValidationErrors> <>9__0_0; //Field offset: 0x0

		private static <>c__0`1() { }

		public <>c__0`1() { }

		internal FieldValidationErrors <InvokeAndMapServiceExceptions>b__0_0(ValidationErrorBody error) { }

	}

	[CompilerGenerated]
	private struct <InvokeAndMapServiceExceptions>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Func<Task`1<T>> caller; //Field offset: 0x0
		public PaymentProviderServiceExceptionMapper <>4__this; //Field offset: 0x0
		private TaskAwaiter<T> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public PaymentProviderServiceExceptionMapper() { }

	[CompilerGenerated]
	private string <ConcatenateValidationFieldsWithMessages>b__3_0(FieldValidationErrors e) { }

	internal string ConcatenateFieldValidationMessages(FieldValidationErrors error) { }

	internal string ConcatenateValidationFields(ValidationError error) { }

	internal string ConcatenateValidationFieldsWithMessages(ValidationError error) { }

	internal string GetValidationField(FieldValidationErrors error) { }

	[AsyncStateMachine(typeof(<InvokeAndMapServiceExceptions>d__0`1))]
	public override Task<T> InvokeAndMapServiceExceptions(Func<Task`1<T>> caller) { }

}
