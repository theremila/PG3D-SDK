namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePlayStoreExtendedPurchaseService : PurchaseService, IGooglePlayStoreExtendedPurchaseService
{
	[Nullable(0)]
	[NullableContext(2)]
	private class GoogleReceiptPayload
	{
		public string json; //Field offset: 0x10
		public string signature; //Field offset: 0x18

		public GoogleReceiptPayload() { }

	}

	private readonly IGooglePlayChangeSubscriptionUseCase m_GooglePlayChangeSubscriptionUseCase; //Field offset: 0x98
	private readonly IRestoreTransactionsUseCase m_RestoreTransactionsUseCase; //Field offset: 0xA0
	private readonly IPurchaseEventEmitter m_PurchaseEvent; //Field offset: 0xA8

	[Preserve]
	internal GooglePlayStoreExtendedPurchaseService(IGooglePlayChangeSubscriptionUseCase googlePlayChangeSubscriptionUseCase, IRestoreTransactionsUseCase restoreTransactionsUseCase, IFetchPurchasesUseCase fetchPurchasesUseCase, IPurchaseUseCase purchaseUseCase, IConfirmOrderUseCase confirmOrderUseCase, ICheckEntitlementUseCase checkEntitlementUseCase, IStoreWrapper storeWrapper, IAnalyticsClient analyticsClient, IPurchaseEventEmitter purchaseEvent) { }

	private static GooglePurchaseFulfilledPayload BuildGooglePayload(Order order) { }

	protected virtual void Finalize() { }

	public override Nullable<GooglePurchaseState> GetPurchaseState(Order order) { }

	public override bool IsOrderDeferred(Order order) { }

	private void OnFocusChanged(bool hasFocus) { }

	[NullableContext(2)]
	protected virtual void RestoreTransactionsInternal(Action<Boolean, String> callback) { }

	virtual void SendPurchaseFailedEvent(FailedOrder order) { }

	virtual void SendPurchaseFulfilledEvent(ConfirmedOrder order) { }

	virtual void SendPurchaseIntentStartEvent(ICart cart) { }

	virtual void SendPurchasePaidEvent(PendingOrder order) { }

}
