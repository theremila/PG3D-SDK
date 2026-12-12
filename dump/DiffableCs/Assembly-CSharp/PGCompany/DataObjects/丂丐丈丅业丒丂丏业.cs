namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Vip (113), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丂丐丈丅业丒丂丏业
{
	public class 丏丅丅与上三七丝丄
	{
		[JsonProperty("id")]
		internal int Id; //Field offset: 0x10
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x18
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x20
		[JsonProperty("tr")]
		internal 丑丑丗丂丝丗丕三专 TimeRepeat; //Field offset: 0x28
		[JsonProperty("bg")]
		internal string Background; //Field offset: 0x30
		[JsonProperty("s")]
		internal Dictionary<PlayerPaymentType, Int32> Sale; //Field offset: 0x38
		[JsonProperty("p")]
		internal Dictionary<PlayerPaymentType, 上丕丂业丈丐七丆上> Price; //Field offset: 0x40
		[JsonProperty("r")]
		internal Dictionary<PlayerPaymentType, 上丕丂业丈丐七丆上> Reward; //Field offset: 0x48

		public 丏丅丅与上三七丝丄() { }

	}

	public class 丐丞丈万且世业丁与
	{
		[JsonProperty("ut")]
		internal 丑丑丗丂丝丗丕三专 UpdateTime; //Field offset: 0x10
		[JsonProperty("bi")]
		internal 丑丑丗丂丝丗丕三专 ShowVipEndBannerInterval; //Field offset: 0x18
		[JsonProperty("c")]
		internal Dictionary<PlayerPaymentType, IntInterval> Cohorts; //Field offset: 0x20
		[JsonProperty("p")]
		internal List<丏丅丅与上三七丝丄> Promotions; //Field offset: 0x28

		public 丐丞丈万且世业丁与() { }

	}

	[JsonProperty("l")]
	internal int PlayerLevel; //Field offset: 0x10
	[JsonProperty("r")]
	internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x18
	[JsonProperty("p")]
	internal 丐丞丈万且世业丁与 Promotions; //Field offset: 0x20

	public 丂丐丈丅业丒丂丏业() { }

}
