namespace Rilisoft.Offers;

internal class 丂丟丂专且丘上丝业
{
	public class 丛丁丟丕业七丄丈东
	{
		[JsonProperty("id")]
		internal int Id; //Field offset: 0x10
		[JsonProperty("p")]
		internal int Price; //Field offset: 0x14
		[JsonProperty("pp")]
		internal int BasePrice; //Field offset: 0x18
		[JsonProperty("s")]
		internal int Sale; //Field offset: 0x1C
		[JsonProperty("c")]
		internal List<上丕丂业丈丐七丆上> Content; //Field offset: 0x20

		public 丛丁丟丕业七丄丈东() { }

	}

	[JsonProperty("v")]
	internal int Version; //Field offset: 0x10
	[JsonProperty("pp")]
	internal int PaymentPeriod; //Field offset: 0x14
	[JsonProperty("lt")]
	internal int LifeTime; //Field offset: 0x18
	[JsonProperty("cd")]
	internal int AutomaticallyShowCooldown; //Field offset: 0x1C
	[JsonProperty("mlcd")]
	internal int MaxPlayerLevelCooldown; //Field offset: 0x20
	[JsonProperty("l")]
	internal List<Int32> AvailableForLevels; //Field offset: 0x28
	[JsonProperty("ich")]
	internal Dictionary<PlayerPaymentType, List`1<Int32>> InappsForCohorts; //Field offset: 0x30
	[JsonProperty("b")]
	internal List<丛丁丟丕业七丄丈东> Bundles; //Field offset: 0x38

	public 丂丟丂专且丘上丝业() { }

}
