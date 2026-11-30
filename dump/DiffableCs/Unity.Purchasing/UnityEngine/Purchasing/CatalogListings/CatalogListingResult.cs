namespace UnityEngine.Purchasing.CatalogListings;

internal class CatalogListingResult
{
	[Nullable(1)]
	public List<CatalogListingDto> Results; //Field offset: 0x10
	public bool CompletedSuccessfully; //Field offset: 0x18
	[Nullable(2)]
	public string LastFailedAfter; //Field offset: 0x20

	public CatalogListingResult() { }

}
