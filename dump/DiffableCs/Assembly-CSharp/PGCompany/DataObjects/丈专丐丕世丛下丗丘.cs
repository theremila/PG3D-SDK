namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::ReportSystem (208), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丈专丐丕世丛下丗丘
{
	public sealed class 丄丗丘丛且丕东丞丑
	{
		[JsonProperty("t")]
		public string Type; //Field offset: 0x10
		[JsonProperty("h")]
		public string KeyHeader; //Field offset: 0x18
		[JsonProperty("d")]
		public string KeyDescription; //Field offset: 0x20

		public 丄丗丘丛且丕东丞丑() { }

	}

	public sealed class 丑丛上丑丟丂丄丞丙
	{
		[JsonProperty("t")]
		public string Type; //Field offset: 0x10
		[JsonProperty("s")]
		public int Score; //Field offset: 0x18

		public 丑丛上丑丟丂丄丞丙() { }

	}

	[JsonProperty("c")]
	internal List<丑丛上丑丟丂丄丞丙> CheatSettings; //Field offset: 0x10
	[JsonProperty("b")]
	internal List<丑丛上丑丟丂丄丞丙> InappropriateActSettings; //Field offset: 0x18
	[JsonProperty("l")]
	internal List<丄丗丘丛且丕东丞丑> Localizations; //Field offset: 0x20
	[JsonProperty("mrd")]
	internal int MaxReportPerDay; //Field offset: 0x28

	public 丈专丐丕世丛下丗丘() { }

}
