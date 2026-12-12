namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::SteamAchievements (207), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丐丏丕一丅上丟丟丈
{
	public sealed class 丆丛丏且且一丅东与
	{
		[JsonProperty("i")]
		internal 丑丑丗丂丝丗丕三专 Index; //Field offset: 0x10
		[DefaultValue(True)]
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x20
		[JsonProperty("s")]
		internal string Stat; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30

		public 丆丛丏且且一丅东与() { }

	}

	[JsonProperty("ts")]
	internal List<丆丛丏且且一丅东与> TaskSettings; //Field offset: 0x10

	public 丐丏丕一丅上丟丟丈() { }

}
