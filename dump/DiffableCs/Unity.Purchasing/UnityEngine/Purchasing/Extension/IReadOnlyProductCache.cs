namespace UnityEngine.Purchasing.Extension;

[NullableContext(2)]
public interface IReadOnlyProductCache
{

	public Product Find(string uSku) { }

	public Product FindByCatalogListingId(string catalogListingId) { }

	public Product FindByStoreSpecificId(string storeSpecificId) { }

	[NullableContext(1)]
	public Product FindOrDefault(string uSku) { }

	[NullableContext(1)]
	public ReadOnlyObservableCollection<Product> GetProducts() { }

}
