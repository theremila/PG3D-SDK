namespace PGCompany;

internal class ClanCommonData
{
	[JsonProperty("p")]
	internal List<且一丕万世丄丘下专> Products; //Field offset: 0x10
	[JsonProperty("tsi")]
	internal Dictionary<ClanStoreTab, List`1<StoreItemSettings>> TabStoreItems; //Field offset: 0x18
	[JsonProperty("o")]
	internal 七业丙东不与丞上丏 Offers; //Field offset: 0x20
	[JsonProperty("cs")]
	internal ClanStoreData ClanStoreData; //Field offset: 0x28
	[JsonProperty("tsp")]
	internal Dictionary<ClanStoreTab, List`1<StorePromotionSettings>> TabStorePromotions; //Field offset: 0x30
	[JsonProperty("rs")]
	internal Dictionary<String, Int32> ClanTimeRestrictions; //Field offset: 0x38

	public ClanCommonData() { }

}
