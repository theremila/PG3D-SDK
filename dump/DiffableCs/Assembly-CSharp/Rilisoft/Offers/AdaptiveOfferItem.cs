namespace Rilisoft.Offers;

internal class AdaptiveOfferItem : IDisposable, 不丈丁丒丏下丘东丕
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OfferItem, String> <>9__41_0; //Field offset: 0x8
		public static Func<String, String, String> <>9__41_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string 一丁丝与不与丛丆丐(string f, string s) { }

		internal string 丈丈一丒丑与丆七上(OfferItem i) { }

	}

	public enum 丄下丒丈丝业丁丕丁 : int
	{
		None = 0,
		Min = 1,
		Avg = 2,
		Max = 3,
	}

	[CompilerGenerated]
	private static int <RentedCount>k__BackingField; //Field offset: 0x0
	private static List<AdaptiveOfferItem> _pool; //Field offset: 0x8
	[CompilerGenerated]
	private AdaptiveModuleType <Module>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Real>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private 丄下丒丈丝业丁丕丁 <Size>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Sale>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private List<OfferItem> <Items>k__BackingField; //Field offset: 0x20
	private string _uniqueId; //Field offset: 0x28
	[CompilerGenerated]
	private int <Parameter>k__BackingField; //Field offset: 0x30

	[JsonProperty("items")]
	internal List<OfferItem> Items
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("module")]
	internal AdaptiveModuleType Module
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal int Parameter
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[JsonProperty("real")]
	internal int Real
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal static int RentedCount
	{
		[CompilerGenerated]
		internal get { } //Length: 77
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[JsonProperty("sale")]
	internal int Sale
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("size")]
	internal 丄下丒丈丝业丁丕丁 Size
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[JsonIgnore]
	internal string UniqueId
	{
		internal get { } //Length: 154
	}

	private static AdaptiveOfferItem() { }

	private AdaptiveOfferItem() { }

	public override void Dispose() { }

	[CompilerGenerated]
	internal List<OfferItem> get_Items() { }

	[CompilerGenerated]
	internal AdaptiveModuleType get_Module() { }

	[CompilerGenerated]
	internal int get_Parameter() { }

	[CompilerGenerated]
	internal int get_Real() { }

	[CompilerGenerated]
	internal static int get_RentedCount() { }

	[CompilerGenerated]
	internal int get_Sale() { }

	[CompilerGenerated]
	internal 丄下丒丈丝业丁丕丁 get_Size() { }

	internal string get_UniqueId() { }

	[CompilerGenerated]
	private void set_Items(List<OfferItem> value) { }

	[CompilerGenerated]
	private void set_Module(AdaptiveModuleType value) { }

	[CompilerGenerated]
	private void set_Parameter(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void set_Real(int value) { }

	[CompilerGenerated]
	private static void set_RentedCount(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void set_Sale(int value) { }

	[CompilerGenerated]
	private void set_Size(丄下丒丈丝业丁丕丁 value) { }

	public virtual string ToString() { }

	public override string 一东丗三且丁业且丏() { }

	internal void 丈七丛丟丏丛不丙丘(OfferItem 世丅丐丆丘业丂丒丂) { }

	internal void 与丘丟东丐丞丆丁丟(string 丛丁且不丏丑七丛丁) { }

	internal void 与丘丟东丐丞丆丁丟(OfferItem 世丅丐丆丘业丂丒丂) { }

	internal void 与丘丟东丐丞丆丁丟(OfferItemType 专万丁丌且丌万丟丘, string 丟丝万丏丟丑丈丗业, int 且丌丑丟丟一世不丙) { }

	internal static AdaptiveOfferItem 丗丛丏一三丒丙丞丄(AdaptiveModuleType 世丂丛丂世上丂丂丂, int 丗下丁三丐万丅下丈, int 三丟丗丄丘且丟丐专, 丄下丒丈丝业丁丕丁 丅丐万下丙丂丁丆业, int 业丕丆且丞与万上丈 = 0) { }

	private static string 丞下丁业一丈丄一三(AdaptiveOfferItem 丅世东下丈丁丌与丄) { }

}
