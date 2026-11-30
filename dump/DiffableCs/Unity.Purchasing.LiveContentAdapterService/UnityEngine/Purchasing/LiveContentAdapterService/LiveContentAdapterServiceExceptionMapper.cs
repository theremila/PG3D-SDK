namespace UnityEngine.Purchasing.LiveContentAdapterService;

internal class LiveContentAdapterServiceExceptionMapper : ILiveContentAdapterServiceExceptionMapper
{
	[CompilerGenerated]
	private struct <InvokeAndMapServiceExceptions>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Func<Task`1<T>> caller; //Field offset: 0x0
		private TaskAwaiter<T> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public LiveContentAdapterServiceExceptionMapper() { }

	[AsyncStateMachine(typeof(<InvokeAndMapServiceExceptions>d__0`1))]
	public override Task<T> InvokeAndMapServiceExceptions(Func<Task`1<T>> caller) { }

}
