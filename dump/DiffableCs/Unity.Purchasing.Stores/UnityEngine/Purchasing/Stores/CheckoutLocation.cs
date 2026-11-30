namespace UnityEngine.Purchasing.Stores;

[IsReadOnly]
[Nullable(0)]
[NullableContext(2)]
internal struct CheckoutLocation
{
	public readonly string Locale; //Field offset: 0x0
	public readonly string CountryCode; //Field offset: 0x8
	public readonly string CurrencyCode; //Field offset: 0x10

	public CheckoutLocation(string locale, string countryCode, string currencyCode) { }

}
