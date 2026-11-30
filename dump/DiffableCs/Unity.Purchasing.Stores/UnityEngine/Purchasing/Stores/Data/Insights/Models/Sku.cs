namespace UnityEngine.Purchasing.Stores.Data.Insights.Models;

[Nullable(0)]
[NullableContext(2)]
internal sealed class Sku
{
	[CompilerGenerated]
	[Nullable(1)]
	private string <SkuId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ProductType <ProductType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <LocalizedTitle>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <LocalizedDescription>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <LocalizedPriceString>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<Int64> <PriceMicro>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <IsoCurrencyCode>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private long <Quantity>k__BackingField; //Field offset: 0x50

	public string IsoCurrencyCode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string LocalizedDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string LocalizedPriceString
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string LocalizedTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Int64> PriceMicro
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ProductType ProductType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long Quantity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[Nullable(1)]
	public string SkuId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public Sku() { }

	[CompilerGenerated]
	public string get_IsoCurrencyCode() { }

	[CompilerGenerated]
	public string get_LocalizedDescription() { }

	[CompilerGenerated]
	public string get_LocalizedPriceString() { }

	[CompilerGenerated]
	public string get_LocalizedTitle() { }

	[CompilerGenerated]
	public Nullable<Int64> get_PriceMicro() { }

	[CompilerGenerated]
	public ProductType get_ProductType() { }

	[CompilerGenerated]
	public long get_Quantity() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_SkuId() { }

	[CompilerGenerated]
	public void set_IsoCurrencyCode(string value) { }

	[CompilerGenerated]
	public void set_LocalizedDescription(string value) { }

	[CompilerGenerated]
	public void set_LocalizedPriceString(string value) { }

	[CompilerGenerated]
	public void set_LocalizedTitle(string value) { }

	[CompilerGenerated]
	public void set_PriceMicro(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_ProductType(ProductType value) { }

	[CompilerGenerated]
	public void set_Quantity(long value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_SkuId(string value) { }

}
