namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
internal class PaymentProviderImpl : InternalStore, IPaymentProvidersExtendedService, IPaymentProviderCallbacks
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ProductDefinition, String> <>9__48_2; //Field offset: 0x8
		[Nullable(0)]
		public static Func<CatalogListingDto, String> <>9__48_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<ProductDetailDto, String> <>9__49_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<PricingDto, String> <>9__49_2; //Field offset: 0x20
		[Nullable(0)]
		public static Func<Order, Boolean> <>9__51_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<CartItem, Boolean> <>9__58_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <CreateProductMetadataFromCatalogListing>b__49_0(ProductDetailDto pd) { }

		[NullableContext(0)]
		internal string <CreateProductMetadataFromCatalogListing>b__49_2(PricingDto p) { }

		[NullableContext(0)]
		internal string <TryFetchProducts>b__48_0(CatalogListingDto result) { }

		[NullableContext(0)]
		internal string <TryFetchProducts>b__48_2(ProductDefinition product) { }

		[NullableContext(0)]
		internal bool <TryFetchPurchases>b__51_0(Order order) { }

		[NullableContext(0)]
		internal bool <TryOpenURL>b__58_0(CartItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x10
		public CheckoutLocation location; //Field offset: 0x18

		public <>c__DisplayClass48_0() { }

		[NullableContext(0)]
		internal ProductMetadata <TryFetchProducts>b__1(CatalogListingDto result) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		[Nullable(0)]
		public string locale; //Field offset: 0x10
		[Nullable(0)]
		public string currency; //Field offset: 0x18

		public <>c__DisplayClass49_0() { }

		[NullableContext(0)]
		internal bool <CreateProductMetadataFromCatalogListing>b__1(ProductDetailDto pd) { }

		[NullableContext(0)]
		internal bool <CreateProductMetadataFromCatalogListing>b__3(PricingDto p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		[Nullable(0)]
		public string storeSpecificId; //Field offset: 0x10

		public <>c__DisplayClass63_0() { }

		[NullableContext(0)]
		internal bool <CheckEntitlement>b__1(Order o) { }

		[NullableContext(0)]
		internal bool <CheckEntitlement>b__2(Order o) { }

		[NullableContext(0)]
		internal bool <CheckEntitlement>b__3(CartItem ci) { }

		internal bool <CheckEntitlement>g__MatchProductId|0(Order order) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass77_0
	{
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<PaymentProviderToken> externalTokens; //Field offset: 0x20
		[Nullable(0)]
		public string paymentProviderName; //Field offset: 0x28

		public <>c__DisplayClass77_0() { }

		internal Task<OrderData> <GetOrInitiateOrder>b__0(string _) { }

	}

	[CompilerGenerated]
	private struct <CancelOrder>d__82 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string transactionId; //Field offset: 0x28
		[Nullable(0)]
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchOutgoingPurchases>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchWebshopUrl>d__71 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x28
		[Nullable(0)]
		public string impressionId; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<PaymentProviderToken> externalTokens; //Field offset: 0x38
		private CheckoutLocation <location>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<WebshopLinkData> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FinishOrder>d__83 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string transactionId; //Field offset: 0x28
		[Nullable(0)]
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GenerateURL>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<PaymentProviderToken> externalTokens; //Field offset: 0x30
		[Nullable(0)]
		private PurchaseFlowContext <context>5__2; //Field offset: 0x38
		[Nullable(0)]
		private PurchaseFlowContext <>7__wrap2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private TaskAwaiter<OrderData> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetEligiblePaymentProviders>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<EligiblePaymentProviders> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Providers", "PaymentOptionPopupEnabled"})]
		private TaskAwaiter<ValueTuple`2<List`1<String>, Boolean>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetEntitledOrders>d__75 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<List`1<OrderData>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private TaskAwaiter<List`1<OrderData>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetOrder>d__81 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string transactionId; //Field offset: 0x28
		[Nullable(0)]
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetProducts>d__74 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<CatalogListingResult> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> productSkus; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<CatalogListingResult> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitiateAndEvictOnFailure>d__78 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<PaymentProviderToken> externalTokens; //Field offset: 0x30
		[Nullable(0)]
		public string paymentProviderName; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitiateOrder>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<OrderData> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x28
		[Nullable(0)]
		public string paymentProviderName; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<PaymentProviderToken> externalTokens; //Field offset: 0x38
		[Nullable(0)]
		private DeviceInfo <deviceInfo>5__2; //Field offset: 0x40
		[Nullable(0)]
		private IPaymentProviderService <>7__wrap2; //Field offset: 0x48
		[Nullable(0)]
		private string <>7__wrap3; //Field offset: 0x50
		[Nullable(0)]
		private string <>7__wrap4; //Field offset: 0x58
		[Nullable(0)]
		private string <>7__wrap5; //Field offset: 0x60
		[Nullable(0)]
		private string <>7__wrap6; //Field offset: 0x68
		[Nullable(0)]
		private string <>7__wrap7; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<PlayerIdentity> <>u__1; //Field offset: 0x78
		[Nullable(0)]
		private TaskAwaiter<OrderData> <>u__2; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenURL>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<PaymentProviderToken> externalTokens; //Field offset: 0x30
		[Nullable(0)]
		public string paymentProviderName; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<CheckoutResult> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PollOrders>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<UnresolvedOrder> <>7__wrap1; //Field offset: 0x28
		[Nullable(0)]
		private UnresolvedOrder <order>5__3; //Field offset: 0x40
		private bool <shouldFinalize>5__4; //Field offset: 0x48
		[Nullable(0)]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PurchaseInternal>d__57 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ICart cart; //Field offset: 0x30
		[Nullable(0)]
		public string paymentProviderName; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RedirectToWebshop>d__69 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x20
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<PaymentProviderToken> externalTokens; //Field offset: 0x30
		[Nullable(0)]
		private string <impressionId>5__2; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<String> <>u__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<CheckoutResult> <>u__3; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RunComplianceCheckAsync>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public ICart cart; //Field offset: 0x28
		[Nullable(0)]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryFetchProducts>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyCollection<ProductDefinition> productDefinitions; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass48_0 <>8__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<CatalogListingResult> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryFetchPurchases>d__51 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<List`1<OrderData>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryFinishTransaction>d__62 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PendingOrder pendingOrder; //Field offset: 0x28
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x30
		[Nullable(0)]
		private string <transactionId>5__2; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryOpenURL>d__58 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ICart cart; //Field offset: 0x28
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<PaymentProviderToken> externalTokens; //Field offset: 0x38
		[Nullable(0)]
		public string paymentProviderName; //Field offset: 0x40
		[Nullable(0)]
		private CartItem <firstCartItem>5__2; //Field offset: 0x48
		private TaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryResolveOrder>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public UnresolvedOrder order; //Field offset: 0x20
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x28
		public bool shouldFinalize; //Field offset: 0x30
		[Nullable(0)]
		private string <orderIdString>5__2; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<OrderData> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <WaitToPoll>d__33 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public PaymentProviderImpl <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <WaitToPoll>d__33(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private static readonly AsyncLocal<PurchaseFlowContext> s_FlowContext; //Field offset: 0x0
	protected IPaymentProviderClientWrapper m_PaymentProviderClientWrapper; //Field offset: 0x60
	protected IWebshopClientWrapper m_WebshopClientWrapper; //Field offset: 0x68
	protected ICatalogListingClient m_CatalogListingClient; //Field offset: 0x70
	private readonly ICurrencyFormatter m_CurrencyFormatter; //Field offset: 0x78
	private IPlayerData m_PlayerData; //Field offset: 0x80
	[Nullable(2)]
	private string m_PaymentProviderOverride; //Field offset: 0x88
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	protected Func<PaymentProviderComplianceContext, Task`1<Boolean>> m_ComplianceCheck; //Field offset: 0x90
	[Nullable(2)]
	private string m_CustomReferenceId; //Field offset: 0x98
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private IReadOnlyDictionary<String, String> m_CustomMetadata; //Field offset: 0xA0
	[Nullable(2)]
	private INativeAppleStore m_NativeStore; //Field offset: 0xA8
	[Nullable(2)]
	private DeviceInfo m_DeviceInfo; //Field offset: 0xB0
	private readonly ConcurrentDictionary<String, Task`1<OrderData>> m_OrderDataCache; //Field offset: 0xB8
	private ILogger m_Logger; //Field offset: 0xC0
	private readonly ILinkOutSessionIdProvider m_LinkOutSessionIdProvider; //Field offset: 0xC8
	protected readonly CheckoutLauncherCoordinator m_CheckoutCoordinator; //Field offset: 0xD0
	private CheckoutPresentationMode m_PaymentCheckoutMode; //Field offset: 0xD8
	private CheckoutPresentationMode m_WebshopMode; //Field offset: 0xDC
	protected IUtil m_Util; //Field offset: 0xE0
	protected UnresolvedOrders m_UnresolvedOrders; //Field offset: 0xE8
	private bool m_ProcessingUnresolvedOrders; //Field offset: 0xF0
	private bool m_CheckoutInProgress; //Field offset: 0xF1

	private static PaymentProviderImpl() { }

	[Inject]
	[Preserve]
	internal PaymentProviderImpl(IPaymentProviderClientWrapper paymentProviderClientWrapper, IWebshopClientWrapper webshopClientWrapper, ICatalogListingClient catalogListingClient, IRetryService retryService, ILogger logger, IUtil util, IPlayerData playerData, ICurrencyFormatter currencyFormatter, ILinkOutSessionIdProvider linkOutSessionIdProvider) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private DeviceInfo <FetchWebshopUrl>b__71_0() { }

	private ICart BuildCartForCatalogListing(string catalogListingId) { }

	[NullableContext(2)]
	private DeviceInfo BuildDeviceInfo() { }

	[AsyncStateMachine(typeof(<CancelOrder>d__82))]
	internal Task<OrderData> CancelOrder(string transactionId) { }

	public virtual void CheckEntitlement(ProductDefinition productDefinition) { }

	private bool CheckEntitlementValidation(ProductDefinition productDefinition) { }

	public virtual void Connect() { }

	[NullableContext(2)]
	private DeviceInfo ConvertDeviceInfoToGeneratedModel(DeviceInfo deviceInfo) { }

	private ICart CreateCartFromOrderData(OrderData orderData, ICartValidator cartValidator) { }

	[NullableContext(2)]
	private Order CreateOrderFromPurchase(OrderData orderData) { }

	private ProductMetadata CreateProductMetadataFromCatalogListing(CatalogListingDto catalogListingDto, CheckoutLocation location) { }

	[AsyncStateMachine(typeof(<FetchOutgoingPurchases>d__31))]
	private void FetchOutgoingPurchases() { }

	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> productDefinitions) { }

	public virtual void FetchPurchases() { }

	[AsyncStateMachine(typeof(<FetchWebshopUrl>d__71))]
	[NullableContext(2)]
	private Task<String> FetchWebshopUrl(string catalogListingId, string impressionId, IReadOnlyList<PaymentProviderToken> externalTokens) { }

	[AsyncStateMachine(typeof(<FinishOrder>d__83))]
	private Task<OrderData> FinishOrder(string transactionId) { }

	public virtual void FinishTransaction(PendingOrder pendingOrder) { }

	private void ForceDeferredOrder(UnresolvedOrder order) { }

	[AsyncStateMachine(typeof(<GetEntitledOrders>d__75))]
	private Task<List`1<OrderData>> GetEntitledOrders() { }

	private static ReadOnlyObservableCollection<Order> GetFetchedOrders() { }

	[AsyncStateMachine(typeof(<GetOrder>d__81))]
	private Task<OrderData> GetOrder(string transactionId) { }

	private Task<OrderData> GetOrInitiateOrder(string catalogListingId, IReadOnlyList<PaymentProviderToken> externalTokens, string paymentProviderName = null) { }

	[AsyncStateMachine(typeof(<GetProducts>d__74))]
	private Task<CatalogListingResult> GetProducts(List<String> productSkus) { }

	[AsyncStateMachine(typeof(<InitiateAndEvictOnFailure>d__78))]
	private Task<OrderData> InitiateAndEvictOnFailure(string catalogListingId, IReadOnlyList<PaymentProviderToken> externalTokens, string paymentProviderName = null) { }

	[AsyncStateMachine(typeof(<InitiateOrder>d__76))]
	protected Task<OrderData> InitiateOrder(string catalogListingId, IReadOnlyList<PaymentProviderToken> externalTokens = null, string paymentProviderName = null) { }

	private bool InvokePollingCallbacks(OrderData orderData, bool finalized) { }

	private bool IsWebshopSupported() { }

	private bool LogErrorAndInvokeDeferredIfFinal(Exception exception, UnresolvedOrder order, bool shouldFinalize) { }

	private void LogVerbose(string message, string className = "PaymentProviderImpl", string callerName = "") { }

	private static IReadOnlyList<WebshopExternalToken> MapWebshopExternalTokens(IReadOnlyList<PaymentProviderToken> tokens) { }

	private static WebshopExternalTokenType MapWebshopExternalTokenType(PaymentProviderToken token) { }

	private static List<ProductDescription> MergeResultsWithProductDefinitions(IReadOnlyCollection<ProductDefinition> productDefinitions, Dictionary<String, ProductMetadata> keyedMetadata) { }

	private void OnFocusChanged(bool hasFocus) { }

	[AsyncStateMachine(typeof(<OpenURL>d__59))]
	private Task OpenURL(string catalogListingId, IReadOnlyList<PaymentProviderToken> externalTokens = null, string paymentProviderName = null) { }

	[AsyncStateMachine(typeof(<PollOrders>d__34))]
	private Task PollOrders() { }

	public virtual void Purchase(ICart cart) { }

	[AsyncStateMachine(typeof(<PurchaseInternal>d__57))]
	private void PurchaseInternal(ICart cart, string paymentProviderName = null) { }

	[AsyncStateMachine(typeof(<RunComplianceCheckAsync>d__43))]
	protected Task<Boolean> RunComplianceCheckAsync(ICart cart) { }

	private void TriggerOrderPollAfterWait() { }

	protected void TriggerPollIfWebViewClosed(CheckoutResult result) { }

	[AsyncStateMachine(typeof(<TryFetchProducts>d__48))]
	private void TryFetchProducts(IReadOnlyCollection<ProductDefinition> productDefinitions) { }

	[AsyncStateMachine(typeof(<TryFetchPurchases>d__51))]
	private void TryFetchPurchases() { }

	[AsyncStateMachine(typeof(<TryFinishTransaction>d__62))]
	private void TryFinishTransaction(PendingOrder pendingOrder) { }

	[AsyncStateMachine(typeof(<TryOpenURL>d__58))]
	private void TryOpenURL(ICart cart, IReadOnlyList<PaymentProviderToken> externalTokens = null, string paymentProviderName = null) { }

	[AsyncStateMachine(typeof(<TryResolveOrder>d__36))]
	private Task<Boolean> TryResolveOrder(UnresolvedOrder order, bool shouldFinalize) { }

	[IteratorStateMachine(typeof(<WaitToPoll>d__33))]
	private IEnumerator WaitToPoll() { }

}
