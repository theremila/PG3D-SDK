namespace PGCompany.HealthMetrics;

[丑丗丐丈下丂丑丕与(ConfigId::HealthMetrics (229), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 世三三丅丌丝万且上
{
	[JsonProperty("t")]
	internal bool MetricsEnabled; //Field offset: 0x10
	[JsonProperty("sc")]
	internal bool SendToCrashlytics; //Field offset: 0x11
	[JsonProperty("s")]
	internal int StartLevel; //Field offset: 0x14
	[JsonProperty("m")]
	internal int MaxLevel; //Field offset: 0x18
	[JsonProperty("p")]
	internal float PercentOfUsersToGetMetrics; //Field offset: 0x1C
	[JsonProperty("c")]
	internal bool CollectAllUsersButSampleSend; //Field offset: 0x20
	[JsonProperty("f")]
	internal bool ForceSendBadMatches; //Field offset: 0x21
	[JsonProperty("bf")]
	internal int BadFpsP95Low; //Field offset: 0x24
	[JsonProperty("bp")]
	internal int BadPingP95; //Field offset: 0x28
	[JsonProperty("bl")]
	internal int BadLongFrames100ms; //Field offset: 0x2C
	[JsonProperty("bd")]
	internal int BadDisconnectEvents; //Field offset: 0x30
	[JsonProperty("salt")]
	internal string SamplingSalt; //Field offset: 0x38
	[JsonProperty("seg")]
	internal Dictionary<String, 下上一丝上不丄七丅> Segments; //Field offset: 0x40
	[JsonProperty("force_bad")]
	internal Nullable<Boolean> ForceBad; //Field offset: 0x48
	[JsonProperty("max_events")]
	internal int MaxEventsPerSession; //Field offset: 0x4C
	[JsonProperty("sc_pm")]
	internal Nullable<Int32> CrashlyticsPermille; //Field offset: 0x50
	[JsonProperty("ms_slow")]
	internal Nullable<Int32> SlowWaitMs; //Field offset: 0x58

	public 世三三丅丌丝万且上() { }

}
