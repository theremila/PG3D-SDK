namespace UnityEngine.Purchasing.Stores;

[IsReadOnly]
[Nullable(0)]
[NullableContext(2)]
internal struct DeviceLocale
{
	public readonly string CountryCode; //Field offset: 0x0
	public readonly string LocaleTag; //Field offset: 0x8
	public readonly string CurrencyCode; //Field offset: 0x10

	public DeviceLocale(string countryCode, string localeTag, string currencyCode) { }

}
