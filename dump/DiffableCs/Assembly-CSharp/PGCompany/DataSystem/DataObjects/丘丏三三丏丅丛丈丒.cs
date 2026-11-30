namespace PGCompany.DataSystem.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::NewbiesTutorialFtue (230), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丘丏三三丏丅丛丈丒
{
	public sealed class 丌丕丞丛丁丝三东七
	{
		[JsonProperty("vmin")]
		internal Version VersionCodeMin; //Field offset: 0x10
		[JsonProperty("vmax")]
		internal Version VersionCodeMax; //Field offset: 0x18
		[JsonProperty("tv")]
		internal int TutorialVersion; //Field offset: 0x20

		public 丌丕丞丛丁丝三东七() { }

	}

	[JsonProperty("r")]
	internal List<丌丕丞丛丁丝三东七> Rules; //Field offset: 0x10

	public 丘丏三三丏丅丛丈丒() { }

}
