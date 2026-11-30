namespace PGCompany.PixelPass;

internal sealed class 丒万丝丗丌不丞业丞
{
	public sealed class 丌上丕不丙丁丈丑丆
	{
		[DefaultValue(业与东丞七丛万且丝::None (100))]
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 业与东丞七丛万且丝 GameMode; //Field offset: 0x10
		[JsonProperty("p")]
		internal List<丁丕三丟业丟七专不> PlaceCounts; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丕三丟业丟七专不 MinScore; //Field offset: 0x20

		public 丌上丕不丙丁丈丑丆() { }

	}

	[JsonProperty("r")]
	internal 丁丕三丟业丟七专不 ItemIndex; //Field offset: 0x10
	[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丌上丕不丙丁丈丑丆> MatchesSettings; //Field offset: 0x18

	public 丒万丝丗丌不丞业丞() { }

}
