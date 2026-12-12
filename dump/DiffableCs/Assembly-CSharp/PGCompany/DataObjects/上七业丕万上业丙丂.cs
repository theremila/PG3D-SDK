namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::ShadowBan (215), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 上七业丕万上业丙丂
{
	public sealed class 丂丘丌业丛下一丝丁
	{
		[JsonProperty("i")]
		public string Event_ID; //Field offset: 0x10
		[JsonProperty("p")]
		public int Permanent; //Field offset: 0x18
		[JsonProperty("t")]
		public int Temporary; //Field offset: 0x1C

		public 丂丘丌业丛下一丝丁() { }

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
	internal List<丂丘丌业丛下一丝丁> Events; //Field offset: 0x20
	[JsonProperty("ph_e")]
	internal List<丂丘丌业丛下一丝丁> PhotonEvents; //Field offset: 0x28

	public 上七业丕万上业丙丂() { }

}
