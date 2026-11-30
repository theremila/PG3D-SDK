namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class PaymentProvidersExtendedPurchaseService : PurchaseService
{
	private IPaymentProviderCallbacks m_PaymentProviderCallbacks; //Field offset: 0x98
	private readonly IPurchaseEventEmitter m_PurchaseEvent; //Field offset: 0xA0

	[Preserve]
	internal PaymentProvidersExtendedPurchaseService(IFetchPurchasesUseCase fetchPurchasesUseCase, IPurchaseUseCase purchaseUseCase, IConfirmOrderUseCase confirmOrderUseCase, ICheckEntitlementUseCase checkEntitlementUseCase, IStoreWrapper storeWrapper, IAnalyticsClient analyticsClient, IPaymentProviderCallbacks paymentProviderCallbacks, IPurchaseEventEmitter purchaseEvent) { }

	[NullableContext(2)]
	protected virtual void RestoreTransactionsInternal(Action<Boolean, String> callback) { }

	virtual void SendPurchaseIntentStartEvent(ICart cart) { }

}
