namespace PGCompany.DataObjects;

internal sealed class 丆不丗三丐丂与丛且
{
	public sealed class 丞丙东专不且专东丛
	{
		[JsonConverter(typeof(丏丝且三与东丆丏万))]
		[JsonProperty("i")]
		internal 上丕丂业丈丐七丆上 ItemParams; //Field offset: 0x10
		[JsonProperty("c")]
		internal 一不丁丄不三一与不 Category; //Field offset: 0x50
		[JsonProperty(PropertyName = "p", ItemConverterType = typeof(丏丝且三与东丆丏万), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<上丕丂业丈丐七丆上> Prices; //Field offset: 0x58
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x60

		public 丞丙东专不且专东丛() { }

	}

	[JsonProperty("m")]
	internal 与丁东一丛丕不丄丞 GameMode; //Field offset: 0x10
	[JsonProperty("id")]
	internal List<丞丙东专不且专东丛> ShopItemDatas; //Field offset: 0x18

	public 丆不丗三丐丂与丛且() { }

}
