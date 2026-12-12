namespace Rilisoft.Offers;

internal class AdaptiveOfferItem : IDisposable, 丙东丐与丁且丑丘丛
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OfferItem, String> <>9__41_0; //Field offset: 0x8
		public static Func<String, String, String> <>9__41_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string 七三丙丈不丕业丌东(OfferItem i) { }

		internal string 丌丝丛丘专丈丞丑丕(string f, string s) { }

	}

	public enum 业丆丟且丝丝丏丑一 : int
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
	private 业丆丟且丝丝丏丑一 <Size>k__BackingField; //Field offset: 0x18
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
	internal 业丆丟且丝丝丏丑一 Size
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
	internal 业丆丟且丝丝丏丑一 get_Size() { }

	internal string get_UniqueId() { }

	[CompilerGenerated]
	private void set_Items(List<OfferItem> value) { }

	[CompilerGenerated]
	private void set_Module(AdaptiveModuleType value) { }

	[CompilerGenerated]
	private void set_Parameter(int 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void set_Real(int value) { }

	[CompilerGenerated]
	private static void set_RentedCount(int 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void set_Sale(int value) { }

	[CompilerGenerated]
	private void set_Size(业丆丟且丝丝丏丑一 value) { }

	public virtual string ToString() { }

	public override string 丆丌丝丌丝丒丗专丘() { }

	internal void 丘丟丝七丅丅丗丐丒(OfferItem 万丙且丕丑丛丕下下) { }

	internal static AdaptiveOfferItem 丙万东七丌丅下丞丞(AdaptiveModuleType 下三丄丐丁与业丝丐, int 丒丏丆一丞丛丘丙丐, int 万万丕且丝丝丄丘丅, 业丆丟且丝丝丏丑一 世丞丞一丒不业丁丟, int 丁丘丙丏丙丏万丝世 = 0) { }

	private static string 丛一七丙丝丗丏丆东(AdaptiveOfferItem 丕万丆丂且丒丈三丕) { }

	internal void 丛七东丈专且丟丅丄(string 丁丅七专东上丗丁与) { }

	internal void 丛七东丈专且丟丅丄(OfferItem 万丙且丕丑丛丕下下) { }

	internal void 丛七东丈专且丟丅丄(OfferItemType 丐丄丈业丆七丆不丕, string 三丄丛丛丌丂三丂丏, int 丗丟世下不不丂丄丁) { }

}
