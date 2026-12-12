namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 专与丘丐东丗不丘丄
{
	[JsonProperty("EfficiencyConfig")]
	internal 专一七丏不丆丘丈上 weaponEfficiency; //Field offset: 0x10
	[JsonProperty("GadgetEfficiencyConfig")]
	internal 丂丆丅丏丞下丐丂丒 gadgetEfficiency; //Field offset: 0x18
	[JsonProperty("ArmorEfficiencyConfig")]
	internal 丈丛世丝丙丗丕专丕 armorEfficiency; //Field offset: 0x20
	[JsonProperty("WeaponPrices")]
	internal 不丅东丝丄丕丛东不 weaponBuyPrices; //Field offset: 0x28
	[JsonProperty("WeaponUpgradePrices")]
	internal 不丅东丝丄丕丛东不 weaponUpgradePrices; //Field offset: 0x30
	[JsonProperty("GadgetPrices")]
	internal 不丅东丝丄丕丛东不 gadgetBuyPrices; //Field offset: 0x38
	[JsonProperty("GadgetUpgradePrices")]
	internal 不丅东丝丄丕丛东不 gadgetUpgradePrices; //Field offset: 0x40
	[JsonProperty("ArmorPrices")]
	internal 不丅东丝丄丕丛东不 armorBuyPrices; //Field offset: 0x48
	[JsonProperty("ArmorUpgradePrices")]
	internal 不丅东丝丄丕丛东不 armorUpgradePrices; //Field offset: 0x50
	[JsonProperty("WeaponAbilities")]
	internal Dictionary<String, 丑丛丐与专七东三丐> weaponAbilities; //Field offset: 0x58

	public 专与丘丐东丗不丘丄() { }

}
