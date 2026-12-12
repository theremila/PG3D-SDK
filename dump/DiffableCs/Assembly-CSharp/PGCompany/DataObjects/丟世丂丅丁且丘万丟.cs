namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::LobbySeasonsSchedule (189), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丟世丂丅丁且丘万丟
{
	public sealed class 丌丆丏丆丙且丞丟一
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28

		public 丌丆丏丆丙且丞丟一() { }

	}

	[JsonProperty("s")]
	internal List<丌丆丏丆丙且丞丟一> Schedule; //Field offset: 0x10

	public 丟世丂丅丁且丘万丟() { }

}
