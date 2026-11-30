namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePlayStoreFetchProductsService : IGooglePlayStoreFetchProductsService
{
	private readonly IGooglePlayStoreService m_GooglePlayStoreService; //Field offset: 0x10
	private readonly IStoreLocationContext m_StoreLocationContext; //Field offset: 0x18
	[Nullable(2)]
	private IStoreProductsCallback m_ProductsCallback; //Field offset: 0x20

	[Preserve]
	internal GooglePlayStoreFetchProductsService(IGooglePlayStoreService googlePlayStoreService, IStoreLocationContext storeLocationContext) { }

	private void ExtractCurrencyFromProducts(List<ProductDescription> products) { }

	public override void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	private void OnFetchProductsFailed(GoogleFetchProductException exception) { }

	private void OnProductsFetched(List<ProductDescription> retrievedProducts) { }

	public override void SetProductsCallback(IStoreProductsCallback productsCallback) { }

}
