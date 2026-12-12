namespace Progress;

internal class AdaptiveProgress : ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SkippedItem, String> <>9__12_0; //Field offset: 0x8
		public static Func<SkippedItem, SkippedItem> <>9__13_0; //Field offset: 0x10
		public static Func<SkippedItem, String> <>9__14_0; //Field offset: 0x18
		public static Func<SkippedItem, String> <>9__14_1; //Field offset: 0x20
		public static Func<SkippedItem, String> <>9__14_2; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal string 丅丛丆东东丙与丝丒(SkippedItem i) { }

		internal string 与专万世与一七与丐(SkippedItem i) { }

		internal SkippedItem 与丟东万七丞专万丝(SkippedItem i) { }

		internal string 专丅业且七万下丑丂(SkippedItem i) { }

		internal string 丙业与丝不丗且七丁(SkippedItem i) { }

	}

	public class SkippedItem
	{
		private 丝丁上丝丕万与一丅 _offerItemId; //Field offset: 0x10
		[JsonProperty("i")]
		internal string ItemId; //Field offset: 0x18
		[JsonProperty("m")]
		internal int Module; //Field offset: 0x20

		internal 丝丁上丝丕万与一丅 OfferItemId
		{
			internal get { } //Length: 170
		}

		[Obsolete("this constructor only for serializator", True)]
		internal SkippedItem() { }

		internal SkippedItem(string 丂不七丄世万丁丆世, int 下三丄丐丁与业丝丐) { }

		internal 丝丁上丝丕万与一丅 get_OfferItemId() { }

		public virtual string ToString() { }

		internal static SkippedItem 一丐丛一下丑丝下专(string 丁丅七专东上丗丁与) { }

	}

	[JsonProperty("s")]
	internal int SeasonId; //Field offset: 0x10
	[JsonProperty("ss")]
	internal int SeasonStartAt; //Field offset: 0x14
	[JsonProperty("si")]
	internal List<SkippedItem> SkippedItems; //Field offset: 0x18
	[JsonProperty("wbc")]
	internal List<Int32> Weapons_BoughtCategoryes; //Field offset: 0x20
	[JsonProperty("wlc")]
	internal List<Int32> Weapons_LastViewedCategoryes; //Field offset: 0x28
	[JsonProperty("io")]
	internal List<String> IgnoreOffers; //Field offset: 0x30
	[JsonProperty("pvt")]
	internal int PetsLastViewedOfferType; //Field offset: 0x38
	[JsonProperty("pvp")]
	internal string PreviousViewedPet; //Field offset: 0x40
	[JsonProperty("mr")]
	internal int MaxBuyReal; //Field offset: 0x48
	[JsonProperty("sh")]
	internal Dictionary<String, Int32> OffersShowCounter; //Field offset: 0x50
	[JsonProperty("glv")]
	internal List<String> GadgetsLastViewed; //Field offset: 0x58

	public AdaptiveProgress() { }

	public override object Clone() { }

	internal static Dictionary<String, Object> 丕丕下丛万丏丛丆丕(AdaptiveProgress 且上丈不丕丁丟丗一, AdaptiveProgress 丕下丅丞业丝丐七丁) { }

	internal static Dictionary<String, Object> 丘丆丙丐丈七业不丏(AdaptiveProgress 丘一丅丑丏丗丐万丞) { }

}
