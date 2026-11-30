namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Refund (156), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丈丟丗丅丂丆丕东上
{
	public class 不丁丅丙丌七与世下
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Item; //Field offset: 0x10
		[JsonProperty("p")]
		internal 与上一专且万丟上丑 GemsPrice; //Field offset: 0x18

		public 不丁丅丙丌七与世下() { }

	}

	public class 丟丕业一丈与丌丘一
	{
		[JsonProperty("rp")]
		internal 丁丕三丟业丟七专不 RefundPeriod; //Field offset: 0x10
		[JsonProperty("ar")]
		internal 丁丕三丟业丟七专不 AggregateRefund; //Field offset: 0x18
		[JsonProperty("rb")]
		internal 丁丕三丟业丟七专不 RefundsForBan; //Field offset: 0x20
		[JsonProperty("dbf")]
		internal 丁丕三丟业丟七专不 DebtForBlockFeature; //Field offset: 0x28
		[JsonProperty("gd")]
		internal 丁丕三丟业丟七专不 GemsForDollar; //Field offset: 0x30

		public 丟丕业一丈与丌丘一() { }

	}

	[JsonProperty("c")]
	internal 丟丕业一丈与丌丘一 CommonSettings; //Field offset: 0x10
	[JsonProperty("cs")]
	internal List<不丁丅丙丌七与世下> ConvertationSettings; //Field offset: 0x18

	public 丈丟丗丅丂丆丕东上() { }

}
