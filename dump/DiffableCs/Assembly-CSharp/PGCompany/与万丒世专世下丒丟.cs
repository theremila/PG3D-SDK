namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[丑丗丐丈下丂丑丕与(ConfigId::ChangeLog (117), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 与万丒世专世下丒丟
{
	[JsonObject(MemberSerialization::OptIn (1))]
	public class 丐丟丝丝一丗丝丗丐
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
		internal List<丂七丙丟丛东丄丑丑> Rewards; //Field offset: 0x30
		[JsonProperty("mt")]
		internal string MainTexture; //Field offset: 0x38
		[JsonProperty("kt")]
		internal string KeyTitle; //Field offset: 0x40
		[JsonProperty("kb")]
		internal string KeyBody; //Field offset: 0x48
		[JsonProperty("kr")]
		internal string KeyTextReward; //Field offset: 0x50

		public 丐丟丝丝一丗丝丗丐() { }

	}

	[JsonProperty("as")]
	internal List<丐丟丝丝一丗丝丗丐> AllSettings; //Field offset: 0x10
	[JsonProperty("ol")]
	internal 丁丕三丟业丟七专不 OpenLevel; //Field offset: 0x18
	[JsonProperty("tl")]
	internal 丁丕三丟业丟七专不 TimeLife; //Field offset: 0x20

	public 与万丒世专世下丒丟() { }

}
