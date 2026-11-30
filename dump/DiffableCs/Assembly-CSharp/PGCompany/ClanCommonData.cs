namespace PGCompany;

internal class ClanCommonData
{
	[JsonProperty("p")]
	internal List<世丂丂丁上丅丘与丝> Products; //Field offset: 0x10
	[JsonProperty("tsi")]
	internal Dictionary<ClanStoreTab, List`1<StoreItemSettings>> TabStoreItems; //Field offset: 0x18
	[JsonProperty("o")]
	internal 丗丘与三七万丈下与 Offers; //Field offset: 0x20
	[JsonProperty("cs")]
	internal ClanStoreData ClanStoreData; //Field offset: 0x28
	[JsonProperty("tsp")]
	internal Dictionary<ClanStoreTab, List`1<StorePromotionSettings>> TabStorePromotions; //Field offset: 0x30
	[JsonProperty("rs")]
	internal Dictionary<String, Int32> ClanTimeRestrictions; //Field offset: 0x38

	public ClanCommonData() { }

}
