namespace UnityEngine.Purchasing;

public class ProductCatalogItem
{
	public string id; //Field offset: 0x10
	[SerializeField]
	private List<StoreID> storeIDs; //Field offset: 0x18
	public LocalizedProductDescription defaultDescription; //Field offset: 0x20
	public Price googlePrice; //Field offset: 0x28
	[SerializeField]
	private List<LocalizedProductDescription> descriptions; //Field offset: 0x30
	[SerializeField]
	private List<ProductCatalogPayout> payouts; //Field offset: 0x38

	public ProductCatalogItem() { }

}
