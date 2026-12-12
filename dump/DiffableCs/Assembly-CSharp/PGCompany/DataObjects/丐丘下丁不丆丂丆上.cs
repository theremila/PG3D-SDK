namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Refund (156), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丐丘下丁不丆丂丆上
{
	public class 丅东一东下丁下丟上
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Item; //Field offset: 0x10
		[JsonProperty("p")]
		internal 不专七丛上丆丛丄专 GemsPrice; //Field offset: 0x18

		public 丅东一东下丁下丟上() { }

	}

	public class 丌丂与丐丝下丗一不
	{
		[JsonProperty("rp")]
		internal 丑丑丗丂丝丗丕三专 RefundPeriod; //Field offset: 0x10
		[JsonProperty("ar")]
		internal 丑丑丗丂丝丗丕三专 AggregateRefund; //Field offset: 0x18
		[JsonProperty("rb")]
		internal 丑丑丗丂丝丗丕三专 RefundsForBan; //Field offset: 0x20
		[JsonProperty("dbf")]
		internal 丑丑丗丂丝丗丕三专 DebtForBlockFeature; //Field offset: 0x28
		[JsonProperty("gd")]
		internal 丑丑丗丂丝丗丕三专 GemsForDollar; //Field offset: 0x30

		public 丌丂与丐丝下丗一不() { }

	}

	[JsonProperty("c")]
	internal 丌丂与丐丝下丗一不 CommonSettings; //Field offset: 0x10
	[JsonProperty("cs")]
	internal List<丅东一东下丁下丟上> ConvertationSettings; //Field offset: 0x18

	public 丐丘下丁不丆丂丆上() { }

}
