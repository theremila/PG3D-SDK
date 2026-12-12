namespace PGCompany;

[一七七丙丕丘丏东下(ConfigId::DoubleOffers (109), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丄丌丝三且不上不丒
{
	public struct 七丏丁丒丟丂丏丐七
	{
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x0
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x8
		[JsonProperty("tr")]
		internal 丑丑丗丂丝丗丕三专 TimeRepeat; //Field offset: 0x10
		[JsonProperty("d")]
		internal 丑丑丗丂丝丗丕三专 Duration; //Field offset: 0x18
		[JsonProperty("w")]
		internal 丑丑丗丂丝丗丕三专 NeedWarning; //Field offset: 0x20
		[JsonProperty("brt")]
		internal 丑丑丗丂丝丗丕三专 BannerRepeatTime; //Field offset: 0x28
		[JsonProperty("lo")]
		internal 丑丑丗丂丝丗丕三专 LevelOpen; //Field offset: 0x30

	}

	public class 不东丂丝丈丟丙丁丒
	{
		[JsonProperty("itf")]
		internal List<String> ItemsFirst; //Field offset: 0x10
		[JsonProperty("its")]
		internal List<String> ItemsSeconds; //Field offset: 0x18

		public 不东丂丝丈丟丙丁丒() { }

	}

	public class 业丐丈不三丘世丆丁
	{
		[JsonProperty("ipf")]
		internal 丑丑丗丂丝丗丕三专 InappPriceFirst; //Field offset: 0x10
		[JsonProperty("sf")]
		internal 丑丑丗丂丝丗丕三专 SaleFirst; //Field offset: 0x18
		[JsonProperty("spf")]
		internal 丑丑丗丂丝丗丕三专 ShowPriceFirst; //Field offset: 0x20
		[JsonProperty("ips")]
		internal 丑丑丗丂丝丗丕三专 InappPriceSecond; //Field offset: 0x28
		[JsonProperty("ss")]
		internal 丑丑丗丂丝丗丕三专 SaleSecond; //Field offset: 0x30
		[JsonProperty("sps")]
		internal 丑丑丗丂丝丗丕三专 ShowPriceSecond; //Field offset: 0x38

		public 业丐丈不三丘世丆丁() { }

	}

	[JsonProperty("c")]
	internal 七丏丁丒丟丂丏丐七 Common; //Field offset: 0x10
	[JsonProperty("ch")]
	internal Dictionary<PlayerPaymentType, 业丐丈不三丘世丆丁> CohortsSettings; //Field offset: 0x48
	[JsonProperty("pc")]
	internal Dictionary<Int32, List`1<不东丂丝丈丟丙丁丒>> Packs; //Field offset: 0x50
	[JsonProperty("ai")]
	internal Dictionary<Int32, Dictionary`2<String, List`1<上丕丂业丈丐七丆上>>> AvailableItems; //Field offset: 0x58

	public 丄丌丝三且不上不丒() { }

}
