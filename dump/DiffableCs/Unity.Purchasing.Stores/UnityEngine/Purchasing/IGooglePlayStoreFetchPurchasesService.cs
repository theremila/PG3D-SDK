namespace UnityEngine.Purchasing;

internal interface IGooglePlayStoreFetchPurchasesService
{

	public void FetchPurchases() { }

	public void SetProductCache(IProductCache productCache) { }

	public void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchCallback) { }

}
