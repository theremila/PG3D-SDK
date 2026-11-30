namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::ShadowBan (215), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丈丌丛一东世丁一丘
{
	public sealed class 专丈下丞丂丗丂且丕
	{
		[JsonProperty("i")]
		public string Event_ID; //Field offset: 0x10
		[JsonProperty("p")]
		public int Permanent; //Field offset: 0x18
		[JsonProperty("t")]
		public int Temporary; //Field offset: 0x1C

		public 专丈下丞丂丗丂且丕() { }

	}

	[JsonProperty("ps")]
	internal int PermanentTotalScore; //Field offset: 0x10
	[JsonProperty("ts")]
	internal int TemporaryTotalScore; //Field offset: 0x14
	[JsonProperty("td")]
	internal int TemporaryBanDuration; //Field offset: 0x18
	[JsonProperty("dfr")]
	internal int DelayFromReset; //Field offset: 0x1C
	[JsonProperty("e")]
	internal List<专丈下丞丂丗丂且丕> Events; //Field offset: 0x20
	[JsonProperty("ph_e")]
	internal List<专丈下丞丂丗丂且丕> PhotonEvents; //Field offset: 0x28

	public 丈丌丛一东世丁一丘() { }

}
