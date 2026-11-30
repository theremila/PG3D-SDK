namespace UnityEngine.Purchasing.CatalogListings;

[NullableContext(1)]
internal interface ICatalogListingClient
{

	public Task<CatalogListingResult> GetCatalogListings() { }

}
