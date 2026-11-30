namespace UnityEngine.Purchasing;

[Preserve]
internal class GoogleAdvertisingIdClient : IGoogleAdvertisingIdClient
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <FetchGaidAsync>b__4_0() { }

	}

	[CompilerGenerated]
	private struct <FetchGaidAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		private TaskAwaiter<String> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private static AndroidJavaClass s_AdsInfoClass; //Field offset: 0x0
	private static Nullable<Boolean> s_ClassAvailable; //Field offset: 0x8

	public GoogleAdvertisingIdClient() { }

	[AsyncStateMachine(typeof(<FetchGaidAsync>d__4))]
	public override Task<String> FetchGaidAsync() { }

	[NullableContext(2)]
	private static AndroidJavaClass GetAdsInfoClass() { }

}
