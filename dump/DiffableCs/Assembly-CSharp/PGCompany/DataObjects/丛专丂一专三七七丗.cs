namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::FeatureRollout (238), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丛专丂一专三七七丗
{
	public sealed class 且上丑丕万丘丌丄一
	{
		[JsonProperty(PropertyName = "n", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x10
		[DefaultValue(False)]
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnabled; //Field offset: 0x18
		[DefaultValue("rollout")]
		[JsonProperty(PropertyName = "st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Stage; //Field offset: 0x20
		[JsonConverter(typeof(丝丆丁东上丆丄丗丆))]
		[JsonProperty(PropertyName = "pct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal float Percentage; //Field offset: 0x28
		[JsonProperty(PropertyName = "salt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Salt; //Field offset: 0x30
		[JsonProperty(PropertyName = "mv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string MinVersion; //Field offset: 0x38
		[DefaultValue(上丏万丕丅丘丈七丞::All (1))]
		[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 上丏万丕丅丘丈七丞 PlatformType; //Field offset: 0x40
		[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丟且丂三丘丑下丂> Platforms; //Field offset: 0x48
		[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> AvailableCountries; //Field offset: 0x50
		[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> UnavailableCountries; //Field offset: 0x58
		[JsonProperty(PropertyName = "minl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int MinLevel; //Field offset: 0x60
		[JsonProperty(PropertyName = "maxl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int MaxLevel; //Field offset: 0x64
		[JsonProperty(PropertyName = "wl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> Whitelist; //Field offset: 0x68

		public 且上丑丕万丘丌丄一() { }

	}

	internal const float 丌丟下丒且且丑与丄; //Field offset: 0x0
	internal const string 且上上丒丗上丐丞世; //Field offset: 0x0
	internal const string 丄且丘丈丏丐丐丑丁; //Field offset: 0x0
	internal const string 世丟丅三丁且丟丂上; //Field offset: 0x0
	[JsonProperty("f")]
	internal List<且上丑丕万丘丌丄一> Features; //Field offset: 0x10

	public 丛专丂一专三七七丗() { }

}
