namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Tournaments_AntiCheat (264), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丕七下丐与丈丙丕丂
{
	public sealed class 且丆一上三一不丆丗
	{
		[JsonProperty("TournamentQuarantineEnabled")]
		internal bool TournamentQuarantineEnabled; //Field offset: 0x10
		[JsonConverter(typeof(丕丅七丌丛丐三丂万))]
		[JsonProperty("QuarantineFromFlag")]
		internal 丌丁丈丏丏丆且专丌 QuarantineFromFlag; //Field offset: 0x14

		public 且丆一上三一不丆丗() { }

	}

	public sealed class 丙丐丙丐上七一丒专
	{
		[JsonProperty("Block")]
		internal string Block; //Field offset: 0x10
		[JsonProperty("Parameter")]
		internal string Parameter; //Field offset: 0x18
		[JsonProperty("Value")]
		internal Nullable<Single> Value; //Field offset: 0x20
		[JsonConverter(typeof(丕丅七丌丛丐三丂万))]
		[JsonProperty("Flag")]
		internal 丌丁丈丏丏丆且专丌 Flag; //Field offset: 0x28
		[JsonProperty("Enabled")]
		internal bool Enabled; //Field offset: 0x2C

		public 丙丐丙丐上七一丒专() { }

	}

	[JsonProperty("Parameters")]
	internal List<丙丐丙丐上七一丒专> Parameters; //Field offset: 0x10
	[JsonProperty("System")]
	internal 且丆一上三一不丆丗 System; //Field offset: 0x18

	public 丕七下丐与丈丙丕丂() { }

}
