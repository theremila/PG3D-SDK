namespace Progress;

internal class OfferProgress : ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, OfferItem> <>9__12_0; //Field offset: 0x8
		public static Func<String, OfferItem> <>9__12_1; //Field offset: 0x10
		public static Func<String, OfferItem> <>9__12_2; //Field offset: 0x18
		public static Func<String, OfferItem> <>9__13_0; //Field offset: 0x20
		public static Func<String, OfferItem> <>9__13_1; //Field offset: 0x28
		public static Func<String, OfferItem> <>9__13_2; //Field offset: 0x30
		public static Func<OfferItem, String> <>9__14_0; //Field offset: 0x38
		public static Func<OfferItem, String> <>9__14_1; //Field offset: 0x40
		public static Func<OfferItem, String> <>9__14_2; //Field offset: 0x48
		public static Func<OfferItem, String> <>9__16_0; //Field offset: 0x50
		public static Func<OfferItem, String> <>9__16_1; //Field offset: 0x58
		public static Func<OfferItem, String> <>9__16_2; //Field offset: 0x60
		public static Func<OfferItem, OfferItem> <>9__17_0; //Field offset: 0x68
		public static Func<OfferItem, OfferItem> <>9__17_1; //Field offset: 0x70
		public static Func<OfferItem, OfferItem> <>9__17_2; //Field offset: 0x78

		private static <>c() { }

		public <>c() { }

		internal OfferItem 丈丏丗丂丄丆丗业丝(string i) { }

		internal OfferItem 丌丌且丝不不丛丐丂(OfferItem i) { }

		internal string 与丁与专与世丛丄下(OfferItem i) { }

		internal OfferItem 与丏丒万丛三东丘丆(OfferItem i) { }

		internal OfferItem 丐不丕丐丑七丟不丄(string i) { }

		internal OfferItem 丒专丞丄丕丞丏丞下(string i) { }

		internal OfferItem 丕万丁丏业万丐丐丏(string i) { }

		internal string 丘丏丌不万专世七丂(OfferItem i) { }

		internal OfferItem 丘丟丘下丆丅丝丐世(OfferItem i) { }

		internal string 丙丞世丐万丏丛丗且(OfferItem i) { }

		internal OfferItem 丛一丒丆丌丆七丅上(string i) { }

		internal string 丛万丆不丝一万丒世(OfferItem i) { }

		internal string 丛与业丌一丄不丝丆(OfferItem i) { }

		internal string 丝万丂丆丞丏丒与万(OfferItem i) { }

		internal OfferItem 丞下丏丙丏专丈丂丗(string i) { }

	}

	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("fs")]
	internal int FirstShowDate; //Field offset: 0x18
	[JsonProperty("b")]
	internal bool IsBought; //Field offset: 0x1C
	[JsonProperty("bc")]
	internal int BuyCount; //Field offset: 0x20
	internal bool HasBuyCount; //Field offset: 0x24
	[JsonProperty("cp")]
	internal Dictionary<String, Int32> ConditionsProgress; //Field offset: 0x28
	[JsonProperty("bi")]
	internal List<OfferItem> BoughtItems; //Field offset: 0x30
	[JsonProperty("pi")]
	internal List<OfferItem> PreparedItems; //Field offset: 0x38
	[JsonProperty("pp")]
	internal int PreparedItemsForPlayerPayment; //Field offset: 0x40
	[JsonProperty("ii")]
	internal List<OfferItem> IgnoreItems; //Field offset: 0x48

	internal OfferProgress() { }

	internal OfferProgress(Dictionary<String, Object> 上七丝丑丛丟不东丌) { }

	public override object Clone() { }

	internal static Dictionary<String, Object> 一丆丅专一丛与世丌(OfferProgress 下与丟丞丕且丄丏不, OfferProgress 世万一丅丞丑丟丐丂) { }

	internal static OfferProgress 丁丑丁七丝丟丏丟专(Dictionary<String, Object> 万上与丗丏丒且丁丐) { }

	internal void 丏世一丘一丝丄丐世(Dictionary<String, Object> 上七丝丑丛丟不东丌) { }

	internal void 丐丏丕丙且丏下一不(Dictionary<String, Object> 上七丝丑丛丟不东丌) { }

	internal static Dictionary<String, Object> 丛丂且丛且与丏七丄(OfferProgress 万上与丗丏丒且丁丐) { }

}
