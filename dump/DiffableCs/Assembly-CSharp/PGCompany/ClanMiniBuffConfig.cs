namespace PGCompany;

internal class ClanMiniBuffConfig
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丁丛丘丑丘丑业丘丂, Int32> <>9__13_0; //Field offset: 0x8
		public static Func<丁丛丘丑丘丑业丘丂, Int32> <>9__13_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int 丄丂丛丂丙丕三丙丛(丁丛丘丑丘丑业丘丂 setting) { }

		internal int 丗丁丂丂丗且丅丒不(丁丛丘丑丘丑业丘丂 pair) { }

	}

	[JsonProperty("cc")]
	internal Dictionary<ItemRarity, 丁丕三丟业丟七专不> ChanceCapture; //Field offset: 0x10
	[JsonProperty("cr")]
	internal Dictionary<ItemRarity, 丁丕三丟业丟七专不> ChanceReCapture; //Field offset: 0x18
	[JsonProperty("cs")]
	private 丁丕三丟业丟七专不 _cooldownSeconds; //Field offset: 0x20
	[JsonProperty("plc")]
	private 丁丕三丟业丟七专不 _promotionClanLootBoxChance; //Field offset: 0x28
	[JsonProperty("plt")]
	private 丁丕三丟业丟七专不 _promotionClanLootBoxTimeUntilEnd; //Field offset: 0x30
	[JsonProperty("mbs")]
	internal List<丁丛丘丑丘丑业丘丂> MiniBuffSettings; //Field offset: 0x38

	internal int CooldownSeconds
	{
		internal get { } //Length: 11
	}

	internal Dictionary<Int32, Int32> MiniBuffsByWeights
	{
		internal get { } //Length: 452
	}

	internal int PromotionClanLootBoxChance
	{
		internal get { } //Length: 11
	}

	internal int PromotionClanLootBoxTimeUntilEnd
	{
		internal get { } //Length: 11
	}

	public ClanMiniBuffConfig() { }

	internal int get_CooldownSeconds() { }

	internal Dictionary<Int32, Int32> get_MiniBuffsByWeights() { }

	internal int get_PromotionClanLootBoxChance() { }

	internal int get_PromotionClanLootBoxTimeUntilEnd() { }

}
