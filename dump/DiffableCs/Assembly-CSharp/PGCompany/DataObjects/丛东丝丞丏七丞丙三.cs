namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::SteamAchievements (207), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丛东丝丞丏七丞丙三
{
	public sealed class 丒东丘丁丁东丁七丁
	{
		[JsonProperty("i")]
		internal 丁丕三丟业丟七专不 Index; //Field offset: 0x10
		[DefaultValue(True)]
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x20
		[JsonProperty("s")]
		internal string Stat; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30

		public 丒东丘丁丁东丁七丁() { }

	}

	[JsonProperty("ts")]
	internal List<丒东丘丁丁东丁七丁> TaskSettings; //Field offset: 0x10

	public 丛东丝丞丏七丞丙三() { }

}
