namespace UnityEngine.Purchasing.LiveContentAdapterService.Apis.Client;

internal class ClientApiClient : BaseApiClient, IClientApiClient
{
	[CompilerGenerated]
	private struct <GetPlayerConfigsContentAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response`1<List`1<ClientFileWithContent>>> <>t__builder; //Field offset: 0x8
		public Configuration operationConfiguration; //Field offset: 0x20
		public ClientApiClient <>4__this; //Field offset: 0x28
		public GetPlayerConfigsContentRequest request; //Field offset: 0x30
		private Dictionary<String, Type> <statusCodeToTypeMap>5__2; //Field offset: 0x38
		private TaskAwaiter<HttpClientResponse> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IAccessToken _accessToken; //Field offset: 0x18
	private Configuration _configuration; //Field offset: 0x20

	public Configuration Configuration
	{
		 get { } //Length: 327
	}

	public ClientApiClient(IHttpClient httpClient, IAccessToken accessToken, Configuration configuration = null) { }

	public Configuration get_Configuration() { }

	[AsyncStateMachine(typeof(<GetPlayerConfigsContentAsync>d__9))]
	public override Task<Response`1<List`1<ClientFileWithContent>>> GetPlayerConfigsContentAsync(GetPlayerConfigsContentRequest request, Configuration operationConfiguration = null) { }

}
