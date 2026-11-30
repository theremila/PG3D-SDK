namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
internal class CheckoutLauncherCoordinator
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 2})]
		public static Func<String, IDeepLinkCheckoutSignal> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IDeepLinkCheckoutSignal <.ctor>b__9_0(string scheme) { }

	}

	[CompilerGenerated]
	private struct <AwaitLauncher>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<CheckoutResult> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Task<CheckoutResult> launcherTask; //Field offset: 0x20
		[Nullable(0)]
		public CheckoutLauncherCoordinator <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string url; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<CheckoutResult> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LaunchCheckoutAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<CheckoutResult> <>t__builder; //Field offset: 0x8
		public CheckoutPresentationMode mode; //Field offset: 0x20
		[Nullable(0)]
		public CheckoutLauncherCoordinator <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string url; //Field offset: 0x30
		[Nullable(0)]
		private CancellationTokenSource <cts>5__2; //Field offset: 0x38
		[Nullable(0)]
		private IDeepLinkCheckoutSignal <deepLinkSignal>5__3; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Task<CheckoutResult> <launcherTask>5__4; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<CheckoutResult> <>u__1; //Field offset: 0x50
		[Nullable(0)]
		private TaskAwaiter<Task> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IUtil m_Util; //Field offset: 0x10
	private readonly ILogger m_Logger; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private readonly Func<IWebViewLauncher> m_BuiltInLauncherFactory; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 2})]
	private readonly Func<String, IDeepLinkCheckoutSignal> m_DeepLinkSignalFactory; //Field offset: 0x28
	[Nullable(2)]
	private IWebViewLauncher m_OverrideLauncher; //Field offset: 0x30
	[Nullable(2)]
	private IWebViewLauncher m_BuiltInLauncher; //Field offset: 0x38
	[Nullable(2)]
	private string m_DeepLinkScheme; //Field offset: 0x40
	private bool m_LoggedFallback; //Field offset: 0x48

	internal CheckoutLauncherCoordinator(IUtil util, ILogger logger) { }

	internal CheckoutLauncherCoordinator(IUtil util, ILogger logger, Func<IWebViewLauncher> builtInLauncherFactory, Func<String, IDeepLinkCheckoutSignal> deepLinkSignalFactory = null) { }

	[AsyncStateMachine(typeof(<AwaitLauncher>d__13))]
	private Task<CheckoutResult> AwaitLauncher(Task<CheckoutResult> launcherTask, string url) { }

	private CheckoutResult FallbackOnLauncherFailure(string url, string message) { }

	[AsyncStateMachine(typeof(<LaunchCheckoutAsync>d__12))]
	internal Task<CheckoutResult> LaunchCheckoutAsync(string url, CheckoutPresentationMode mode) { }

	[NullableContext(2)]
	private IWebViewLauncher ResolveWebViewLauncher() { }

}
