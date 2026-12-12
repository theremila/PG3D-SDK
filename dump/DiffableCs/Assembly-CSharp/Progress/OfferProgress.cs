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

		internal OfferItem 丂丄专七丙丑丙丟不(string i) { }

		internal OfferItem 丂丘丛丌丒专专丒专(string i) { }

		internal string 丅丂下业丛丌丄丒丒(OfferItem i) { }

		internal OfferItem 丈世上下业丒丒不丕(string i) { }

		internal OfferItem 丈世不东专丝丌丒丁(OfferItem i) { }

		internal OfferItem 下丐丏与丏且丕一丏(string i) { }

		internal OfferItem 不丒丑丑丕丐万丒丟(OfferItem i) { }

		internal string 与丗东丞世丄一业丝(OfferItem i) { }

		internal string 丑下一下三丌丄且业(OfferItem i) { }

		internal OfferItem 丕丂业丅丂与丏且与(string i) { }

		internal string 业丅上万丏一丝下丌(OfferItem i) { }

		internal string 业丕丂丈不与一丛七(OfferItem i) { }

		internal OfferItem 丝丒丑三丆丌丙丞丞(string i) { }

		internal string 丝业丞丌一丙丌丞业(OfferItem i) { }

		internal OfferItem 丟世丈丞三丟七与七(OfferItem i) { }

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

	internal OfferProgress(Dictionary<String, Object> 与丒三东丅丐丈东丕) { }

	public override object Clone() { }

	internal static OfferProgress 丆丑丞丄丟丗丏丒东(Dictionary<String, Object> 丘一丅丑丏丗丐万丞) { }

	internal void 下丈丗丞丂丂东丅丆(Dictionary<String, Object> 与丒三东丅丐丈东丕) { }

	internal static Dictionary<String, Object> 丕丕下丛万丏丛丆丕(OfferProgress 且上丈不丕丁丟丗一, OfferProgress 丕下丅丞业丝丐七丁) { }

	internal static Dictionary<String, Object> 丘丆丙丐丈七业不丏(OfferProgress 丘一丅丑丏丗丐万丞) { }

	internal void 丟丞丌丈丗丘七丆不(Dictionary<String, Object> 与丒三东丅丐丈东丕) { }

}
