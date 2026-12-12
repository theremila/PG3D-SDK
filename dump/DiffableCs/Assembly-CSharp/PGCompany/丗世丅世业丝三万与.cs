namespace PGCompany;

[一七七丙丕丘丏东下(ConfigId::LackBuy (137), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丗世丅世业丝三万与
{
	public sealed class 一丗丙丌丕与七丙一
	{
		[JsonProperty("g")]
		internal 丅东丅不丕丅丘万丑 Group; //Field offset: 0x10
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x14
		[JsonProperty("a")]
		internal 丑丑丗丂丝丗丕三专 LackAmount; //Field offset: 0x18
		[JsonProperty("pi")]
		internal 丑丑丗丂丝丗丕三专 PriceItemIndex; //Field offset: 0x20
		[JsonProperty("pv")]
		internal 不专七丛上丆丛丄专 PriceValue; //Field offset: 0x28
		[JsonProperty("pmi")]
		internal 不专七丛上丆丛丄专 PriceModifyMin; //Field offset: 0x3C
		[JsonProperty("pma")]
		internal 不专七丛上丆丛丄专 PriceModifyMax; //Field offset: 0x50

		public 一丗丙丌丕与七丙一() { }

		public virtual string ToString() { }

	}

	public sealed class 业专丒业万与丁上丐
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
		[JsonProperty("g")]
		internal 丅东丅不丕丅丘万丑 Group; //Field offset: 0x18
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x1C
		[JsonProperty("an")]
		internal 丑丑丗丂丝丗丕三专 LackAmountMin; //Field offset: 0x20
		[JsonProperty("ax")]
		internal 丑丑丗丂丝丗丕三专 LackAmountMax; //Field offset: 0x28

		public 业专丒业万与丁上丐() { }

	}

	public sealed class 丝丗东丑丘业世专丂
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
		[JsonProperty("c")]
		internal 不专七丛上丆丛丄专 Chance; //Field offset: 0x18
		[JsonProperty("mc")]
		internal 丑丑丗丂丝丗丕三专 MinCount; //Field offset: 0x2C
		[JsonProperty("g")]
		internal 丅东丅不丕丅丘万丑 Group; //Field offset: 0x34

		public 丝丗东丑丘业世专丂() { }

		public virtual string ToString() { }

	}

	[JsonProperty("go")]
	internal List<业专丒业万与丁上丐> GameOffersSettings; //Field offset: 0x10
	[JsonProperty("pr")]
	internal List<一丗丙丌丕与七丙一> PricesSettings; //Field offset: 0x18
	[JsonProperty("ai")]
	internal List<丝丗东丑丘业世专丂> AllowedItems; //Field offset: 0x20

	public 丗世丅世业丝三万与() { }

}
