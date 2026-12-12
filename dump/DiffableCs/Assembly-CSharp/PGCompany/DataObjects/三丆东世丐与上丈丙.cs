namespace PGCompany.DataObjects;

internal sealed class 三丆东世丐与上丈丙
{
	public sealed class 丗上丑不丐丅丌丟丏
	{
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("s")]
		internal 丑丑丗丂丝丗丕三专 SecondAfterStart; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丑丑丗丂丝丗丕三专 PriceCount; //Field offset: 0x18

		public 丗上丑不丐丅丌丟丏() { }

	}

	public sealed class 业丛丁丞丗一丂丄丐
	{
		[JsonConverter(typeof(一丂丗万丗丅丈丘丈))]
		[JsonProperty("s")]
		internal 丑丑丗丂丝丗丕三专 SecondAfterStart; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丑丑丗丂丝丗丕三专 PurchasedCount; //Field offset: 0x18

		public 业丛丁丞丗一丂丄丐() { }

	}

	[JsonProperty("i")]
	internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
	[JsonProperty("spr")]
	internal List<丗上丑不丐丅丌丟丏> SchedulePrices; //Field offset: 0x18
	[JsonProperty("spu")]
	internal List<业丛丁丞丗一丂丄丐> SchedulePurchases; //Field offset: 0x20

	public 三丆东世丐与上丈丙() { }

}
