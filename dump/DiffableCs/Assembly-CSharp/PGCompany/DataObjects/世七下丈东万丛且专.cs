namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::SocialReward (150), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 世七下丈东万丛且专
{
	public class 下丁世世丘东丟业东
	{
		[JsonProperty("v")]
		internal 丁丕三丟业丟七专不 Version; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("el")]
		internal bool IsEnableLobbyButton; //Field offset: 0x19
		[JsonProperty("c")]
		internal int Cooldown; //Field offset: 0x1C
		[JsonProperty("t")]
		internal string Title; //Field offset: 0x20
		[JsonProperty("st")]
		internal string SubTitle; //Field offset: 0x28
		[JsonProperty("s")]
		internal string Subscription; //Field offset: 0x30
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x38

		public 下丁世世丘东丟业东() { }

	}

	public class 丕世丆东七丝丄丌万
	{
		[JsonProperty("s")]
		internal string Social; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("o")]
		internal int Order; //Field offset: 0x1C
		[JsonProperty("r", ItemConverterType = typeof(丒丒丙丘七不东丞丏))]
		internal List<丂七丙丟丛东丄丑丑> Reward; //Field offset: 0x20

		public 丕世丆东七丝丄丌万() { }

	}

	[JsonProperty("c")]
	internal 下丁世世丘东丟业东 CommonSetting; //Field offset: 0x10
	[JsonProperty("s")]
	internal List<丕世丆东七丝丄丌万> SocialSettings; //Field offset: 0x18

	public 世七下丈东万丛且专() { }

}
