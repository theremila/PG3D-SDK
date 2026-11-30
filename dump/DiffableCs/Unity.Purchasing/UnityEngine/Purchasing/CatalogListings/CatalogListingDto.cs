namespace UnityEngine.Purchasing.CatalogListings;

[DataContract]
[Nullable(0)]
[NullableContext(1)]
[Preserve]
internal class CatalogListingDto
{
	[CompilerGenerated]
	private string <USku>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private CatalogProductType <Type>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<ProductDetailDto> <ProductDetails>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<PricingDto> <Pricing>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private string <ImageUrl>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private List<StoreIdOverrideDto> <StoreIdOverrides>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private string <CatalogListingId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <HasWebshop>k__BackingField; //Field offset: 0x48

	[Nullable(2)]
	public string CatalogListingId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public bool HasWebshop
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[DataMember(Name = "imageUrl")]
	[Nullable(2)]
	[Preserve]
	public string ImageUrl
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	[DataMember(Name = "pricing")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Preserve]
	public List<PricingDto> Pricing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[DataMember(Name = "productDetails")]
	[Preserve]
	public List<ProductDetailDto> ProductDetails
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[DataMember(Name = "storeIdOverrides")]
	[Preserve]
	public List<StoreIdOverrideDto> StoreIdOverrides
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[DataMember(Name = "type")]
	[Preserve]
	public CatalogProductType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[DataMember(Name = "uSKU", IsRequired = True)]
	[Preserve]
	public string USku
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CatalogListingDto() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_CatalogListingId() { }

	[CompilerGenerated]
	public bool get_HasWebshop() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_ImageUrl() { }

	[CompilerGenerated]
	public List<PricingDto> get_Pricing() { }

	[CompilerGenerated]
	public List<ProductDetailDto> get_ProductDetails() { }

	[CompilerGenerated]
	public List<StoreIdOverrideDto> get_StoreIdOverrides() { }

	[CompilerGenerated]
	public CatalogProductType get_Type() { }

	[CompilerGenerated]
	public string get_USku() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_CatalogListingId(string value) { }

	[CompilerGenerated]
	public void set_HasWebshop(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_ImageUrl(string value) { }

	[CompilerGenerated]
	public void set_Pricing(List<PricingDto> value) { }

	[CompilerGenerated]
	public void set_ProductDetails(List<ProductDetailDto> value) { }

	[CompilerGenerated]
	public void set_StoreIdOverrides(List<StoreIdOverrideDto> value) { }

	[CompilerGenerated]
	public void set_Type(CatalogProductType value) { }

	[CompilerGenerated]
	public void set_USku(string value) { }

}
