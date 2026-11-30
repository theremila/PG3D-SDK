namespace UnityEngine.Purchasing.Utilities;

[NullableContext(1)]
internal interface ICatalogListingParser
{

	public List<CatalogListingDto> TryParseCatalogResponse(IReadOnlyCollection<ConfigContentData> contentDataCollection) { }

}
