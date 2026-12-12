namespace PGCompany;

internal class StoreItemSettings
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<丑丑丗丂丝丗丕三专, 上丕丂业丈丐七丆上>, Int32> <>9__6_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<丑丑丗丂丝丗丕三专, 上丕丂业丈丐七丆上>, 上丕丂业丈丐七丆上> <>9__6_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<Int32, 上丕丂业丈丐七丆上>, 丑丑丗丂丝丗丕三专> <>9__7_0; //Field offset: 0x18
		public static Func<KeyValuePair`2<Int32, 上丕丂业丈丐七丆上>, 上丕丂业丈丐七丆上> <>9__7_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int 一丄不丘丂丆一万与(KeyValuePair<丑丑丗丂丝丗丕三专, 上丕丂业丈丐七丆上> pair) { }

		internal 丑丑丗丂丝丗丕三专 万丈万丑丝业不下丐(KeyValuePair<Int32, 上丕丂业丈丐七丆上> pair) { }

		internal 上丕丂业丈丐七丆上 丌丙万丟丗丘丒丌与(KeyValuePair<丑丑丗丂丝丗丕三专, 上丕丂业丈丐七丆上> pair) { }

		internal 上丕丂业丈丐七丆上 丛丝丕与丐丛丅丝七(KeyValuePair<Int32, 上丕丂业丈丐七丆上> pair) { }

	}

	[JsonConverter(typeof(丑丗与且丞丄丌业丞))]
	[JsonProperty("ip")]
	internal 上丕丂业丈丐七丆上 ItemParams; //Field offset: 0x10
	[JsonProperty("d")]
	internal 与丟专丟丑丘丂上丆 Division; //Field offset: 0x50
	[JsonConverter(typeof(丑丗与且丞丄丌业丞))]
	[JsonProperty("pp")]
	internal 上丕丂业丈丐七丆上 PurchasePrice; //Field offset: 0x58
	[JsonProperty("cd")]
	internal int CountDetails; //Field offset: 0x98
	[JsonProperty(PropertyName = "ups", ItemConverterType = typeof(丑丗与且丞丄丌业丞))]
	private Dictionary<丑丑丗丂丝丗丕三专, 上丕丂业丈丐七丆上> _upgradePrices; //Field offset: 0xA0

	internal Dictionary<Int32, 上丕丂业丈丐七丆上> UpgradePrices
	{
		internal get { } //Length: 467
		internal set { } //Length: 506
	}

	public StoreItemSettings() { }

	internal Dictionary<Int32, 上丕丂业丈丐七丆上> get_UpgradePrices() { }

	internal void set_UpgradePrices(Dictionary<Int32, 上丕丂业丈丐七丆上> 丞丟丙丅下万丒丙七) { }

}
