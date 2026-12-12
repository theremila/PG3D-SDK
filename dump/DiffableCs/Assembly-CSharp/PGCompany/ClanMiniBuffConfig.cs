namespace PGCompany;

internal class ClanMiniBuffConfig
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<且不丈万丝世上丏丁, Int32> <>9__13_0; //Field offset: 0x8
		public static Func<且不丈万丝世上丏丁, Int32> <>9__13_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int 丈上东丌丁丌与业专(且不丈万丝世上丏丁 pair) { }

		internal int 丑下与东与丘与丝且(且不丈万丝世上丏丁 setting) { }

	}

	[JsonProperty("cc")]
	internal Dictionary<ItemRarity, 丑丑丗丂丝丗丕三专> ChanceCapture; //Field offset: 0x10
	[JsonProperty("cr")]
	internal Dictionary<ItemRarity, 丑丑丗丂丝丗丕三专> ChanceReCapture; //Field offset: 0x18
	[JsonProperty("cs")]
	private 丑丑丗丂丝丗丕三专 _cooldownSeconds; //Field offset: 0x20
	[JsonProperty("plc")]
	private 丑丑丗丂丝丗丕三专 _promotionClanLootBoxChance; //Field offset: 0x28
	[JsonProperty("plt")]
	private 丑丑丗丂丝丗丕三专 _promotionClanLootBoxTimeUntilEnd; //Field offset: 0x30
	[JsonProperty("mbs")]
	internal List<且不丈万丝世上丏丁> MiniBuffSettings; //Field offset: 0x38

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
