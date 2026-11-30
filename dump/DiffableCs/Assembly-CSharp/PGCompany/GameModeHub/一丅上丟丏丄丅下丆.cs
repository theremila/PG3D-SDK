namespace PGCompany.GameModeHub;

internal class 一丅上丟丏丄丅下丆
{
	[JsonProperty("id", NullValueHandling = NullValueHandling::Ignore (1))]
	internal 丌丂丙七丗一丙丐丝 Id; //Field offset: 0x10
	[JsonProperty("c", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string Category; //Field offset: 0x18
	[JsonProperty("o", NullValueHandling = NullValueHandling::Ignore (1))]
	internal int Order; //Field offset: 0x20
	[JsonProperty("ii", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string ImageIcon; //Field offset: 0x28
	[JsonProperty("tt", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string TextTitle; //Field offset: 0x30
	[JsonProperty("td", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string TextDescription; //Field offset: 0x38
	[JsonProperty("dt", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<DateTime> DateTime; //Field offset: 0x40
	[JsonProperty("ud", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal DateTime UnlockDate; //Field offset: 0x50
	[DefaultValue(null)]
	[JsonProperty("ubd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string UnlockBannerDescription; //Field offset: 0x58
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnable; //Field offset: 0x60
	[JsonProperty("eld", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnableForLowDevice; //Field offset: 0x61

	public 一丅上丟丏丄丅下丆() { }

}
