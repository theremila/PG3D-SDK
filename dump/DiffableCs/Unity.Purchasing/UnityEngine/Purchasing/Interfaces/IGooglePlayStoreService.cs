namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(1)]
internal interface IGooglePlayStoreService
{

	public void CheckEntitlement(ProductDefinition product, Action<ProductDefinition, EntitlementStatus> onEntitlementChecked) { }

	public void FetchProducts(IReadOnlyCollection<ProductDefinition> products, Action<List`1<ProductDescription>> onProductsReceived, Action<GoogleFetchProductException> onFetchProductsFailed) { }

	public void FetchPurchases(Action<List`1<IGooglePurchase>> onQueryPurchaseSucceed, Action<String> onQueryPurchaseFailed) { }

	public Task FinishTransaction(ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished) { }

	public void Purchase(ProductDefinition product) { }

}
