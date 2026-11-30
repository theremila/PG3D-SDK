namespace PuppeteerSharp;

internal class NetworkEventManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, List`1<ResponseReceivedExtraInfoResponse>, List`1<ResponseReceivedExtraInfoResponse>> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal List<ResponseReceivedExtraInfoResponse> <ResponseExtraInfo>b__9_0(string _, List<ResponseReceivedExtraInfoResponse> __) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public RequestWillBeSentPayload e; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal RequestWillBeSentPayload <StoreRequestWillBeSent>b__0(string _, RequestWillBeSentPayload __) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public FetchRequestPausedResponse e; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal FetchRequestPausedResponse <StoreRequestPaused>b__0(string _, FetchRequestPausedResponse __) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public Request request; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal Request <StoreRequest>b__0(string _, Request __) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public QueuedEventGroup group; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal QueuedEventGroup <QueuedEventGroup>b__0(string _, QueuedEventGroup __) { }

	}

	private readonly ConcurrentDictionary<String, RequestWillBeSentPayload> _requestWillBeSentMap; //Field offset: 0x10
	private readonly ConcurrentDictionary<String, FetchRequestPausedResponse> _requestPausedMap; //Field offset: 0x18
	private readonly ConcurrentDictionary<String, Request> _httpRequestsMap; //Field offset: 0x20
	private readonly ConcurrentDictionary<String, QueuedEventGroup> _queuedEventGroupMap; //Field offset: 0x28
	private readonly ConcurrentDictionary<String, List`1<RedirectInfo>> _queuedRedirectInfoMap; //Field offset: 0x30
	private readonly ConcurrentDictionary<String, List`1<ResponseReceivedExtraInfoResponse>> _responseReceivedExtraInfoMap; //Field offset: 0x38

	public NetworkEventManager() { }

	internal void Forget(string requestId) { }

	internal void ForgetQueuedEventGroup(string networkRequestId) { }

	internal void ForgetRequest(string requestId) { }

	internal void ForgetRequestPaused(string networkRequestId) { }

	internal void ForgetRequestWillBeSent(string networkRequestId) { }

	internal QueuedEventGroup GetQueuedEventGroup(string networkRequestId) { }

	internal Request GetRequest(string networkRequestId) { }

	internal FetchRequestPausedResponse GetRequestPaused(string networkRequestId) { }

	internal RequestWillBeSentPayload GetRequestWillBeSent(string networkRequestId) { }

	internal void QueuedEventGroup(string networkRequestId, QueuedEventGroup group) { }

	private List<RedirectInfo> QueuedRedirectInfo(string fetchRequestId) { }

	internal void QueueRedirectInfo(string fetchRequestId, RedirectInfo redirectInfo) { }

	internal List<ResponseReceivedExtraInfoResponse> ResponseExtraInfo(string networkRequestId) { }

	internal ResponseReceivedExtraInfoResponse ShiftResponseExtraInfo(string networkRequestId) { }

	internal void StoreRequest(string networkRequestId, Request request) { }

	internal void StoreRequestPaused(string networkRequestId, FetchRequestPausedResponse e) { }

	internal void StoreRequestWillBeSent(string networkRequestId, RequestWillBeSentPayload e) { }

	internal RedirectInfo TakeQueuedRedirectInfo(string fetchRequestId) { }

}
