namespace UnityEngine.Purchasing.Stores.Data.Insights;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PurchaseEventEmitter : IPurchaseEventEmitter
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public UnityWebRequest request; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal void <ForwardGateway>b__0(AsyncOperation _) { }

	}

	[CompilerGenerated]
	private struct <SendPurchaseFailedEvent>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchaseEventEmitter <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public FailedOrder order; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<PlayerIdentity> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendPurchaseFulfilledEvent>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchaseEventEmitter <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IPurchaseFulfilledPayload payload; //Field offset: 0x30
		[Nullable(0)]
		public ConfirmedOrder order; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<PlayerIdentity> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendPurchaseIntentStartEvent>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchaseEventEmitter <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public ICart cart; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<PlayerIdentity> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendPurchasePaidEvent>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchaseEventEmitter <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IPurchaseFulfilledPayload payload; //Field offset: 0x30
		[Nullable(0)]
		public PendingOrder order; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<PlayerIdentity> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IPlayerData m_PlayerData; //Field offset: 0x10
	private readonly ICoreRegistryHelper m_CoreRegistry; //Field offset: 0x18
	private readonly string m_StoreName; //Field offset: 0x20

	[Preserve]
	public PurchaseEventEmitter(IPlayerData playerData, ICoreRegistryHelper coreRegistry, IStoreWrapper storeWrapper) { }

	private IAPSDKEvent BuildEnvelope(CartItem cartItem, string transactionId, PlayerIdentity pps, IEventVariant variant) { }

	[NullableContext(2)]
	private static OrderData BuildOrder(CartItem cartItem, string transactionId) { }

	[NullableContext(2)]
	internal static DeviceInfo BuildSdkDeviceInfo(RuntimePlatform platform) { }

	private static Sku BuildSku(CartItem cartItem) { }

	private static Store DeriveStore(string storeName) { }

	internal static void Forward(IAPSDKEvent iaps) { }

	private static void ForwardGateway(Byte[] body) { }

	[NullableContext(2)]
	internal static string GetInstallMode(RuntimePlatform platform) { }

	[NullableContext(2)]
	internal static DeviceInfo MapDeviceInfo(DeviceInfo sdk) { }

	private static FailureReason MapFailureReason(PurchaseFailureReason v) { }

	internal static PlayerIdentity MapIdentity(PlayerIdentity pps, ICoreRegistryHelper coreRegistry) { }

	private PlayerIdentity MapIdentity(PlayerIdentity pps) { }

	[NullableContext(2)]
	internal static string MapInstallMode(ApplicationInstallMode mode) { }

	private static OwnershipType MapOwnership(OwnershipType v) { }

	[NullableContext(2)]
	private static IStorePayload MapPayload(IPurchaseFulfilledPayload payload) { }

	private static ProductType MapProductType(ProductType v) { }

	[NullableContext(2)]
	internal static ConsentState ParseConsent(string s) { }

	[AsyncStateMachine(typeof(<SendPurchaseFailedEvent>d__7))]
	public override void SendPurchaseFailedEvent(FailedOrder order) { }

	[AsyncStateMachine(typeof(<SendPurchaseFulfilledEvent>d__8))]
	public override void SendPurchaseFulfilledEvent(ConfirmedOrder order, IPurchaseFulfilledPayload payload) { }

	[AsyncStateMachine(typeof(<SendPurchaseIntentStartEvent>d__4))]
	public override void SendPurchaseIntentStartEvent(ICart cart) { }

	[AsyncStateMachine(typeof(<SendPurchasePaidEvent>d__6))]
	public override void SendPurchasePaidEvent(PendingOrder order, IPurchaseFulfilledPayload payload) { }

}
