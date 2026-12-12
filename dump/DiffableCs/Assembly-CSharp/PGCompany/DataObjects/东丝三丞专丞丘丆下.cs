namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::FeatureRollout (238), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 东丝三丞专丞丘丆下
{
	public sealed class 丑丌丞丐丞丘丐下七
	{
		[JsonProperty(PropertyName = "n", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x10
		[DefaultValue(False)]
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnabled; //Field offset: 0x18
		[DefaultValue("rollout")]
		[JsonProperty(PropertyName = "st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Stage; //Field offset: 0x20
		[JsonConverter(typeof(且丗丗万丙且丁丗万))]
		[JsonProperty(PropertyName = "pct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal float Percentage; //Field offset: 0x28
		[JsonProperty(PropertyName = "salt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Salt; //Field offset: 0x30
		[JsonProperty(PropertyName = "mv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string MinVersion; //Field offset: 0x38
		[DefaultValue(世专丟东丞下且不丈::All (1))]
		[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 世专丟东丞下且不丈 PlatformType; //Field offset: 0x40
		[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丒三丝丆万与且丄且> Platforms; //Field offset: 0x48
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

		public 丑丌丞丐丞丘丐下七() { }

	}

	internal const float 丝丏东丅丅丘万丛丅; //Field offset: 0x0
	internal const string 七丌丟丒丒且业东丂; //Field offset: 0x0
	internal const string 丘上丛丏丙七丕丏一; //Field offset: 0x0
	internal const string 丝丕东丒上丆丕丛业; //Field offset: 0x0
	[JsonProperty("f")]
	internal List<丑丌丞丐丞丘丐下七> Features; //Field offset: 0x10

	public 东丝三丞专丞丘丆下() { }

}
