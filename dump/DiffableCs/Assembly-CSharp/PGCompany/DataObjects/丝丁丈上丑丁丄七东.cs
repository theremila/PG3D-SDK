namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Vip (113), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丝丁丈上丑丁丄七东
{
	public class 一丟丏丞且丙丛丙七
	{
		[JsonProperty("id")]
		internal int Id; //Field offset: 0x10
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x18
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x20
		[JsonProperty("tr")]
		internal 丁丕三丟业丟七专不 TimeRepeat; //Field offset: 0x28
		[JsonProperty("bg")]
		internal string Background; //Field offset: 0x30
		[JsonProperty("s")]
		internal Dictionary<PlayerPaymentType, Int32> Sale; //Field offset: 0x38
		[JsonProperty("p")]
		internal Dictionary<PlayerPaymentType, 丂七丙丟丛东丄丑丑> Price; //Field offset: 0x40
		[JsonProperty("r")]
		internal Dictionary<PlayerPaymentType, 丂七丙丟丛东丄丑丑> Reward; //Field offset: 0x48

		public 一丟丏丞且丙丛丙七() { }

	}

	public class 不下丂三丁丂丐三万
	{
		[JsonProperty("ut")]
		internal 丁丕三丟业丟七专不 UpdateTime; //Field offset: 0x10
		[JsonProperty("bi")]
		internal 丁丕三丟业丟七专不 ShowVipEndBannerInterval; //Field offset: 0x18
		[JsonProperty("c")]
		internal Dictionary<PlayerPaymentType, IntInterval> Cohorts; //Field offset: 0x20
		[JsonProperty("p")]
		internal List<一丟丏丞且丙丛丙七> Promotions; //Field offset: 0x28

		public 不下丂三丁丂丐三万() { }

	}

	[JsonProperty("l")]
	internal int PlayerLevel; //Field offset: 0x10
	[JsonProperty("r")]
	internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x18
	[JsonProperty("p")]
	internal 不下丂三丁丂丐三万 Promotions; //Field offset: 0x20

	public 丝丁丈上丑丁丄七东() { }

}
