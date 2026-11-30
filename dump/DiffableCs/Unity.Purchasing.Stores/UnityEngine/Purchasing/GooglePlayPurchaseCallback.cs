namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePlayPurchaseCallback : IGooglePurchaseCallback
{
	[CompilerGenerated]
	private struct <NotifyDeferredPurchase>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePlayPurchaseCallback <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IGooglePurchase purchase; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Order> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPurchaseSuccessful>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GooglePlayPurchaseCallback <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IGooglePurchase purchase; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private TaskAwaiter<Order> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private IProductCache m_ProductCache; //Field offset: 0x10
	[Nullable(2)]
	private IStorePurchaseCallback m_PurchaseCallback; //Field offset: 0x18
	[Nullable(2)]
	private IStorePurchaseFetchCallback m_PurchaseFetchCallback; //Field offset: 0x20
	[Nullable(2)]
	private IGooglePlayChangeSubscriptionCallback m_ChangeSubscriptionCallback; //Field offset: 0x28
	private readonly IGooglePurchaseConverter m_GooglePurchaseConverter; //Field offset: 0x30
	private readonly IUtil m_Util; //Field offset: 0x38

	[Preserve]
	internal GooglePlayPurchaseCallback(IGooglePurchaseConverter googlePurchaseConverter, IUtil util) { }

	[NullableContext(2)]
	public override void NotifyDeferredProrationUpgradeDowngradeSubscription(string sku) { }

	[AsyncStateMachine(typeof(<NotifyDeferredPurchase>d__14))]
	public override Task NotifyDeferredPurchase(IGooglePurchase purchase) { }

	[NullableContext(2)]
	public override void NotifyUpgradeDowngradeSubscription(string sku) { }

	private void OnOrderPurchaseSuccessful(Order order) { }

	public override void OnPurchaseFailed(PurchaseFailureDescription purchaseFailureDescription) { }

	[AsyncStateMachine(typeof(<OnPurchaseSuccessful>d__11))]
	public override Task OnPurchaseSuccessful(IGooglePurchase purchase) { }

	public override void SetChangeSubscriptionCallback(IGooglePlayChangeSubscriptionCallback changeSubscriptionCallback) { }

	public override void SetProductCache(IProductCache productCache) { }

	public override void SetPurchaseCallback(IStorePurchaseCallback purchaseCallback) { }

	public override void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchCallback) { }

}
