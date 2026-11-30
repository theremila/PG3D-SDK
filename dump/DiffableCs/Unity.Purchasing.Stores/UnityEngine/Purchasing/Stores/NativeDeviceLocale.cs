namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(2)]
internal static class NativeDeviceLocale
{
	[NullableContext(0)]
	private sealed class CachedRead
	{
		public readonly DeviceLocale Value; //Field offset: 0x10

		public CachedRead(DeviceLocale value) { }

	}

	private static CachedRead s_Cache; //Field offset: 0x0

	internal static DeviceLocale Compose(string countryCode, string localeTag, string currencyCode) { }

	internal static string CountryFromTag(string tag) { }

	internal static string CurrencyCoherentWithCountry(string currencyCode, string countryCode, string localeTag) { }

	[NullableContext(1)]
	private static int GetLocaleInfoEx(string lpLocaleName, uint lcType, out Char[] lpLCData, int cchData) { }

	[NullableContext(1)]
	private static int GetUserDefaultGeoName(out Char[] geoName, int geoNameCount) { }

	[NullableContext(1)]
	private static int GetUserDefaultLocaleName(out Char[] localeName, int cchLocaleName) { }

	[NullableContext(1)]
	private static bool IsRegion(string subtag) { }

	internal static string NormalizeTag(string identifier) { }

	public static DeviceLocale Read() { }

	private static Nullable<ValueTuple`3<String, String, String>> ReadUncached() { }

	[NullableContext(1)]
	private static string RegionSubtag(string normalizedTag) { }

	[NullableContext(1)]
	private static string StripExtensions(string tag) { }

	internal static string ValidAlpha2(string code) { }

	internal static string ValidCurrency(string code) { }

}
