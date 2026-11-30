namespace PGCompany.DataObjects;

internal sealed class 丅东世业专上丐丗丒
{
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Section; //Field offset: 0x10
	[JsonProperty("tlk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TitleLocKey; //Field offset: 0x18
	[JsonProperty("sn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Season; //Field offset: 0x20
	[DefaultValue("layout")]
	[JsonProperty("vv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ViewVariant; //Field offset: 0x28
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> Providers; //Field offset: 0x30
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string NavigationTag; //Field offset: 0x38
	[JsonIgnore]
	private 且丏丕上丗丝下三丞 丟东七上丁与且丆万; //Field offset: 0x40
	[JsonProperty("sh", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> ShopsInConfig; //Field offset: 0x48
	[JsonIgnore]
	private List<String> 且东丂丂丞世世丕丛; //Field offset: 0x50
	[JsonProperty("et", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnableTimer; //Field offset: 0x58

	[JsonIgnore]
	internal List<String> 且丗下丏丆不与丐且
	{
		internal get { } //Length: 237
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal 且丏丕上丗丝下三丞 东丗丒不且下七丌三
	{
		internal get { } //Length: 235
		internal set { } //Length: 13
	}

	public 丅东世业专上丐丗丒() { }

	internal List<String> 七丙丌丑丏丙万丈丘() { }

	internal 且丏丕上丗丝下三丞 丅丄丅丈丘专丙丙丙() { }

	internal void 丌丂且丌且下丒专丑(List<String> 丞丟丟上七丗不下丐) { }

	internal void 与丙丝丈三丟业世丛(且丏丕上丗丝下三丞 丞丟丟上七丗不下丐) { }

}
