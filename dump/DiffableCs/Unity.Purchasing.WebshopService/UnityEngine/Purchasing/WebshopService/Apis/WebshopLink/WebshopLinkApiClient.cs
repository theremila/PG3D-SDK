namespace UnityEngine.Purchasing.WebshopService.Apis.WebshopLink;

internal class WebshopLinkApiClient : BaseApiClient, IWebshopLinkApiClient
{
	[CompilerGenerated]
	private struct <CreateWebshopLinkAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response`1<WebshopLink>> <>t__builder; //Field offset: 0x8
		public Configuration operationConfiguration; //Field offset: 0x20
		public WebshopLinkApiClient <>4__this; //Field offset: 0x28
		public CreateWebshopLinkRequest request; //Field offset: 0x30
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

	public WebshopLinkApiClient(IHttpClient httpClient, IAccessToken accessToken, Configuration configuration = null) { }

	[AsyncStateMachine(typeof(<CreateWebshopLinkAsync>d__7))]
	public override Task<Response`1<WebshopLink>> CreateWebshopLinkAsync(CreateWebshopLinkRequest request, Configuration operationConfiguration = null) { }

	public Configuration get_Configuration() { }

}
