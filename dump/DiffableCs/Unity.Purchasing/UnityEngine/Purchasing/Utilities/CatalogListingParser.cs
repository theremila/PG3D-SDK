namespace UnityEngine.Purchasing.Utilities;

internal class CatalogListingParser : ICatalogListingParser
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <TryParseCatalogConfigContent>b__0_0(string s) { }

	}


	public CatalogListingParser() { }

	[NullableContext(1)]
	public override CatalogListingDto TryParseCatalogConfigContent(ConfigContentData contentData) { }

	[NullableContext(1)]
	public override List<CatalogListingDto> TryParseCatalogResponse(IReadOnlyCollection<ConfigContentData> contentDataCollection) { }

}
