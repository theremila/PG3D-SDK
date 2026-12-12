namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Tournaments_2026 (263), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 且丏丑丛丟丏不万丆
{
	public sealed class 丆专丙丛丌三丁丝三
	{
		[JsonProperty("StartingLeagueHardRule")]
		internal bool StartingLeagueHardRule; //Field offset: 0x10

		public 丆专丙丛丌三丁丝三() { }

	}

	public sealed class 丒东下丁万三丙丁丙
	{
		[JsonProperty("CarryOverOverpoints")]
		internal bool CarryOverOverpoints; //Field offset: 0x10

		public 丒东下丁万三丙丁丙() { }

	}

	public sealed class 丝丆丌丐一上丆东七
	{
		[JsonProperty("Id")]
		internal string Id; //Field offset: 0x10
		[JsonProperty("MinValue")]
		internal float MinValue; //Field offset: 0x18
		[JsonProperty("MaxValue")]
		internal Nullable<Single> MaxValue; //Field offset: 0x1C

		public 丝丆丌丐一上丆东七() { }

	}

	public sealed class 丝丈东丂丛且三丝丂
	{
		[JsonProperty("MaxPlayers")]
		internal int MaxPlayers; //Field offset: 0x10
		[JsonProperty("KDExpansionSteps")]
		internal int KDExpansionSteps; //Field offset: 0x14
		[JsonProperty("TimezoneEnabled")]
		internal bool TimezoneEnabled; //Field offset: 0x18

		public 丝丈东丂丛且三丝丂() { }

	}

	[JsonProperty("General")]
	internal 丝丈东丂丛且三丝丂 General; //Field offset: 0x10
	[JsonProperty("Reset")]
	internal 丒东下丁万三丙丁丙 Reset; //Field offset: 0x18
	[JsonProperty("Matching")]
	internal 丆专丙丛丌三丁丝三 Matching; //Field offset: 0x20
	[JsonProperty("KDRanges")]
	internal List<丝丆丌丐一上丆东七> KDRanges; //Field offset: 0x28

	public 且丏丑丛丟丏不万丆() { }

}
