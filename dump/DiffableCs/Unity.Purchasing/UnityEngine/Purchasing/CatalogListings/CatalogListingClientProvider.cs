namespace UnityEngine.Purchasing.CatalogListings;

[Nullable(0)]
[NullableContext(1)]
internal static class CatalogListingClientProvider
{
	[Nullable(2)]
	private static ICatalogListingClient s_Instance; //Field offset: 0x0

	[NullableContext(2)]
	private static string GetCloudEnvironment() { }

	public static ICatalogListingClient Instance() { }

}
