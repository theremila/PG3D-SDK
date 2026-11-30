namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::LobbySeasonsSchedule (189), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丛且丅丞不丑丟丏与
{
	public sealed class 丒丝七丞丟下丏丙丈
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28

		public 丒丝七丞丟下丏丙丈() { }

	}

	[JsonProperty("s")]
	internal List<丒丝七丞丟下丏丙丈> Schedule; //Field offset: 0x10

	public 丛且丅丞不丑丟丏与() { }

}
