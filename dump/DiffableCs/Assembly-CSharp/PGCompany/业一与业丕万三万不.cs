namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[一七七丙丕丘丏东下(ConfigId::NoviceDoubleOffers (115), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 业一与业丕万三万不
{
	[JsonObject(MemberSerialization::OptIn (1))]
	public class 一丐上丐万丝七丘丌
	{
		[JsonProperty("id")]
		internal 丑丑丗丂丝丗丕三专 Id; //Field offset: 0x10
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x18
		[JsonProperty("lo")]
		internal 丑丑丗丂丝丗丕三专 LevelOpen; //Field offset: 0x20
		[JsonProperty("lt")]
		internal 丑丑丗丂丝丗丕三专 LifeTime; //Field offset: 0x28
		[JsonProperty("cd")]
		internal 丑丑丗丂丝丗丕三专 CooldownInLobby; //Field offset: 0x30
		[JsonProperty("if")]
		internal List<上丕丂业丈丐七丆上> ItemsFirst; //Field offset: 0x38
		[JsonProperty("pf")]
		internal 丑丑丗丂丝丗丕三专 PriceFirst; //Field offset: 0x40
		[JsonProperty("sf")]
		internal 丑丑丗丂丝丗丕三专 SaleFirst; //Field offset: 0x48
		[JsonProperty("of")]
		internal 丑丑丗丂丝丗丕三专 OldPriceFirst; //Field offset: 0x50
		[JsonProperty("is")]
		internal List<上丕丂业丈丐七丆上> ItemsSecond; //Field offset: 0x58
		[JsonProperty("ps")]
		internal 丑丑丗丂丝丗丕三专 PriceSecond; //Field offset: 0x60
		[JsonProperty("ss")]
		internal 丑丑丗丂丝丗丕三专 SaleSecond; //Field offset: 0x68
		[JsonProperty("os")]
		internal 丑丑丗丂丝丗丕三专 OldPriceSecond; //Field offset: 0x70
		[JsonProperty("nw")]
		internal bool NeedWarning; //Field offset: 0x78
		[JsonProperty("b")]
		internal string Background; //Field offset: 0x80

		public 一丐上丐万丝七丘丌() { }

	}

	[JsonProperty("os")]
	internal List<一丐上丐万丝七丘丌> OfferSettings; //Field offset: 0x10

	public 业一与业丕万三万不() { }

}
