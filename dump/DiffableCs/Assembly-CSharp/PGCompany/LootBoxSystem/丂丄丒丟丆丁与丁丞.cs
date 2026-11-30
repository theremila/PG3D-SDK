namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
[丑丗丐丈下丂丑丕与(ConfigId::LootBoxesProviderClan (158), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丂丄丒丟丆丁与丁丞
{
	public class 丆丈丈丆丙三丒业专
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 LootBoxIndex; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丁丕三丟业丟七专不 Points; //Field offset: 0x18

		public 丆丈丈丆丙三丒业专() { }

	}

	public class 丐东丞丑业专丗七丟
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 LootBoxIndex; //Field offset: 0x10
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x18
		[JsonProperty("d")]
		internal 与上一专且万丟上丑 DropChance; //Field offset: 0x1C
		[JsonProperty("c")]
		internal 丁丕三丟业丟七专不 BaseCount; //Field offset: 0x30
		[JsonProperty("w")]
		internal 丁丕三丟业丟七专不 BaseWeight; //Field offset: 0x38
		[JsonProperty("ii")]
		internal List<丁丕三丟业丟七专不> ItemIndexes; //Field offset: 0x40
		[JsonProperty("is")]
		internal List<丗丙丗专丌丐下丟丌> ItemsSettings; //Field offset: 0x48

		public 丐东丞丑业专丗七丟() { }

	}

	public class 丗丙丗专丌丐下丟丌
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 ItemIndex; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丁丕三丟业丟七专不 Count; //Field offset: 0x18
		[JsonProperty("w")]
		internal 丁丕三丟业丟七专不 Weight; //Field offset: 0x20

		public 丗丙丗专丌丐下丟丌() { }

	}

	public class 丝丄东一世一丞丂丗
	{
		[JsonProperty("c")]
		internal 丁东丗丅丛丂丕丛丆 Category; //Field offset: 0x10
		[JsonProperty("d")]
		internal 丛专丛丐丒丝丛三一 Division; //Field offset: 0x14
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 LootBoxIndex; //Field offset: 0x18
		[JsonProperty("pr")]
		internal List<丁丕三丟业丟七专不> Prices; //Field offset: 0x20
		[JsonProperty("po")]
		internal List<丁丕三丟业丟七专不> Points; //Field offset: 0x28
		[JsonProperty("rs")]
		internal List<丐东丞丑业专丗七丟> LootBoxRaritySettings; //Field offset: 0x30

		public 丝丄东一世一丞丂丗() { }

	}

	[JsonProperty("s")]
	internal 丆丈丈丆丙三丒业专 SuperLootBoxSettings; //Field offset: 0x10
	[JsonProperty("l")]
	internal List<丝丄东一世一丞丂丗> LootBoxMainSettings; //Field offset: 0x18

	public 丂丄丒丟丆丁与丁丞() { }

}
