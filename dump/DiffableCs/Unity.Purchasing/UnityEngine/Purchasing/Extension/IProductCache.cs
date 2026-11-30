namespace UnityEngine.Purchasing.Extension;

[NullableContext(1)]
internal interface IProductCache : IReadOnlyProductCache
{

	public Dictionary<String, Product> productsByUSku
	{
		 get { } //Length: 0
	}

	public void Add(Product product) { }

	[NullableContext(2)]
	public Product AddCatalogListing(string uSku, CatalogListing listing) { }

	[NullableContext(2)]
	public CatalogListing FindCatalogListingByStoreSpecificId(string storeSpecificId) { }

	public Task<Product> FindOrResolveAsync(string storeSpecificId) { }

	public Dictionary<String, Product> get_productsByUSku() { }

	[NullableContext(2)]
	public Task<ResolvedUSku> ResolveByStoreSpecificIdAsync(string storeSpecificId) { }

	public void SetReverseLookupService(IStoreOverrideReverseLookupService service) { }

}
