namespace PGCompany;

[丑丗丐丈下丂丑丕与(ConfigId::LackBuy (137), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 世丅与东专上丂丝七
{
	public sealed class 丒丐不不东七丒丝丂
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
		[JsonProperty("g")]
		internal 万与丑世丌丕丐丏专 Group; //Field offset: 0x18
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x1C
		[JsonProperty("an")]
		internal 丁丕三丟业丟七专不 LackAmountMin; //Field offset: 0x20
		[JsonProperty("ax")]
		internal 丁丕三丟业丟七专不 LackAmountMax; //Field offset: 0x28

		public 丒丐不不东七丒丝丂() { }

	}

	public sealed class 丗丌且专万一丂丕丞
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
		[JsonProperty("c")]
		internal 与上一专且万丟上丑 Chance; //Field offset: 0x18
		[JsonProperty("mc")]
		internal 丁丕三丟业丟七专不 MinCount; //Field offset: 0x2C
		[JsonProperty("g")]
		internal 万与丑世丌丕丐丏专 Group; //Field offset: 0x34

		public 丗丌且专万一丂丕丞() { }

		public virtual string ToString() { }

	}

	public sealed class 丗业丝七丞丘丒丁丂
	{
		[JsonProperty("g")]
		internal 万与丑世丌丕丐丏专 Group; //Field offset: 0x10
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x14
		[JsonProperty("a")]
		internal 丁丕三丟业丟七专不 LackAmount; //Field offset: 0x18
		[JsonProperty("pi")]
		internal 丁丕三丟业丟七专不 PriceItemIndex; //Field offset: 0x20
		[JsonProperty("pv")]
		internal 与上一专且万丟上丑 PriceValue; //Field offset: 0x28
		[JsonProperty("pmi")]
		internal 与上一专且万丟上丑 PriceModifyMin; //Field offset: 0x3C
		[JsonProperty("pma")]
		internal 与上一专且万丟上丑 PriceModifyMax; //Field offset: 0x50

		public 丗业丝七丞丘丒丁丂() { }

		public virtual string ToString() { }

	}

	[JsonProperty("go")]
	internal List<丒丐不不东七丒丝丂> GameOffersSettings; //Field offset: 0x10
	[JsonProperty("pr")]
	internal List<丗业丝七丞丘丒丁丂> PricesSettings; //Field offset: 0x18
	[JsonProperty("ai")]
	internal List<丗丌且专万一丂丕丞> AllowedItems; //Field offset: 0x20

	public 世丅与东专上丂丝七() { }

}
