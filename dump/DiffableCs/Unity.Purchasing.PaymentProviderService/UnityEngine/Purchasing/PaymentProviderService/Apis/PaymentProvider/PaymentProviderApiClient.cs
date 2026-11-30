namespace UnityEngine.Purchasing.PaymentProviderService.Apis.PaymentProvider;

internal class PaymentProviderApiClient : BaseApiClient, IPaymentProviderApiClient
{
	[CompilerGenerated]
	private struct <GetOrderAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response`1<OrderResponse>> <>t__builder; //Field offset: 0x8
		public Configuration operationConfiguration; //Field offset: 0x20
		public PaymentProviderApiClient <>4__this; //Field offset: 0x28
		public GetOrderRequest request; //Field offset: 0x30
		private Dictionary<String, Type> <statusCodeToTypeMap>5__2; //Field offset: 0x38
		private TaskAwaiter<HttpClientResponse> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitiatePaymentProviderOrderAsync>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response`1<OrderResponse>> <>t__builder; //Field offset: 0x8
		public Configuration operationConfiguration; //Field offset: 0x20
		public PaymentProviderApiClient <>4__this; //Field offset: 0x28
		public InitiatePaymentProviderOrderRequest request; //Field offset: 0x30
		private Dictionary<String, Type> <statusCodeToTypeMap>5__2; //Field offset: 0x38
		private TaskAwaiter<HttpClientResponse> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListEntitledAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response`1<List`1<OrderResponse>>> <>t__builder; //Field offset: 0x8
		public Configuration operationConfiguration; //Field offset: 0x20
		public PaymentProviderApiClient <>4__this; //Field offset: 0x28
		public ListEntitledRequest request; //Field offset: 0x30
		private Dictionary<String, Type> <statusCodeToTypeMap>5__2; //Field offset: 0x38
		private TaskAwaiter<HttpClientResponse> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ListPaymentProvidersAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response`1<PaymentProvidersResponse>> <>t__builder; //Field offset: 0x8
		public Configuration operationConfiguration; //Field offset: 0x20
		public PaymentProviderApiClient <>4__this; //Field offset: 0x28
		public ListPaymentProvidersRequest request; //Field offset: 0x30
		private Dictionary<String, Type> <statusCodeToTypeMap>5__2; //Field offset: 0x38
		private TaskAwaiter<HttpClientResponse> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LookupStoreOverridesAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response`1<Dictionary`2<String, Dictionary`2<String, StoreOverrideMatch>>>> <>t__builder; //Field offset: 0x8
		public Configuration operationConfiguration; //Field offset: 0x20
		public PaymentProviderApiClient <>4__this; //Field offset: 0x28
		public LookupStoreOverridesRequest request; //Field offset: 0x30
		private Dictionary<String, Type> <statusCodeToTypeMap>5__2; //Field offset: 0x38
		private TaskAwaiter<HttpClientResponse> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RegisterLinkOutSessionAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response`1<LinkOutSessionRegisterResponse>> <>t__builder; //Field offset: 0x8
		public Configuration operationConfiguration; //Field offset: 0x20
		public PaymentProviderApiClient <>4__this; //Field offset: 0x28
		public RegisterLinkOutSessionRequest request; //Field offset: 0x30
		private Dictionary<String, Type> <statusCodeToTypeMap>5__2; //Field offset: 0x38
		private TaskAwaiter<HttpClientResponse> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateOrderAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Response`1<OrderResponse>> <>t__builder; //Field offset: 0x8
		public Configuration operationConfiguration; //Field offset: 0x20
		public PaymentProviderApiClient <>4__this; //Field offset: 0x28
		public UpdateOrderRequest request; //Field offset: 0x30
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

	public PaymentProviderApiClient(IHttpClient httpClient, IAccessToken accessToken, Configuration configuration = null) { }

	public Configuration get_Configuration() { }

	[AsyncStateMachine(typeof(<GetOrderAsync>d__7))]
	public override Task<Response`1<OrderResponse>> GetOrderAsync(GetOrderRequest request, Configuration operationConfiguration = null) { }

	[AsyncStateMachine(typeof(<InitiatePaymentProviderOrderAsync>d__8))]
	public override Task<Response`1<OrderResponse>> InitiatePaymentProviderOrderAsync(InitiatePaymentProviderOrderRequest request, Configuration operationConfiguration = null) { }

	[AsyncStateMachine(typeof(<ListEntitledAsync>d__9))]
	public override Task<Response`1<List`1<OrderResponse>>> ListEntitledAsync(ListEntitledRequest request, Configuration operationConfiguration = null) { }

	[AsyncStateMachine(typeof(<ListPaymentProvidersAsync>d__10))]
	public override Task<Response`1<PaymentProvidersResponse>> ListPaymentProvidersAsync(ListPaymentProvidersRequest request, Configuration operationConfiguration = null) { }

	[AsyncStateMachine(typeof(<LookupStoreOverridesAsync>d__11))]
	public override Task<Response`1<Dictionary`2<String, Dictionary`2<String, StoreOverrideMatch>>>> LookupStoreOverridesAsync(LookupStoreOverridesRequest request, Configuration operationConfiguration = null) { }

	[AsyncStateMachine(typeof(<RegisterLinkOutSessionAsync>d__12))]
	public override Task<Response`1<LinkOutSessionRegisterResponse>> RegisterLinkOutSessionAsync(RegisterLinkOutSessionRequest request, Configuration operationConfiguration = null) { }

	[AsyncStateMachine(typeof(<UpdateOrderAsync>d__13))]
	public override Task<Response`1<OrderResponse>> UpdateOrderAsync(UpdateOrderRequest request, Configuration operationConfiguration = null) { }

}
