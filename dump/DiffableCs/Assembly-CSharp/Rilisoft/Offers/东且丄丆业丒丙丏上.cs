namespace Rilisoft.Offers;

internal class 东且丄丆业丒丙丏上
{
	public class 一丗丝不万上万下丈
	{
		[JsonProperty("ip")]
		internal IntInterval IntervalPurchases; //Field offset: 0x10
		[JsonProperty("p")]
		internal 七丈丂专丐丒丄专东 Price; //Field offset: 0x18
		[JsonProperty("i")]
		internal List<OfferItem> Items; //Field offset: 0x20

		public 一丗丝不万上万下丈() { }

	}

	public class 丘世专丒丅丂丕不下
	{
		[JsonProperty("l")]
		internal IntInterval IntervalLevels; //Field offset: 0x10
		[JsonProperty("r")]
		internal string Raid; //Field offset: 0x18
		[JsonProperty("c")]
		internal List<一丗丝不万上万下丈> Contents; //Field offset: 0x20

		public 丘世专丒丅丂丕不下() { }

	}

	[JsonProperty("d_start")]
	internal DateTime Start; //Field offset: 0x10
	[JsonProperty("d_end")]
	internal DateTime End; //Field offset: 0x18
	[JsonProperty("i_payment_period")]
	internal int CheckPaymentGroupInterval; //Field offset: 0x20
	[JsonProperty("i_season")]
	internal int SeasonId; //Field offset: 0x24
	[JsonProperty("i_level")]
	internal int Level; //Field offset: 0x28
	[JsonProperty("modules")]
	internal List<丘世专丒丅丂丕不下> Levels; //Field offset: 0x30

	public 东且丄丆业丒丙丏上() { }

}
