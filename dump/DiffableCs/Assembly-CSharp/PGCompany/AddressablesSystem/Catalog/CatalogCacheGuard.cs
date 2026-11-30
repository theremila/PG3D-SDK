namespace PGCompany.AddressablesSystem.Catalog;

internal static class CatalogCacheGuard
{

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetOnPlayerBuildChange() { }

}
