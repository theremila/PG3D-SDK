namespace PGCompany;

internal class ClanStoreBuffsConfig
{
	[JsonProperty("b")]
	internal List<BuffData> Buffs; //Field offset: 0x10
	[JsonProperty("bs")]
	internal List<ClanStoreBuffSetting> ClanStoreBuffSettings; //Field offset: 0x18
	[JsonProperty("mbc")]
	internal ClanMiniBuffConfig ClanMiniBuffConfig; //Field offset: 0x20

	public ClanStoreBuffsConfig() { }

}
