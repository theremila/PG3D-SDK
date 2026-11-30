namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class AppleStoreImpl : JsonStore, IAppleStoreCallbacks, IAppleAppReceiptViewer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Object>, String> <>9__82_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Object>, String> <>9__82_1; //Field offset: 0x10
		[Nullable(0)]
		public static Comparison<AppleInAppPurchaseReceipt> <>9__117_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <FindMostRecentReceipt>b__117_1(AppleInAppPurchaseReceipt b, AppleInAppPurchaseReceipt a) { }

		[NullableContext(0)]
		internal string <OnFetchStorePromotionVisibilitySucceeded>b__82_0(KeyValuePair<String, Object> k) { }

		[NullableContext(0)]
		internal string <OnFetchStorePromotionVisibilitySucceeded>b__82_1(KeyValuePair<String, Object> k) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass100_0
	{
		[Nullable(0)]
		public ProductDefinition productDefinition; //Field offset: 0x10

		public <>c__DisplayClass100_0() { }

		[NullableContext(0)]
		internal bool <CheckEntitlement>b__0(Order order) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass114_0
	{
		[Nullable(0)]
		public string subject; //Field offset: 0x10
		[Nullable(0)]
		public string payload; //Field offset: 0x18
		[Nullable(0)]
		public string receipt; //Field offset: 0x20
		[Nullable(0)]
		public string transactionId; //Field offset: 0x28
		[Nullable(0)]
		public string originalTransactionId; //Field offset: 0x30
		public bool isRestored; //Field offset: 0x38

		public <>c__DisplayClass114_0() { }

		internal void <Sk1MessageCallback>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass117_0
	{
		[Nullable(0)]
		public string productId; //Field offset: 0x10

		public <>c__DisplayClass117_0() { }

		[NullableContext(0)]
		internal bool <FindMostRecentReceipt>b__0(AppleInAppPurchaseReceipt r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		[Nullable(0)]
		public INativeAppleStore apple; //Field offset: 0x10

		public <>c__DisplayClass37_0() { }

		internal void <SetNativeStore>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass84_0
	{
		public IntPtr subjectPtr; //Field offset: 0x10
		public IntPtr payloadPtr; //Field offset: 0x18
		public int entitlementStatus; //Field offset: 0x20

		public <>c__DisplayClass84_0() { }

		internal void <MessageCallback>b__0() { }

	}

	[CompilerGenerated]
	private struct <BuildCartForApple>d__110 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Cart> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string storeSpecificId; //Field offset: 0x28
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Product> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateConfirmedOrdersForSK1>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncTaskMethodBuilder<List`1<Order>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public ReadOnlyObservableCollection<Product> products; //Field offset: 0x20
		[Nullable(0)]
		public AppleReceipt appleReceipt; //Field offset: 0x28
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<Order> <orders>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<Product> <>7__wrap2; //Field offset: 0x40
		[Nullable(0)]
		private IEnumerator<CatalogListing> <>7__wrap3; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<ConfirmedOrder> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateOrdersFromFetchedPurchases>d__69 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncTaskMethodBuilder<List`1<Order>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1})]
		public Dictionary<String, Dictionary`2<String, Object>> fetchedPurchases; //Field offset: 0x20
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<Order> <pendingOrders>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private TaskAwaiter<List`1<Order>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FetchProducts>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private TaskAwaiter<List`1<ProductDescription>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GenerateAppleConfirmedOrder>d__109 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<ConfirmedOrder> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string storeSpecificId; //Field offset: 0x28
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x30
		[Nullable(0)]
		public string transactionID; //Field offset: 0x38
		[Nullable(0)]
		public string originalTransactionId; //Field offset: 0x40
		public OwnershipType ownershipType; //Field offset: 0x48
		public Nullable<Guid> appAccountToken; //Field offset: 0x4C
		[Nullable(0)]
		public string signatureJws; //Field offset: 0x60
		[Nullable(0)]
		public IAppleTransactionSubscriptionInfo subscriptionInfo; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Cart> <>u__1; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GenerateAppleDeferredOrder>d__107 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<DeferredOrder> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string storeSpecificId; //Field offset: 0x28
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x30
		[Nullable(0)]
		public string transactionID; //Field offset: 0x38
		[Nullable(0)]
		public string originalTransactionId; //Field offset: 0x40
		public OwnershipType ownershipType; //Field offset: 0x48
		public Nullable<Guid> appAccountToken; //Field offset: 0x4C
		[Nullable(0)]
		public string signatureJws; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Cart> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GenerateApplePendingOrder>d__108 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<PendingOrder> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string storeSpecificId; //Field offset: 0x28
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x30
		[Nullable(0)]
		public string transactionID; //Field offset: 0x38
		[Nullable(0)]
		public string originalTransactionId; //Field offset: 0x40
		public OwnershipType ownershipType; //Field offset: 0x48
		public Nullable<Guid> appAccountToken; //Field offset: 0x4C
		[Nullable(0)]
		public string signatureJws; //Field offset: 0x60
		[Nullable(0)]
		public IAppleTransactionSubscriptionInfo subscriptionInfo; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Cart> <>u__1; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GenerateOrdersFromProducts>d__70 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncTaskMethodBuilder<List`1<Order>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<String, Object> transactions; //Field offset: 0x20
		public bool isPending; //Field offset: 0x28
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<Order> <orders>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<String, Object> <>7__wrap2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<Order> <>7__wrap3; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<PendingOrder> <>u__1; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<ConfirmedOrder> <>u__2; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseDeferred>d__64 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string productDetails; //Field offset: 0x28
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<DeferredOrder> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseDeferredSk1>d__124 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string productId; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<DeferredOrder> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseExpired>d__79 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string purchaseDetailsJson; //Field offset: 0x28
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x30
		[Nullable(0)]
		private string <transactionId>5__2; //Field offset: 0x38
		[Nullable(0)]
		private IAppleTransactionSubscriptionInfo <subscriptionInfo>5__3; //Field offset: 0x40
		[Nullable(0)]
		private string <productId>5__4; //Field offset: 0x48
		[Nullable(0)]
		private string <originalTransactionId>5__5; //Field offset: 0x50
		private OwnershipType <ownershipType>5__6; //Field offset: 0x58
		[Nullable(0)]
		private string <signatureJws>5__7; //Field offset: 0x60
		private Nullable<Guid> <appAccountToken>5__8; //Field offset: 0x68
		[Nullable(0)]
		private PendingOrder <pendingOrder>5__9; //Field offset: 0x80
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<PendingOrder> <>u__1; //Field offset: 0x88
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<ConfirmedOrder> <>u__2; //Field offset: 0x90

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchasesFetched>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string json; //Field offset: 0x28
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private TaskAwaiter<List`1<Order>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchasesFetchedStoreKit1>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private TaskAwaiter<List`1<Order>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseSucceeded>d__102 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string purchaseDetailsJson; //Field offset: 0x30
		[Nullable(0)]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x38
		private TaskAwaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseSucceeded>d__116 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string receipt; //Field offset: 0x28
		[Nullable(0)]
		public string id; //Field offset: 0x30
		public bool isRestored; //Field offset: 0x38
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x40
		[Nullable(0)]
		public string transactionId; //Field offset: 0x48
		[Nullable(0)]
		public string originalTransactionId; //Field offset: 0x50
		private TaskAwaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessLoggedPurchase>d__106 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string id; //Field offset: 0x28
		[Nullable(0)]
		public string transactionId; //Field offset: 0x30
		[Nullable(0)]
		public string originalTransactionId; //Field offset: 0x38
		public OwnershipType ownershipType; //Field offset: 0x40
		public Nullable<Guid> appAccountToken; //Field offset: 0x44
		[Nullable(0)]
		public string signatureJws; //Field offset: 0x58
		[Nullable(0)]
		public IAppleTransactionSubscriptionInfo subscriptionInfo; //Field offset: 0x60
		[Nullable(0)]
		public string requestedProductId; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<ConfirmedOrder> <>u__1; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessNewPurchase>d__105 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string id; //Field offset: 0x28
		[Nullable(0)]
		public string transactionId; //Field offset: 0x30
		[Nullable(0)]
		public string originalTransactionId; //Field offset: 0x38
		public OwnershipType ownershipType; //Field offset: 0x40
		public Nullable<Guid> appAccountToken; //Field offset: 0x44
		[Nullable(0)]
		public string signatureJws; //Field offset: 0x58
		[Nullable(0)]
		public IAppleTransactionSubscriptionInfo subscriptionInfo; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<PendingOrder> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessValidPurchase>d__104 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string requestedProductId; //Field offset: 0x20
		[Nullable(0)]
		public AppleStoreImpl <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public string transactionId; //Field offset: 0x30
		[Nullable(0)]
		public string id; //Field offset: 0x38
		[Nullable(0)]
		public string originalTransactionId; //Field offset: 0x40
		[Nullable(0)]
		public string expirationDate; //Field offset: 0x48
		public OwnershipType ownershipType; //Field offset: 0x50
		public Nullable<Guid> appAccountToken; //Field offset: 0x54
		[Nullable(0)]
		public string signatureJws; //Field offset: 0x68
		[Nullable(0)]
		public IAppleTransactionSubscriptionInfo subscriptionInfo; //Field offset: 0x70
		[Nullable(0)]
		private string <answeredProductId>5__2; //Field offset: 0x78
		private TaskAwaiter <>u__1; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private static IUtil s_Util; //Field offset: 0x0
	[Nullable(2)]
	private static AppleStoreImpl s_Instance; //Field offset: 0x8
	[Nullable(2)]
	private static Action s_QuittingHandler; //Field offset: 0x10
	private static readonly UnityPurchasingCallback s_MessageCallback; //Field offset: 0x18
	private static readonly Sk1UnityPurchasingCallback s_Sk1MessageCallback; //Field offset: 0x20
	[Nullable(2)]
	private Action<Boolean, String> m_RestoreCallback; //Field offset: 0x90
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<String> m_FetchStorePromotionOrderError; //Field offset: 0x98
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Action<List`1<Product>> m_FetchStorePromotionOrderSuccess; //Field offset: 0xA0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<String> m_FetchStorePromotionVisibilityError; //Field offset: 0xA8
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<String, AppleStorePromotionVisibility> m_FetchStorePromotionVisibilitySuccess; //Field offset: 0xB0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<String> m_RefreshAppReceiptSuccessCallback; //Field offset: 0xB8
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<String> m_RefreshAppReceiptErrorCallback; //Field offset: 0xC0
	[Nullable(2)]
	private TaskCompletionSource<Boolean> m_RefreshAppReceiptTask; //Field offset: 0xC8
	private bool m_RefreshAppReceipt; //Field offset: 0xD0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<AppleStorefront> m_FetchStorefrontSuccessCallback; //Field offset: 0xD8
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<String> m_FetchStorefrontErrorCallback; //Field offset: 0xE0
	[Nullable(2)]
	private INativeAppleStore m_Native; //Field offset: 0xE8
	internal readonly IAppleFetchProductsService m_FetchProductsService; //Field offset: 0xF0
	private readonly ITransactionLog m_TransactionLog; //Field offset: 0xF8
	private readonly IStoreLocationContext m_StoreLocationContext; //Field offset: 0x100
	[Nullable(2)]
	private string appReceipt; //Field offset: 0x108
	private bool m_IsTransactionObserverEnabled; //Field offset: 0x110
	private Guid m_AppAccountToken; //Field offset: 0x114
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<Product> OnPromotionalPurchaseIntercepted; //Field offset: 0x128
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Action<PendingOrder, ConfirmedOrder> OnExpiredPurchaseFinished; //Field offset: 0x130
	private readonly HashSet<String> m_ExpiredPurchasesProcessed; //Field offset: 0x138
	private readonly Dictionary<String, Int32> m_InFlightPurchases; //Field offset: 0x140
	private readonly Dictionary<String, HashSet`1<String>> m_DeliveredDuringFlight; //Field offset: 0x148
	private readonly HashSet<String> m_UnconfirmedDeliveries; //Field offset: 0x150
	[CompilerGenerated]
	private bool <simulateAskToBuy>k__BackingField; //Field offset: 0x158

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public override event Action<PendingOrder, ConfirmedOrder> OnExpiredPurchaseFinished
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override bool simulateAskToBuy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static AppleStoreImpl() { }

	protected AppleStoreImpl(ICartValidator cartValidator, IAppleFetchProductsService fetchProductsService, ITransactionLog transactionLog, IUtil util, ILogger logger, ITelemetryDiagnostics telemetryDiagnostics, IStoreLocationContext storeLocationContext) { }

	[CompilerGenerated]
	[DebuggerHidden]
	private void <>n__0(ProductDefinition productDefinition, string transactionId) { }

	[CompilerGenerated]
	internal static bool <IsRestored>g__IsNonSubscriptionRestored|121_1(string transactionId, string originalTransactionId) { }

	[CompilerGenerated]
	internal static bool <IsRestored>g__IsSubscriptionRestored|121_0(AppleInAppPurchaseReceipt productReceipt, Product previousProduct) { }

	[CompilerGenerated]
	public override void add_OnExpiredPurchaseFinished(Action<PendingOrder, ConfirmedOrder> value) { }

	[NullableContext(2)]
	public override string AppReceipt() { }

	private void AutoFetchStorefront() { }

	[AsyncStateMachine(typeof(<BuildCartForApple>d__110))]
	private Task<Cart> BuildCartForApple(string storeSpecificId, string catalogListingId) { }

	public virtual void CheckEntitlement(ProductDefinition productDefinition) { }

	public virtual void Connect() { }

	private bool ConsumeDeliveredDuringFlight(string requestedProductId, string transactionId) { }

	private string ConvertPtrToString(IntPtr subjectPtr) { }

	[AsyncStateMachine(typeof(<CreateConfirmedOrdersForSK1>d__53))]
	private Task<List`1<Order>> CreateConfirmedOrdersForSK1(ReadOnlyObservableCollection<Product> products, AppleReceipt appleReceipt) { }

	[AsyncStateMachine(typeof(<CreateOrdersFromFetchedPurchases>d__69))]
	private Task<List`1<Order>> CreateOrdersFromFetchedPurchases(Dictionary<String, Dictionary`2<String, Object>> fetchedPurchases) { }

	private void EnsureConfirmedOrderIsFinished(ConfirmedOrder confirmedOrder, string requestedProductId) { }

	private void ExtractCurrencyFromProducts(List<ProductDescription> productDescriptions) { }

	[AsyncStateMachine(typeof(<FetchProducts>d__50))]
	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	public virtual void FetchPurchases() { }

	[NullableContext(2)]
	private static AppleInAppPurchaseReceipt FindMostRecentReceipt(AppleReceipt appleReceipt, string productId) { }

	public virtual void FinishTransaction(PendingOrder pendingOrder) { }

	protected virtual void FinishTransaction(ProductDefinition productDefinition, string transactionId) { }

	private static AppleInAppPurchaseReceipt FirstNonCancelledReceipt(AppleInAppPurchaseReceipt[] foundReceipts) { }

	[AsyncStateMachine(typeof(<GenerateAppleConfirmedOrder>d__109))]
	private Task<ConfirmedOrder> GenerateAppleConfirmedOrder(string storeSpecificId, string transactionID, string originalTransactionId, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo, string catalogListingId = null) { }

	[AsyncStateMachine(typeof(<GenerateAppleDeferredOrder>d__107))]
	private Task<DeferredOrder> GenerateAppleDeferredOrder(string storeSpecificId, string transactionID, string originalTransactionId, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, string catalogListingId = null) { }

	[AsyncStateMachine(typeof(<GenerateApplePendingOrder>d__108))]
	private Task<PendingOrder> GenerateApplePendingOrder(string storeSpecificId, string transactionID, string originalTransactionId, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo, string catalogListingId = null) { }

	[AsyncStateMachine(typeof(<GenerateOrdersFromProducts>d__70))]
	private Task<List`1<Order>> GenerateOrdersFromProducts(Dictionary<String, Object> transactions, bool isPending) { }

	[CompilerGenerated]
	public override bool get_simulateAskToBuy() { }

	[NullableContext(2)]
	private static AppleReceipt GetAppleReceiptFromBase64String(string receipt) { }

	[NullableContext(2)]
	public INativeAppleStore GetNativeStore() { }

	[NullableContext(2)]
	private static bool HasInAppPurchaseReceipts(AppleReceipt appleReceipt) { }

	private void InvokeDuplicateTransactionError(ConfirmedOrder confirmedOrder, string requestedProductId) { }

	private void InvokeDuplicateTransactionFailure(ConfirmedOrder confirmedOrder, string details) { }

	private static bool IsPromotional(Dictionary<String, Object> payload) { }

	private bool IsRestored(string productId, AppleInAppPurchaseReceipt productReceipt, string transactionId, string originalTransactionId) { }

	[NullableContext(2)]
	private static bool IsValidPurchaseStateSk1(AppleInAppPurchaseReceipt mostRecentReceipt) { }

	private void MarkDeliveredDuringFlights(string transactionId) { }

	[MonoPInvokeCallback(typeof(UnityPurchasingCallback))]
	private static void MessageCallback(IntPtr subjectPtr, IntPtr payloadPtr, int entitlementStatus) { }

	private void OnAppReceiptRefreshedFailed(string error) { }

	private void OnAppReceiptRetrieved(string receipt) { }

	private void OnCheckEntitlement(string storeSpecificId, int entitlementStatus) { }

	private void OnEntitlementRevoked(string purchaseDetailsJson) { }

	private void OnEntitlementsRevokedSk1(string productIds) { }

	private void OnFetchStorefrontFailed(string error) { }

	private void OnFetchStorefrontSucceeded(string json) { }

	private void OnFetchStorePromotionOrderFailed(string error) { }

	private void OnFetchStorePromotionOrderSucceeded(string productIds) { }

	private void OnFetchStorePromotionVisibilityFailed(string error) { }

	private void OnFetchStorePromotionVisibilitySucceeded(string result) { }

	private void OnFinishTransactionFailed(string transactionId) { }

	private void OnFinishTransactionSucceeded(string transactionId) { }

	private void OnPromotionalPurchaseAttempted(string productId) { }

	[AsyncStateMachine(typeof(<OnPurchaseDeferred>d__64))]
	public virtual void OnPurchaseDeferred(string productDetails) { }

	[AsyncStateMachine(typeof(<OnPurchaseDeferredSk1>d__124))]
	private void OnPurchaseDeferredSk1(string productId) { }

	[AsyncStateMachine(typeof(<OnPurchaseExpired>d__79))]
	private void OnPurchaseExpired(string purchaseDetailsJson) { }

	private void OnPurchaseFailedSk1(string json) { }

	private void OnPurchaseFailedSk2(string json) { }

	[AsyncStateMachine(typeof(<OnPurchasesFetched>d__68))]
	public virtual void OnPurchasesFetched(string json) { }

	[AsyncStateMachine(typeof(<OnPurchasesFetchedStoreKit1>d__52))]
	private void OnPurchasesFetchedStoreKit1() { }

	[AsyncStateMachine(typeof(<OnPurchaseSucceeded>d__102))]
	private void OnPurchaseSucceeded(string purchaseDetailsJson) { }

	[AsyncStateMachine(typeof(<OnPurchaseSucceeded>d__116))]
	private void OnPurchaseSucceeded(string id, string receipt, string transactionId, string originalTransactionId, bool isRestored) { }

	private void OnTransactionObserved(string payload) { }

	private void OnTransactionObserved(string transactionId, string productId, string productJsonRepresentation, double transactionUnixTime, string transactionJsonRepresentation, string signatureJws) { }

	private void OnTransactionsRestoredFail(string error) { }

	private void OnTransactionsRestoredSuccess() { }

	private static OwnershipType OwnershipTypeFromString(string ownershipTypeString) { }

	private double ParseTransactionDate(Dictionary<String, Object> purchaseDetails) { }

	private void ProcessCallbackMessage(IntPtr subjectPtr, IntPtr payloadPtr, int entitlementStatus) { }

	[AsyncStateMachine(typeof(<ProcessLoggedPurchase>d__106))]
	private Task ProcessLoggedPurchase(string id, string transactionId, string originalTransactionId, string expirationDate, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo, string requestedProductId) { }

	private void ProcessMessage(string subject, string payload, string receipt, string transactionId, string originalTransactionId, bool isRestored) { }

	[AsyncStateMachine(typeof(<ProcessNewPurchase>d__105))]
	private Task ProcessNewPurchase(string id, string transactionId, string originalTransactionId, string expirationDate, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[AsyncStateMachine(typeof(<ProcessValidPurchase>d__104))]
	private Task ProcessValidPurchase(string id, string transactionId, string originalTransactionId, string expirationDate, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo, string requestedProductId) { }

	public virtual void Purchase(ICart cart) { }

	private string PurchaseOptions() { }

	private Task<Boolean> RefreshAppReceiptAsync() { }

	[CompilerGenerated]
	public override void remove_OnExpiredPurchaseFinished(Action<PendingOrder, ConfirmedOrder> value) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

	private void ResolveInFlightPurchase(string productId) { }

	private void RevokeEntitlement(string productId) { }

	public void SetNativeStore(INativeAppleStore apple) { }

	public override void SetRefreshAppReceiptCallbacks(Action<String> successCallback, Action<String> errorCallback) { }

	[NullableContext(2)]
	public override void SetRestoreTransactionsCallback(Action<Boolean, String> successCallback) { }

	[MonoPInvokeCallback(typeof(Sk1UnityPurchasingCallback))]
	private static void Sk1MessageCallback(string subject, string payload, string receipt, string transactionId, string originalTransactionId, bool isRestored) { }

	[NullableContext(2)]
	private static Nullable<DateTime> TryGetDateTimeFromSecondsString(string secondsString) { }

	[NullableContext(2)]
	private static AppleStoreProductType TryGetProductTypeForTransaction(string productTypeString) { }

	private static IAppleTransactionSubscriptionInfo TryGetSubscriptionInfoFromPayload(Dictionary<String, Object> purchaseDetails) { }

	private void UpdateAppleProductFields(string id, string originalTransactionId, bool isRestored) { }

}
