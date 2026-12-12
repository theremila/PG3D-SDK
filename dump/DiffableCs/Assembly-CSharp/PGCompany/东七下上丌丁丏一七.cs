namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[一七七丙丕丘丏东下(ConfigId::ChangeLog (117), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 东七下上丌丁丏一七
{
	[JsonObject(MemberSerialization::OptIn (1))]
	public class 丂丕丙丝丏三丙世且
	{
		[JsonProperty("vb")]
		internal string VersionForBanner; //Field offset: 0x10
		[JsonConverter(typeof(IsoDateTimeConverter))]
		[JsonProperty("ds")]
		internal DateTime DateStart; //Field offset: 0x18
		[JsonConverter(typeof(IsoDateTimeConverter))]
		[JsonProperty("de")]
		internal DateTime DateEnd; //Field offset: 0x20
		[JsonProperty("vr")]
		internal string VersionForReward; //Field offset: 0x28
		[JsonProperty("r")]
		internal List<上丕丂业丈丐七丆上> Rewards; //Field offset: 0x30
		[JsonProperty("mt")]
		internal string MainTexture; //Field offset: 0x38
		[JsonProperty("kt")]
		internal string KeyTitle; //Field offset: 0x40
		[JsonProperty("kb")]
		internal string KeyBody; //Field offset: 0x48
		[JsonProperty("kr")]
		internal string KeyTextReward; //Field offset: 0x50

		public 丂丕丙丝丏三丙世且() { }

	}

	[JsonProperty("as")]
	internal List<丂丕丙丝丏三丙世且> AllSettings; //Field offset: 0x10
	[JsonProperty("ol")]
	internal 丑丑丗丂丝丗丕三专 OpenLevel; //Field offset: 0x18
	[JsonProperty("tl")]
	internal 丑丑丗丂丝丗丕三专 TimeLife; //Field offset: 0x20

	public 东七下上丌丁丏一七() { }

}
