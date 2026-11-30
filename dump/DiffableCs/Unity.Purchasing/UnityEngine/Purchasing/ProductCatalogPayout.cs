namespace UnityEngine.Purchasing;

public class ProductCatalogPayout
{
	internal enum ProductCatalogPayoutType : int
	{
		Other = 0,
		Currency = 1,
		Item = 2,
		Resource = 3,
	}

	[SerializeField]
	private string t; //Field offset: 0x10
	[SerializeField]
	private string st; //Field offset: 0x18
	[SerializeField]
	private string d; //Field offset: 0x20

	public ProductCatalogPayout() { }

}
