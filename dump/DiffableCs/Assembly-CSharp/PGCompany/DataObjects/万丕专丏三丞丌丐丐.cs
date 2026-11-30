namespace PGCompany.DataObjects;

internal sealed class 万丕专丏三丞丌丐丐
{
	public sealed class 丝丏且丆丌丙七与七
	{
		[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
		[JsonProperty("i")]
		internal 丂七丙丟丛东丄丑丑 ItemParams; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丗丘丆丅丈丂丂专丑 Category; //Field offset: 0x50
		[JsonProperty(PropertyName = "p", ItemConverterType = typeof(丒丒丙丘七不东丞丏), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂七丙丟丛东丄丑丑> Prices; //Field offset: 0x58
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x60

		public 丝丏且丆丌丙七与七() { }

	}

	[JsonProperty("m")]
	internal 业与东丞七丛万且丝 GameMode; //Field offset: 0x10
	[JsonProperty("id")]
	internal List<丝丏且丆丌丙七与七> ShopItemDatas; //Field offset: 0x18

	public 万丕专丏三丞丌丐丐() { }

}
