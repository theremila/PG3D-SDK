namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Tournaments_2026 (263), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 专丑丆丘丐丒三东业
{
	public sealed class 丄且丐丙不且三三下
	{
		[JsonProperty("Id")]
		internal string Id; //Field offset: 0x10
		[JsonProperty("MinValue")]
		internal float MinValue; //Field offset: 0x18
		[JsonProperty("MaxValue")]
		internal Nullable<Single> MaxValue; //Field offset: 0x1C

		public 丄且丐丙不且三三下() { }

	}

	public sealed class 不丌丑丟万丙万丐丆
	{
		[JsonProperty("MaxPlayers")]
		internal int MaxPlayers; //Field offset: 0x10
		[JsonProperty("KDExpansionSteps")]
		internal int KDExpansionSteps; //Field offset: 0x14
		[JsonProperty("TimezoneEnabled")]
		internal bool TimezoneEnabled; //Field offset: 0x18

		public 不丌丑丟万丙万丐丆() { }

	}

	public sealed class 与七与专东世丂世专
	{
		[JsonProperty("CarryOverOverpoints")]
		internal bool CarryOverOverpoints; //Field offset: 0x10

		public 与七与专东世丂世专() { }

	}

	public sealed class 丛不丞且丁丌丅丄万
	{
		[JsonProperty("StartingLeagueHardRule")]
		internal bool StartingLeagueHardRule; //Field offset: 0x10

		public 丛不丞且丁丌丅丄万() { }

	}

	[JsonProperty("General")]
	internal 不丌丑丟万丙万丐丆 General; //Field offset: 0x10
	[JsonProperty("Reset")]
	internal 与七与专东世丂世专 Reset; //Field offset: 0x18
	[JsonProperty("Matching")]
	internal 丛不丞且丁丌丅丄万 Matching; //Field offset: 0x20
	[JsonProperty("KDRanges")]
	internal List<丄且丐丙不且三三下> KDRanges; //Field offset: 0x28

	public 专丑丆丘丐丒三东业() { }

}
