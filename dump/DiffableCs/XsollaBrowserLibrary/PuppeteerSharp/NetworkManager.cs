namespace PuppeteerSharp;

internal class NetworkManager
{
	[CompilerGenerated]
	private struct <Client_MessageReceived>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MessageEventArgs e; //Field offset: 0x28
		public NetworkManager <>4__this; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitializeAsync>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public NetworkManager <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnAuthRequiredAsync>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public NetworkManager <>4__this; //Field offset: 0x20
		public FetchAuthRequiredResponse e; //Field offset: 0x28
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnRequestAsync>d__56 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RequestWillBeSentPayload e; //Field offset: 0x20
		public NetworkManager <>4__this; //Field offset: 0x28
		public string fetchRequestId; //Field offset: 0x30
		private List<IRequest> <redirectChain>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Frame> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnRequestPausedAsync>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public NetworkManager <>4__this; //Field offset: 0x20
		public FetchRequestPausedResponse e; //Field offset: 0x28
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnRequestWillBeSentAsync>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public NetworkManager <>4__this; //Field offset: 0x20
		public RequestWillBeSentPayload e; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnResponseReceivedExtraInfoAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public NetworkManager <>4__this; //Field offset: 0x20
		public ResponseReceivedExtraInfoResponse e; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CDPSession _client; //Field offset: 0x10
	private readonly ILogger _logger; //Field offset: 0x18
	private readonly ConcurrentSet<String> _attemptedAuthentications; //Field offset: 0x20
	private readonly bool _ignoreHTTPSErrors; //Field offset: 0x28
	private readonly InternalNetworkConditions _emulatedNetworkConditions; //Field offset: 0x30
	private readonly NetworkEventManager _networkEventManager; //Field offset: 0x38
	private Dictionary<String, String> _extraHTTPHeaders; //Field offset: 0x40
	private Credentials _credentials; //Field offset: 0x48
	private bool _userRequestInterceptionEnabled; //Field offset: 0x50
	private bool _protocolRequestInterceptionEnabled; //Field offset: 0x51
	[CompilerGenerated]
	private EventHandler<ResponseCreatedEventArgs> Response; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler<RequestEventArgs> Request; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler<RequestEventArgs> RequestFinished; //Field offset: 0x68
	[CompilerGenerated]
	private EventHandler<RequestEventArgs> RequestFailed; //Field offset: 0x70
	[CompilerGenerated]
	private EventHandler<RequestEventArgs> RequestServedFromCache; //Field offset: 0x78
	[CompilerGenerated]
	private FrameManager <FrameManager>k__BackingField; //Field offset: 0x80

	internal event EventHandler<RequestEventArgs> Request
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event EventHandler<RequestEventArgs> RequestFailed
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event EventHandler<RequestEventArgs> RequestFinished
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event EventHandler<RequestEventArgs> RequestServedFromCache
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal event EventHandler<ResponseCreatedEventArgs> Response
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal Dictionary<String, String> ExtraHTTPHeaders
	{
		internal get { } //Length: 71
	}

	internal FrameManager FrameManager
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 16
	}

	internal NetworkManager(CDPSession client, bool ignoreHTTPSErrors, FrameManager frameManager) { }

	[CompilerGenerated]
	internal void add_Request(EventHandler<RequestEventArgs> value) { }

	[CompilerGenerated]
	internal void add_RequestFailed(EventHandler<RequestEventArgs> value) { }

	[CompilerGenerated]
	internal void add_RequestFinished(EventHandler<RequestEventArgs> value) { }

	[CompilerGenerated]
	internal void add_RequestServedFromCache(EventHandler<RequestEventArgs> value) { }

	[CompilerGenerated]
	internal void add_Response(EventHandler<ResponseCreatedEventArgs> value) { }

	[AsyncStateMachine(typeof(<Client_MessageReceived>d__45))]
	private void Client_MessageReceived(object sender, MessageEventArgs e) { }

	private void EmitLoadingFailed(LoadingFailedEventResponse e) { }

	private void EmitLoadingFinished(LoadingFinishedEventResponse e) { }

	private void EmitResponseEvent(ResponseReceivedResponse e, ResponseReceivedExtraInfoResponse extraInfo) { }

	private void ForgetRequest(Request request, bool events) { }

	internal Dictionary<String, String> get_ExtraHTTPHeaders() { }

	[CompilerGenerated]
	internal FrameManager get_FrameManager() { }

	private void HandleRequestRedirect(Request request, ResponsePayload responseMessage, ResponseReceivedExtraInfoResponse extraInfo) { }

	[AsyncStateMachine(typeof(<InitializeAsync>d__35))]
	internal Task InitializeAsync() { }

	[AsyncStateMachine(typeof(<OnAuthRequiredAsync>d__54))]
	private Task OnAuthRequiredAsync(FetchAuthRequiredResponse e) { }

	private void OnLoadingFailed(LoadingFailedEventResponse e) { }

	private void OnLoadingFinished(LoadingFinishedEventResponse e) { }

	[AsyncStateMachine(typeof(<OnRequestAsync>d__56))]
	private Task OnRequestAsync(RequestWillBeSentPayload e, string fetchRequestId) { }

	[AsyncStateMachine(typeof(<OnRequestPausedAsync>d__55))]
	private Task OnRequestPausedAsync(FetchRequestPausedResponse e) { }

	private void OnRequestServedFromCache(RequestServedFromCacheResponse response) { }

	[AsyncStateMachine(typeof(<OnRequestWillBeSentAsync>d__59))]
	private Task OnRequestWillBeSentAsync(RequestWillBeSentPayload e) { }

	private void OnResponseReceived(ResponseReceivedResponse e) { }

	[AsyncStateMachine(typeof(<OnResponseReceivedExtraInfoAsync>d__46))]
	private Task OnResponseReceivedExtraInfoAsync(ResponseReceivedExtraInfoResponse e) { }

	private void PatchRequestEventHeaders(RequestWillBeSentPayload requestWillBeSentEvent, FetchRequestPausedResponse requestPausedEvent) { }

	[CompilerGenerated]
	internal void remove_Request(EventHandler<RequestEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_RequestFailed(EventHandler<RequestEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_RequestFinished(EventHandler<RequestEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_RequestServedFromCache(EventHandler<RequestEventArgs> value) { }

	[CompilerGenerated]
	internal void remove_Response(EventHandler<ResponseCreatedEventArgs> value) { }

	[CompilerGenerated]
	internal void set_FrameManager(FrameManager value) { }

	internal Task SetUserAgentAsync(string userAgent, UserAgentMetadata userAgentMetadata) { }

}
