namespace CubicId.Sdk.UI;

internal static class MarketingConsentToggles
{

	private static bool IsOn(Toggle toggle, bool shown) { }

	public static ConsentState Read(Toggle news, Toggle partnerAds, Predicate<CubicIdConsentKind> shown) { }

	public static void Reset(Toggle news, Toggle partnerAds, Predicate<CubicIdConsentKind> shown) { }

	private static void Reset(Toggle toggle, bool shown) { }

}
