namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
public class CartItem
{
	[CompilerGenerated]
	private readonly Product <Product>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <CatalogListingId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Quantity>k__BackingField; //Field offset: 0x20

	public string CatalogListingId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Product Product
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Quantity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CartItem(Product product) { }

	public CartItem(Product product, int quantity) { }

	public CartItem(Product product, string catalogListingId, int quantity = 1) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_CatalogListingId() { }

	[CompilerGenerated]
	public Product get_Product() { }

	[CompilerGenerated]
	public int get_Quantity() { }

	public virtual int GetHashCode() { }

	public static CartItem op_Implicit(Product product) { }

}
