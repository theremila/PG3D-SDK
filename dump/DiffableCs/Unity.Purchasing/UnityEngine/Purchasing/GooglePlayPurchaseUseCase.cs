namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePlayPurchaseUseCase : PurchaseUseCase, IGooglePlayChangeSubscriptionUseCase, IGooglePlayChangeSubscriptionCallback, IStorePurchaseCallback
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public string productId; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		[NullableContext(0)]
		internal bool <GetMatchingRequest>b__0(SubscriptionChangeRequest request) { }

	}

	private readonly List<SubscriptionChangeRequest> m_PendingRequests; //Field offset: 0x30
	private IProductCache m_ProductCache; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<DeferredPaymentUntilRenewalDateOrder> OnDeferredPaymentUntilRenewalDate; //Field offset: 0x40

	internal GooglePlayPurchaseUseCase(IGooglePlayStore storeResponsible, IProductCache productCache) { }

	private SubscriptionChangeRequest GetMatchingRequest(string productId) { }

	internal void InvokeOnDeferredPaymentUntilRenewalDate(DeferredPaymentUntilRenewalDateOrder pendingPurchase) { }

	public override void OnSubscriptionChange(string storeSpecificId) { }

	public override void OnSubscriptionChangeDeferredUntilRenewal(string storeSpecificId) { }

	private void OnSubscriptionChangeFailed(FailedOrder order) { }

}
