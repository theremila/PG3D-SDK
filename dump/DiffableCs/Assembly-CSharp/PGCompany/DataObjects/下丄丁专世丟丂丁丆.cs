namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::ReportSystem (208), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 下丄丁专世丟丂丁丆
{
	public sealed class 上三丟丕丁与丌丑三
	{
		[JsonProperty("t")]
		public string Type; //Field offset: 0x10
		[JsonProperty("s")]
		public int Score; //Field offset: 0x18

		public 上三丟丕丁与丌丑三() { }

	}

	public sealed class 丛丟丑且世丄丌丏业
	{
		[JsonProperty("t")]
		public string Type; //Field offset: 0x10
		[JsonProperty("h")]
		public string KeyHeader; //Field offset: 0x18
		[JsonProperty("d")]
		public string KeyDescription; //Field offset: 0x20

		public 丛丟丑且世丄丌丏业() { }

	}

	[JsonProperty("c")]
	internal List<上三丟丕丁与丌丑三> CheatSettings; //Field offset: 0x10
	[JsonProperty("b")]
	internal List<上三丟丕丁与丌丑三> InappropriateActSettings; //Field offset: 0x18
	[JsonProperty("l")]
	internal List<丛丟丑且世丄丌丏业> Localizations; //Field offset: 0x20
	[JsonProperty("mrd")]
	internal int MaxReportPerDay; //Field offset: 0x28

	public 下丄丁专世丟丂丁丆() { }

}
