namespace UnityEngine.Purchasing.Stores;

internal static class IsoCountryCodeConverter
{
	[Nullable(1)]
	private static readonly Dictionary<String, String> s_Alpha3ToAlpha2; //Field offset: 0x0

	private static IsoCountryCodeConverter() { }

	[NullableContext(2)]
	internal static string ToAlpha2(string alpha3) { }

}
