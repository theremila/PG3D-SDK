namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "order_response_lineItems_inner")]
[Preserve]
internal class OrderResponseLineItemsInner
{
	[CompilerGenerated]
	private readonly string <Sku>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <CatalogListingId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <ProductType>k__BackingField; //Field offset: 0x20

	[DataMember(Name = "catalogListingId", EmitDefaultValue = False)]
	[Preserve]
	public string CatalogListingId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "productType", EmitDefaultValue = False)]
	[Preserve]
	public string ProductType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "sku", EmitDefaultValue = False)]
	[Preserve]
	public string Sku
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public OrderResponseLineItemsInner(string sku = null, string catalogListingId = null, string productType = null) { }

	[CompilerGenerated]
	public string get_CatalogListingId() { }

	[CompilerGenerated]
	public string get_ProductType() { }

	[CompilerGenerated]
	public string get_Sku() { }

}
