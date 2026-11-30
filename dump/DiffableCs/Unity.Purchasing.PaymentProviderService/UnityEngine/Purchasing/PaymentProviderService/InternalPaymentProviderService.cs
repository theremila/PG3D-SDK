namespace UnityEngine.Purchasing.PaymentProviderService;

internal class InternalPaymentProviderService : IPaymentProviderService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, String>, String> <>9__14_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, String>, String> <>9__14_1; //Field offset: 0x10
		public static Func<OrderResponseLineItemsInner, LineItem> <>9__22_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal LineItem <CreateOrderDataFromResponse>b__22_0(OrderResponseLineItemsInner lineItemResponse) { }

		internal string <GetUrl>b__14_0(KeyValuePair<String, String> kvp) { }

		internal string <GetUrl>b__14_1(KeyValuePair<String, String> kvp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		private struct <<GetUrl>b__2>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass14_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<Response`1<OrderResponse>> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public InternalPaymentProviderService <>4__this; //Field offset: 0x10
		public InitiatePaymentProviderOrderRequest request; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		[AsyncStateMachine(typeof(<<GetUrl>b__2>d))]
		internal Task<OrderData> <GetUrl>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		private struct <<UpdateOrder>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass17_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<Response`1<OrderResponse>> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public InternalPaymentProviderService <>4__this; //Field offset: 0x10
		public UpdateOrderRequest request; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		[AsyncStateMachine(typeof(<<UpdateOrder>b__0>d))]
		internal Task<OrderData> <UpdateOrder>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		private struct <<GetOrder>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass18_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<Response`1<OrderResponse>> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public InternalPaymentProviderService <>4__this; //Field offset: 0x10
		public GetOrderRequest request; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		[AsyncStateMachine(typeof(<<GetOrder>b__0>d))]
		internal Task<OrderData> <GetOrder>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		private struct <<GetEntitledOrders>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<List`1<OrderData>> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass19_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<Response`1<List`1<OrderResponse>>> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public InternalPaymentProviderService <>4__this; //Field offset: 0x10
		public ListEntitledRequest request; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		[AsyncStateMachine(typeof(<<GetEntitledOrders>b__0>d))]
		internal Task<List`1<OrderData>> <GetEntitledOrders>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		private struct <<GetEligiblePaymentProviders>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Providers", "PaymentOptionsPopupEnabled"})]
			public AsyncTaskMethodBuilder<ValueTuple`2<List`1<String>, Boolean>> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass20_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<Response`1<PaymentProvidersResponse>> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public InternalPaymentProviderService <>4__this; //Field offset: 0x10
		public ListPaymentProvidersRequest request; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		[AsyncStateMachine(typeof(<<GetEligiblePaymentProviders>b__0>d))]
		internal Task<ValueTuple`2<List`1<String>, Boolean>> <GetEligiblePaymentProviders>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		private struct <<RegisterLinkOutSession>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass21_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<Response`1<LinkOutSessionRegisterResponse>> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public InternalPaymentProviderService <>4__this; //Field offset: 0x10
		public RegisterLinkOutSessionRequest request; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		[AsyncStateMachine(typeof(<<RegisterLinkOutSession>b__0>d))]
		internal Task<String> <RegisterLinkOutSession>b__0() { }

	}

	[CompilerGenerated]
	private struct <GetEligiblePaymentProviders>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Providers", "PaymentOptionPopupEnabled"})]
		public AsyncTaskMethodBuilder<ValueTuple`2<List`1<String>, Boolean>> <>t__builder; //Field offset: 0x8
		public InternalPaymentProviderService <>4__this; //Field offset: 0x20
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Providers", "PaymentOptionsPopupEnabled"})]
		private TaskAwaiter<ValueTuple`2<List`1<String>, Boolean>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetEntitledOrders>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<List`1<OrderData>> <>t__builder; //Field offset: 0x8
		public InternalPaymentProviderService <>4__this; //Field offset: 0x20
		private TaskAwaiter<List`1<OrderData>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetOrder>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
		public InternalPaymentProviderService <>4__this; //Field offset: 0x20
		public string orderId; //Field offset: 0x28
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetUrl>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
		public InternalPaymentProviderService <>4__this; //Field offset: 0x20
		public string locale; //Field offset: 0x28
		public PlayerIdentity playerIdentity; //Field offset: 0x30
		public string displayName; //Field offset: 0x38
		public string currencyCode; //Field offset: 0x40
		public string catalogListingId; //Field offset: 0x48
		public string country; //Field offset: 0x50
		public string paymentProviderOverride; //Field offset: 0x58
		public IReadOnlyList<PaymentProviderToken> paymentProviderTokens; //Field offset: 0x60
		public string customReferenceId; //Field offset: 0x68
		public IReadOnlyDictionary<String, String> customMetadata; //Field offset: 0x70
		public DeviceInfo deviceInfo; //Field offset: 0x78
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RegisterLinkOutSession>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public InternalPaymentProviderService <>4__this; //Field offset: 0x20
		public PlayerIdentity playerIdentity; //Field offset: 0x28
		public DeviceInfo deviceInfo; //Field offset: 0x30
		private TaskAwaiter<String> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateOrder>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
		public InternalPaymentProviderService <>4__this; //Field offset: 0x20
		public string orderId; //Field offset: 0x28
		public UpdateOrderStatus status; //Field offset: 0x30
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IPaymentProviderServiceExceptionMapper m_ServiceExceptionMapper; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IEnvironmentId <m_EnvironmentId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ICloudProjectId <m_CloudProjectId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPaymentProviderApiClient <PaymentProviderApiClient>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Configuration <Configuration>k__BackingField; //Field offset: 0x30

	private Configuration Configuration
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private ICloudProjectId m_CloudProjectId
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private IEnvironmentId m_EnvironmentId
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private IPaymentProviderApiClient PaymentProviderApiClient
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	internal InternalPaymentProviderService(IAccessToken accessToken, IEnvironmentId environmentId, ICloudProjectId cloudProjectId, string baseUrl = null) { }

	internal static CatalogProductType CatalogProductTypeFromString(string type) { }

	private void CheckForCloudProjectInfo() { }

	private OrderData CreateOrderDataFromResponse(OrderResponse orderResponse) { }

	private List<OrderData> CreateOrderDataListFromResponse(List<OrderResponse> results) { }

	[CompilerGenerated]
	private Configuration get_Configuration() { }

	[CompilerGenerated]
	private ICloudProjectId get_m_CloudProjectId() { }

	[CompilerGenerated]
	private IEnvironmentId get_m_EnvironmentId() { }

	[CompilerGenerated]
	private IPaymentProviderApiClient get_PaymentProviderApiClient() { }

	[AsyncStateMachine(typeof(<GetEligiblePaymentProviders>d__20))]
	public override Task<ValueTuple`2<List`1<String>, Boolean>> GetEligiblePaymentProviders() { }

	[AsyncStateMachine(typeof(<GetEntitledOrders>d__19))]
	public override Task<List`1<OrderData>> GetEntitledOrders() { }

	[AsyncStateMachine(typeof(<GetOrder>d__18))]
	public override Task<OrderData> GetOrder(string orderId) { }

	[AsyncStateMachine(typeof(<GetUrl>d__14))]
	public override Task<OrderData> GetUrl(string catalogListingId, string displayName, string locale, string currencyCode, string country, PlayerIdentity playerIdentity, string paymentProviderOverride, string customReferenceId, IReadOnlyDictionary<String, String> customMetadata, DeviceInfo deviceInfo, IReadOnlyList<PaymentProviderToken> paymentProviderTokens) { }

	private static List<OrderRequestExternalTransactionTokensInner> MapExternalTransactionTokens(IReadOnlyList<PaymentProviderToken> paymentProviderTokens) { }

	internal static OrderStatus OrderStatusFromString(string orderStatusString) { }

	[AsyncStateMachine(typeof(<RegisterLinkOutSession>d__21))]
	public override Task<String> RegisterLinkOutSession(PlayerIdentity playerIdentity, DeviceInfo deviceInfo) { }

	[AsyncStateMachine(typeof(<UpdateOrder>d__17))]
	public override Task<OrderData> UpdateOrder(string orderId, UpdateOrderStatus status) { }

}
