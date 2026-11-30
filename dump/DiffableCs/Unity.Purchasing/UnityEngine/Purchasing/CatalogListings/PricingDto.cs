namespace UnityEngine.Purchasing.CatalogListings;

[DataContract]
[Nullable(0)]
[NullableContext(2)]
[Preserve]
internal class PricingDto
{
	[CompilerGenerated]
	private string <CurrencyCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <Amount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<Int64> <WebshopPrice>k__BackingField; //Field offset: 0x20

	[DataMember(Name = "amount")]
	[Preserve]
	public long Amount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[DataMember(Name = "currencyCode")]
	[Preserve]
	public string CurrencyCode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[DataMember(Name = "webshopPrice")]
	[Preserve]
	public Nullable<Int64> WebshopPrice
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PricingDto() { }

	[CompilerGenerated]
	public long get_Amount() { }

	[CompilerGenerated]
	public string get_CurrencyCode() { }

	[CompilerGenerated]
	public Nullable<Int64> get_WebshopPrice() { }

	[CompilerGenerated]
	public void set_Amount(long value) { }

	[CompilerGenerated]
	public void set_CurrencyCode(string value) { }

	[CompilerGenerated]
	public void set_WebshopPrice(Nullable<Int64> value) { }

}
