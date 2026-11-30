namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 上三丙丂丅丐且业三
{
	[JsonProperty("EfficiencyConfig")]
	internal 丄丛丈丟丆上专丒七 weaponEfficiency; //Field offset: 0x10
	[JsonProperty("GadgetEfficiencyConfig")]
	internal 七丑丞上上丂丅丈与 gadgetEfficiency; //Field offset: 0x18
	[JsonProperty("ArmorEfficiencyConfig")]
	internal 丞丙与专丏丛与丑丑 armorEfficiency; //Field offset: 0x20
	[JsonProperty("WeaponPrices")]
	internal 一东丌丟丐丒上丘世 weaponBuyPrices; //Field offset: 0x28
	[JsonProperty("WeaponUpgradePrices")]
	internal 一东丌丟丐丒上丘世 weaponUpgradePrices; //Field offset: 0x30
	[JsonProperty("GadgetPrices")]
	internal 一东丌丟丐丒上丘世 gadgetBuyPrices; //Field offset: 0x38
	[JsonProperty("GadgetUpgradePrices")]
	internal 一东丌丟丐丒上丘世 gadgetUpgradePrices; //Field offset: 0x40
	[JsonProperty("ArmorPrices")]
	internal 一东丌丟丐丒上丘世 armorBuyPrices; //Field offset: 0x48
	[JsonProperty("ArmorUpgradePrices")]
	internal 一东丌丟丐丒上丘世 armorUpgradePrices; //Field offset: 0x50
	[JsonProperty("WeaponAbilities")]
	internal Dictionary<String, 不丛丟三丂丞丘不丑> weaponAbilities; //Field offset: 0x58

	public 上三丙丂丅丐且业三() { }

}
