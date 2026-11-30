namespace PGCompany;

[丑丗丐丈下丂丑丕与(ConfigId::DoubleOffers (109), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 与丂丆世丗丛下丄世
{
	public struct 下丁世世丘东丟业东
	{
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x0
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x8
		[JsonProperty("tr")]
		internal 丁丕三丟业丟七专不 TimeRepeat; //Field offset: 0x10
		[JsonProperty("d")]
		internal 丁丕三丟业丟七专不 Duration; //Field offset: 0x18
		[JsonProperty("w")]
		internal 丁丕三丟业丟七专不 NeedWarning; //Field offset: 0x20
		[JsonProperty("brt")]
		internal 丁丕三丟业丟七专不 BannerRepeatTime; //Field offset: 0x28
		[JsonProperty("lo")]
		internal 丁丕三丟业丟七专不 LevelOpen; //Field offset: 0x30

	}

	public class 丌东丙丌丒三且不三
	{
		[JsonProperty("ipf")]
		internal 丁丕三丟业丟七专不 InappPriceFirst; //Field offset: 0x10
		[JsonProperty("sf")]
		internal 丁丕三丟业丟七专不 SaleFirst; //Field offset: 0x18
		[JsonProperty("spf")]
		internal 丁丕三丟业丟七专不 ShowPriceFirst; //Field offset: 0x20
		[JsonProperty("ips")]
		internal 丁丕三丟业丟七专不 InappPriceSecond; //Field offset: 0x28
		[JsonProperty("ss")]
		internal 丁丕三丟业丟七专不 SaleSecond; //Field offset: 0x30
		[JsonProperty("sps")]
		internal 丁丕三丟业丟七专不 ShowPriceSecond; //Field offset: 0x38

		public 丌东丙丌丒三且不三() { }

	}

	public class 与丈东且上与丙不一
	{
		[JsonProperty("itf")]
		internal List<String> ItemsFirst; //Field offset: 0x10
		[JsonProperty("its")]
		internal List<String> ItemsSeconds; //Field offset: 0x18

		public 与丈东且上与丙不一() { }

	}

	[JsonProperty("c")]
	internal 下丁世世丘东丟业东 Common; //Field offset: 0x10
	[JsonProperty("ch")]
	internal Dictionary<PlayerPaymentType, 丌东丙丌丒三且不三> CohortsSettings; //Field offset: 0x48
	[JsonProperty("pc")]
	internal Dictionary<Int32, List`1<与丈东且上与丙不一>> Packs; //Field offset: 0x50
	[JsonProperty("ai")]
	internal Dictionary<Int32, Dictionary`2<String, List`1<丂七丙丟丛东丄丑丑>>> AvailableItems; //Field offset: 0x58

	public 与丂丆世丗丛下丄世() { }

}
