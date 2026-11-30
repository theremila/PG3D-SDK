namespace UnityEngine.Purchasing.Registration;

internal class IapCoreInitializeCallback : IInitializablePackage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<String> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal void <InitializeDeepLinkService>b__12_0(string link) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public CoreRegistry registry; //Field offset: 0x10
		public ITelemetryMetricsInstanceWrapper metricsInstanceWrapper; //Field offset: 0x18
		public ITelemetryDiagnosticsInstanceWrapper diagnosticsInstanceWrapper; //Field offset: 0x20

		public <>c__DisplayClass5_0() { }

		internal void <Initialize>b__0() { }

	}

	[CompilerGenerated]
	private struct <OnDeepLinkActivated>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string link; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static DeepLinkService s_DeepLinkService; //Field offset: 0x0

	public IapCoreInitializeCallback() { }

	private static void CacheInitializedEnvironment(CoreRegistry registry) { }

	private static string GetCurrentEnvironment(CoreRegistry registry) { }

	private string GetHost(IProjectConfiguration projectConfiguration) { }

	internal static string GetLiveContentHost(IProjectConfiguration projectConfiguration, string projectId) { }

	private string GetWebshopHost(IProjectConfiguration projectConfiguration) { }

	public override Task Initialize(CoreRegistry registry) { }

	private void InitializeDeepLinkService(CoreRegistry registry) { }

	private void InitializeLiveContentAdapterService(CoreRegistry registry) { }

	private void InitializePaymentProviderService(CoreRegistry registry) { }

	private static void InitializeSessionEvents() { }

	private static void InitializeTelemetryComponents(ITelemetryMetricsInstanceWrapper metricsInstanceWrapper, ITelemetryDiagnosticsInstanceWrapper diagnosticsInstanceWrapper) { }

	private void InitializeWebshopService(CoreRegistry registry) { }

	private static bool IsWebshopDeepLink(string link) { }

	[AsyncStateMachine(typeof(<OnDeepLinkActivated>d__14))]
	private static Task OnDeepLinkActivated(string link) { }

	private static void PrefetchConnectionsSettings() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void Register() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStatics() { }

}
