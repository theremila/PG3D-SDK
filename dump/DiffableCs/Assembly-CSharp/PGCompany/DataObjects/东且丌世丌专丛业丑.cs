namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::PhotonDetectLimits (247), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 东且丌世丌专丛业丑
{
	public sealed class 与丛丄丕丅丌丒万丐
	{
		[JsonProperty("per10s", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Per10Seconds; //Field offset: 0x10
		[JsonProperty("per60s", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Per60Seconds; //Field offset: 0x18
		[JsonProperty("perDay", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> PerDay; //Field offset: 0x20
		[JsonProperty("onLimit", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string OnLimit; //Field offset: 0x28

		public 与丛丄丕丅丌丒万丐() { }

	}

	[JsonProperty("markCause", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string MarkCause; //Field offset: 0x10
	[JsonProperty("default")]
	internal 与丛丄丕丅丌丒万丐 Default; //Field offset: 0x18
	[JsonProperty("causes")]
	internal Dictionary<String, 与丛丄丕丅丌丒万丐> Causes; //Field offset: 0x20

	public 东且丌世丌专丛业丑() { }

}
