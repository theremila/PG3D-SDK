namespace UnityEngine.Purchasing.LiveContentAdapterService;

internal class InternalLiveContentAdapterService : ILiveContentAdapterService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClientFileWithContent, ConfigContentData> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ConfigContentData <CreateConfigContentDataFromResponse>b__7_0(ClientFileWithContent r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		private struct <<GetConfigsContent>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<List`1<ConfigContentData>> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass5_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<Response`1<List`1<ClientFileWithContent>>> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public InternalLiveContentAdapterService <>4__this; //Field offset: 0x10
		public GetPlayerConfigsContentRequest request; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		[AsyncStateMachine(typeof(<<GetConfigsContent>b__0>d))]
		internal Task<List`1<ConfigContentData>> <GetConfigsContent>b__0() { }

	}

	[CompilerGenerated]
	private struct <GetConfigsContent>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<List`1<ConfigContentData>> <>t__builder; //Field offset: 0x8
		public InternalLiveContentAdapterService <>4__this; //Field offset: 0x20
		public string schema; //Field offset: 0x28
		public string schemaVersion; //Field offset: 0x30
		public Nullable<Int32> limit; //Field offset: 0x38
		public string after; //Field offset: 0x40
		private TaskAwaiter<List`1<ConfigContentData>> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ILiveContentAdapterServiceExceptionMapper m_ServiceExceptionMapper; //Field offset: 0x10
	private readonly IEnvironmentId m_EnvironmentId; //Field offset: 0x18
	private readonly IClientApiClient m_ApiClient; //Field offset: 0x20
	private readonly Configuration m_Configuration; //Field offset: 0x28

	internal InternalLiveContentAdapterService(IAccessToken accessToken, IEnvironmentId environmentId, string baseUrl) { }

	private void CheckForCloudProjectInfo() { }

	private static List<ConfigContentData> CreateConfigContentDataFromResponse(List<ClientFileWithContent> results) { }

	[AsyncStateMachine(typeof(<GetConfigsContent>d__5))]
	public override Task<List`1<ConfigContentData>> GetConfigsContent(string schema = null, string schemaVersion = null, Nullable<Int32> limit = null, string after = null) { }

}
