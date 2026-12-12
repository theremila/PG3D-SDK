namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::SocialReward (150), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丗丝丁万丏东丐丅丆
{
	public class 七丏丁丒丟丂丏丐七
	{
		[JsonProperty("v")]
		internal 丑丑丗丂丝丗丕三专 Version; //Field offset: 0x10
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

		public 七丏丁丒丟丂丏丐七() { }

	}

	public class 丄下丂丑丟丙丈丝丕
	{
		[JsonProperty("s")]
		internal string Social; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("o")]
		internal int Order; //Field offset: 0x1C
		[JsonProperty("r", ItemConverterType = typeof(丏丝且三与东丆丏万))]
		internal List<上丕丂业丈丐七丆上> Reward; //Field offset: 0x20

		public 丄下丂丑丟丙丈丝丕() { }

	}

	[JsonProperty("c")]
	internal 七丏丁丒丟丂丏丐七 CommonSetting; //Field offset: 0x10
	[JsonProperty("s")]
	internal List<丄下丂丑丟丙丈丝丕> SocialSettings; //Field offset: 0x18

	public 丗丝丁万丏东丐丅丆() { }

}
