namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
[一七七丙丕丘丏东下(ConfigId::LootBoxesProviderClan (158), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 上丘三丈丗世丁业丝
{
	public class 一丑一三丘丗丂丂丈
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 LootBoxIndex; //Field offset: 0x10
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x18
		[JsonProperty("d")]
		internal 不专七丛上丆丛丄专 DropChance; //Field offset: 0x1C
		[JsonProperty("c")]
		internal 丑丑丗丂丝丗丕三专 BaseCount; //Field offset: 0x30
		[JsonProperty("w")]
		internal 丑丑丗丂丝丗丕三专 BaseWeight; //Field offset: 0x38
		[JsonProperty("ii")]
		internal List<丑丑丗丂丝丗丕三专> ItemIndexes; //Field offset: 0x40
		[JsonProperty("is")]
		internal List<丛丐丅下丄丌丏丁丕> ItemsSettings; //Field offset: 0x48

		public 一丑一三丘丗丂丂丈() { }

	}

	public class 丛丐丅下丄丌丏丁丕
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 ItemIndex; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丑丑丗丂丝丗丕三专 Count; //Field offset: 0x18
		[JsonProperty("w")]
		internal 丑丑丗丂丝丗丕三专 Weight; //Field offset: 0x20

		public 丛丐丅下丄丌丏丁丕() { }

	}

	public class 东丗丕专丛七丐且丂
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 LootBoxIndex; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丑丑丗丂丝丗丕三专 Points; //Field offset: 0x18

		public 东丗丕专丛七丐且丂() { }

	}

	public class 丟丈丐丗东且万与丑
	{
		[JsonProperty("c")]
		internal 丛丆丑丛丒七且一丄 Category; //Field offset: 0x10
		[JsonProperty("d")]
		internal 与丟专丟丑丘丂上丆 Division; //Field offset: 0x14
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 LootBoxIndex; //Field offset: 0x18
		[JsonProperty("pr")]
		internal List<丑丑丗丂丝丗丕三专> Prices; //Field offset: 0x20
		[JsonProperty("po")]
		internal List<丑丑丗丂丝丗丕三专> Points; //Field offset: 0x28
		[JsonProperty("rs")]
		internal List<一丑一三丘丗丂丂丈> LootBoxRaritySettings; //Field offset: 0x30

		public 丟丈丐丗东且万与丑() { }

	}

	[JsonProperty("s")]
	internal 东丗丕专丛七丐且丂 SuperLootBoxSettings; //Field offset: 0x10
	[JsonProperty("l")]
	internal List<丟丈丐丗东且万与丑> LootBoxMainSettings; //Field offset: 0x18

	public 上丘三丈丗世丁业丝() { }

}
