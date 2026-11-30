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

		internal string 一丆上万丈丕与丌丂(SkippedItem i) { }

		internal string 丅丝丛丐丙三业丛上(SkippedItem i) { }

		internal SkippedItem 丆且丂丟丝一业世丆(SkippedItem i) { }

		internal string 丑七丕丈丏专丂丁丒(SkippedItem i) { }

		internal string 丙丝丘下上三三丝丌(SkippedItem i) { }

	}

	public class SkippedItem
	{
		private 下专七与丂丝丟丐世 _offerItemId; //Field offset: 0x10
		[JsonProperty("i")]
		internal string ItemId; //Field offset: 0x18
		[JsonProperty("m")]
		internal int Module; //Field offset: 0x20

		internal 下专七与丂丝丟丐世 OfferItemId
		{
			internal get { } //Length: 170
		}

		[Obsolete("this constructor only for serializator", True)]
		internal SkippedItem() { }

		internal SkippedItem(string 丟东不万上不丌丆且, int 世丂丛丂世上丂丂丂) { }

		internal 下专七与丂丝丟丐世 get_OfferItemId() { }

		public virtual string ToString() { }

		internal static SkippedItem 三业丕下丞丕业业丁(string 丛丁且不丏丑七丛丁) { }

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

	internal static Dictionary<String, Object> 一丆丅专一丛与世丌(AdaptiveProgress 下与丟丞丕且丄丏不, AdaptiveProgress 世万一丅丞丑丟丐丂) { }

	internal static Dictionary<String, Object> 丛丂且丛且与丏七丄(AdaptiveProgress 万上与丗丏丒且丁丐) { }

}
