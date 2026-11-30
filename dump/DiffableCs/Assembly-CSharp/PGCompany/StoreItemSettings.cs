namespace PGCompany;

internal class StoreItemSettings
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<丁丕三丟业丟七专不, 丂七丙丟丛东丄丑丑>, Int32> <>9__6_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<丁丕三丟业丟七专不, 丂七丙丟丛东丄丑丑>, 丂七丙丟丛东丄丑丑> <>9__6_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<Int32, 丂七丙丟丛东丄丑丑>, 丁丕三丟业丟七专不> <>9__7_0; //Field offset: 0x18
		public static Func<KeyValuePair`2<Int32, 丂七丙丟丛东丄丑丑>, 丂七丙丟丛东丄丑丑> <>9__7_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal 丂七丙丟丛东丄丑丑 一丌七丁上丒三三丒(KeyValuePair<丁丕三丟业丟七专不, 丂七丙丟丛东丄丑丑> pair) { }

		internal int 丂丆丗丂丟且世专丆(KeyValuePair<丁丕三丟业丟七专不, 丂七丙丟丛东丄丑丑> pair) { }

		internal 丁丕三丟业丟七专不 丅丅丁丛丆丛丌丘三(KeyValuePair<Int32, 丂七丙丟丛东丄丑丑> pair) { }

		internal 丂七丙丟丛东丄丑丑 丑丗万专一丒专丏丕(KeyValuePair<Int32, 丂七丙丟丛东丄丑丑> pair) { }

	}

	[JsonConverter(typeof(与丁丄丕丘上丁业丏))]
	[JsonProperty("ip")]
	internal 丂七丙丟丛东丄丑丑 ItemParams; //Field offset: 0x10
	[JsonProperty("d")]
	internal 丛专丛丐丒丝丛三一 Division; //Field offset: 0x50
	[JsonConverter(typeof(与丁丄丕丘上丁业丏))]
	[JsonProperty("pp")]
	internal 丂七丙丟丛东丄丑丑 PurchasePrice; //Field offset: 0x58
	[JsonProperty("cd")]
	internal int CountDetails; //Field offset: 0x98
	[JsonProperty(PropertyName = "ups", ItemConverterType = typeof(与丁丄丕丘上丁业丏))]
	private Dictionary<丁丕三丟业丟七专不, 丂七丙丟丛东丄丑丑> _upgradePrices; //Field offset: 0xA0

	internal Dictionary<Int32, 丂七丙丟丛东丄丑丑> UpgradePrices
	{
		internal get { } //Length: 467
		internal set { } //Length: 506
	}

	public StoreItemSettings() { }

	internal Dictionary<Int32, 丂七丙丟丛东丄丑丑> get_UpgradePrices() { }

	internal void set_UpgradePrices(Dictionary<Int32, 丂七丙丟丛东丄丑丑> 丞丟丟上七丗不下丐) { }

}
