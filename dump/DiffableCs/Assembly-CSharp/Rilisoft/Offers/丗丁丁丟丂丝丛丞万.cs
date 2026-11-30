namespace Rilisoft.Offers;

internal class 丗丁丁丟丂丝丛丞万
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty(PropertyName = "rs", ItemConverterType = typeof(丆丘下不东丝丏丅丂))]
	internal List<OfferItem> SingleRewards; //Field offset: 0x18
	[JsonProperty(PropertyName = "rp", ItemConverterType = typeof(丆丘下不东丝丏丅丂))]
	internal List<OfferItem> RepeatableRewards; //Field offset: 0x20
	[JsonProperty("tw")]
	internal int TemporaryWeaponIndex; //Field offset: 0x28

	public 丗丁丁丟丂丝丛丞万() { }

}
