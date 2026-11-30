namespace PGCompany;

internal class StorePromotionPurchaseSettings : ICloneable
{
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丌万七不一丟丁丄不 Type; //Field offset: 0x10
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	[Obsolete("use Price field")]
	private 丂七丙丟丛东丄丑丑 _p; //Field offset: 0x18
	[JsonProperty("ps", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
	private List<丂七丙丟丛东丄丑丑> _price; //Field offset: 0x58
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	[Obsolete("use Profit field")]
	internal 丁丕三丟业丟七专不 Sale; //Field offset: 0x60
	[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 与上一专且万丟上丑 Profit; //Field offset: 0x68
	[JsonProperty("ii", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string InAppId; //Field offset: 0x80
	[JsonProperty("wc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丁丕三丟业丟七专不 FriendGift; //Field offset: 0x88
	[JsonProperty("wchn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool FriendGiftHideNick; //Field offset: 0x90

	[JsonIgnore]
	internal List<丂七丙丟丛东丄丑丑> Price
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	public StorePromotionPurchaseSettings() { }

	public override object Clone() { }

	internal List<丂七丙丟丛东丄丑丑> get_Price() { }

	internal void set_Price(List<丂七丙丟丛东丄丑丑> 丞丟丟上七丗不下丐) { }

	internal 丂七丙丟丛东丄丑丑 三丐丈七丅丈丛丟世() { }

}
