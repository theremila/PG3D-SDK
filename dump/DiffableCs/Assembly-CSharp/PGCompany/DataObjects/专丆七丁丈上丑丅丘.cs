namespace PGCompany.DataObjects;

internal sealed class 专丆七丁丈上丑丅丘
{
	public sealed class 丌丙不三业丂丈丒万
	{
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("s")]
		internal 丁丕三丟业丟七专不 SecondAfterStart; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丁丕三丟业丟七专不 PurchasedCount; //Field offset: 0x18

		public 丌丙不三业丂丈丒万() { }

	}

	public sealed class 丟丙丗丒丗万下一丂
	{
		[JsonConverter(typeof(丛丗丗丌丞世丂丘业))]
		[JsonProperty("s")]
		internal 丁丕三丟业丟七专不 SecondAfterStart; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丁丕三丟业丟七专不 PriceCount; //Field offset: 0x18

		public 丟丙丗丒丗万下一丂() { }

	}

	[JsonProperty("i")]
	internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
	[JsonProperty("spr")]
	internal List<丟丙丗丒丗万下一丂> SchedulePrices; //Field offset: 0x18
	[JsonProperty("spu")]
	internal List<丌丙不三业丂丈丒万> SchedulePurchases; //Field offset: 0x20

	public 专丆七丁丈上丑丅丘() { }

}
