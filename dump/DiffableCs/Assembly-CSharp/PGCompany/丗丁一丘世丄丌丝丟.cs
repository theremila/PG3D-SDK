namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[丑丗丐丈下丂丑丕与(ConfigId::NoviceDoubleOffers (115), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丗丁一丘世丄丌丝丟
{
	[JsonObject(MemberSerialization::OptIn (1))]
	public class 丘三丗业丄丛不丑丗
	{
		[JsonProperty("id")]
		internal 丁丕三丟业丟七专不 Id; //Field offset: 0x10
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x18
		[JsonProperty("lo")]
		internal 丁丕三丟业丟七专不 LevelOpen; //Field offset: 0x20
		[JsonProperty("lt")]
		internal 丁丕三丟业丟七专不 LifeTime; //Field offset: 0x28
		[JsonProperty("cd")]
		internal 丁丕三丟业丟七专不 CooldownInLobby; //Field offset: 0x30
		[JsonProperty("if")]
		internal List<丂七丙丟丛东丄丑丑> ItemsFirst; //Field offset: 0x38
		[JsonProperty("pf")]
		internal 丁丕三丟业丟七专不 PriceFirst; //Field offset: 0x40
		[JsonProperty("sf")]
		internal 丁丕三丟业丟七专不 SaleFirst; //Field offset: 0x48
		[JsonProperty("of")]
		internal 丁丕三丟业丟七专不 OldPriceFirst; //Field offset: 0x50
		[JsonProperty("is")]
		internal List<丂七丙丟丛东丄丑丑> ItemsSecond; //Field offset: 0x58
		[JsonProperty("ps")]
		internal 丁丕三丟业丟七专不 PriceSecond; //Field offset: 0x60
		[JsonProperty("ss")]
		internal 丁丕三丟业丟七专不 SaleSecond; //Field offset: 0x68
		[JsonProperty("os")]
		internal 丁丕三丟业丟七专不 OldPriceSecond; //Field offset: 0x70
		[JsonProperty("nw")]
		internal bool NeedWarning; //Field offset: 0x78
		[JsonProperty("b")]
		internal string Background; //Field offset: 0x80

		public 丘三丗业丄丛不丑丗() { }

	}

	[JsonProperty("os")]
	internal List<丘三丗业丄丛不丑丗> OfferSettings; //Field offset: 0x10

	public 丗丁一丘世丄丌丝丟() { }

}
