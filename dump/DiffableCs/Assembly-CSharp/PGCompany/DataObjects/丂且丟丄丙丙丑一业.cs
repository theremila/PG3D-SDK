namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::PhotonDetectLimits (247), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丂且丟丄丙丙丑一业
{
	public sealed class 丟丙丛七丝丆且丗七
	{
		[JsonProperty("per10s", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Per10Seconds; //Field offset: 0x10
		[JsonProperty("per60s", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Per60Seconds; //Field offset: 0x18
		[JsonProperty("perDay", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> PerDay; //Field offset: 0x20
		[JsonProperty("onLimit", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string OnLimit; //Field offset: 0x28

		public 丟丙丛七丝丆且丗七() { }

	}

	[JsonProperty("markCause", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string MarkCause; //Field offset: 0x10
	[JsonProperty("default")]
	internal 丟丙丛七丝丆且丗七 Default; //Field offset: 0x18
	[JsonProperty("causes")]
	internal Dictionary<String, 丟丙丛七丝丆且丗七> Causes; //Field offset: 0x20

	public 丂且丟丄丙丙丑一业() { }

}
