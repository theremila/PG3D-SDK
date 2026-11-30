namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
public class PaymentProviderProductMetadata : ProductMetadata
{
	[CompilerGenerated]
	private Nullable<Decimal> <localizedWebshopPrice>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <webshopPriceString>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <hasWebshop>k__BackingField; //Field offset: 0x60

	internal bool hasWebshop
	{
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal Nullable<Decimal> localizedWebshopPrice
	{
		[CompilerGenerated]
		internal set { } //Length: 18
	}

	internal string webshopPriceString
	{
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[NullableContext(1)]
	internal PaymentProviderProductMetadata(string priceString, string title, string description, string currencyCode, decimal localizedPrice, Nullable<Decimal> localizedWebshopPrice, string webshopPriceString, bool hasWebshop) { }

	[CompilerGenerated]
	internal void set_hasWebshop(bool value) { }

	[CompilerGenerated]
	internal void set_localizedWebshopPrice(Nullable<Decimal> value) { }

	[CompilerGenerated]
	internal void set_webshopPriceString(string value) { }

}
