namespace PGCompany;

internal class StorePromotionPurchaseSettings : ICloneable
{
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 下丘丛丝且丆丐下三 Type; //Field offset: 0x10
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	[Obsolete("use Price field")]
	private 上丕丂业丈丐七丆上 _p; //Field offset: 0x18
	[JsonProperty("ps", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丏丝且三与东丆丏万))]
	private List<上丕丂业丈丐七丆上> _price; //Field offset: 0x58
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	[Obsolete("use Profit field")]
	internal 丑丑丗丂丝丗丕三专 Sale; //Field offset: 0x60
	[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 不专七丛上丆丛丄专 Profit; //Field offset: 0x68
	[JsonProperty("ii", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string InAppId; //Field offset: 0x80
	[JsonProperty("wc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丑丑丗丂丝丗丕三专 FriendGift; //Field offset: 0x88
	[JsonProperty("wchn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool FriendGiftHideNick; //Field offset: 0x90

	[JsonIgnore]
	internal List<上丕丂业丈丐七丆上> Price
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	public StorePromotionPurchaseSettings() { }

	public override object Clone() { }

	internal List<上丕丂业丈丐七丆上> get_Price() { }

	internal void set_Price(List<上丕丂业丈丐七丆上> 丞丟丙丅下万丒丙七) { }

	internal 上丕丂业丈丐七丆上 丛丏丈东丏丞丕且丞() { }

}
