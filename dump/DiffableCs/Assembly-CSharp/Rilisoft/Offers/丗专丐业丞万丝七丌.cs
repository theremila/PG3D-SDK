namespace Rilisoft.Offers;

internal class 丗专丐业丞万丝七丌
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty(PropertyName = "rs", ItemConverterType = typeof(丄上丘丐丙与丟丐丆))]
	internal List<OfferItem> SingleRewards; //Field offset: 0x18
	[JsonProperty(PropertyName = "rp", ItemConverterType = typeof(丄上丘丐丙与丟丐丆))]
	internal List<OfferItem> RepeatableRewards; //Field offset: 0x20
	[JsonProperty("tw")]
	internal int TemporaryWeaponIndex; //Field offset: 0x28

	public 丗专丐业丞万丝七丌() { }

}
