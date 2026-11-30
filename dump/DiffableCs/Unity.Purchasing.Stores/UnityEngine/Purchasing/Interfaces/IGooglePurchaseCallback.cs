namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(1)]
internal interface IGooglePurchaseCallback
{

	[NullableContext(2)]
	public void NotifyDeferredProrationUpgradeDowngradeSubscription(string sku) { }

	public Task NotifyDeferredPurchase(IGooglePurchase purchase) { }

	[NullableContext(2)]
	public void NotifyUpgradeDowngradeSubscription(string sku) { }

	public void OnPurchaseFailed(PurchaseFailureDescription purchaseFailureDescription) { }

	public Task OnPurchaseSuccessful(IGooglePurchase purchase) { }

	public void SetChangeSubscriptionCallback(IGooglePlayChangeSubscriptionCallback changeSubscriptionCallback) { }

	public void SetPurchaseCallback(IStorePurchaseCallback purchaseCallback) { }

	public void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchCallback) { }

}
