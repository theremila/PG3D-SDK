//Type is in global namespace

internal sealed class ClanTankEquipInfo
{
	[JsonProperty("p")]
	internal int placeId; //Field offset: 0x10
	[JsonProperty("i")]
	internal string itemSettingsId; //Field offset: 0x18
	[JsonProperty("sl")]
	internal int ServerLevel; //Field offset: 0x20

	internal ClanTankEquipInfo() { }

	internal ClanTankEquipInfo(int 丛世丝三丐丗业丂丒, string 丁丏世丑丑丁业丑丘) { }

}
