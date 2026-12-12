namespace PGCompany.DataSystem.DataObjects;

[一七七丙丕丘丏东下(ConfigId::NewbiesTutorialFtue (230), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丙丙丈与丈丗丘丝丐
{
	public sealed class 世丅丛丐丈丝丈上丟
	{
		[JsonProperty("vmin")]
		internal Version VersionCodeMin; //Field offset: 0x10
		[JsonProperty("vmax")]
		internal Version VersionCodeMax; //Field offset: 0x18
		[JsonProperty("tv")]
		internal int TutorialVersion; //Field offset: 0x20

		public 世丅丛丐丈丝丈上丟() { }

	}

	[JsonProperty("r")]
	internal List<世丅丛丐丈丝丈上丟> Rules; //Field offset: 0x10

	public 丙丙丈与丈丗丘丝丐() { }

}
