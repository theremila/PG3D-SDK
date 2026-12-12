namespace Rilisoft.Offers;

internal class 丌东丒专丗丞一丗七
{
	public class 丁丅且丛丕一丝东丘
	{
		[JsonProperty("ip")]
		internal IntInterval IntervalPurchases; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丘丒七万丁丅下且丆 Price; //Field offset: 0x18
		[JsonProperty("i")]
		internal List<OfferItem> Items; //Field offset: 0x20

		public 丁丅且丛丕一丝东丘() { }

	}

	public class 万丞丐丗丞不丛七丟
	{
		[JsonProperty("l")]
		internal IntInterval IntervalLevels; //Field offset: 0x10
		[JsonProperty("r")]
		internal string Raid; //Field offset: 0x18
		[JsonProperty("c")]
		internal List<丁丅且丛丕一丝东丘> Contents; //Field offset: 0x20

		public 万丞丐丗丞不丛七丟() { }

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
	internal List<万丞丐丗丞不丛七丟> Levels; //Field offset: 0x30

	public 丌东丒专丗丞一丗七() { }

}
