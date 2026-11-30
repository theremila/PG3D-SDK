namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Tournaments_AntiCheat (264), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丞丒丂丁丕丁丏丗且
{
	public sealed class 七专丗三上七一万与
	{
		[JsonProperty("TournamentQuarantineEnabled")]
		internal bool TournamentQuarantineEnabled; //Field offset: 0x10
		[JsonConverter(typeof(业万丁丗丄业丕万上))]
		[JsonProperty("QuarantineFromFlag")]
		internal 丟丏不业专丄上丆丞 QuarantineFromFlag; //Field offset: 0x14

		public 七专丗三上七一万与() { }

	}

	public sealed class 下丑丒上东丗上一专
	{
		[JsonProperty("Block")]
		internal string Block; //Field offset: 0x10
		[JsonProperty("Parameter")]
		internal string Parameter; //Field offset: 0x18
		[JsonProperty("Value")]
		internal Nullable<Single> Value; //Field offset: 0x20
		[JsonConverter(typeof(业万丁丗丄业丕万上))]
		[JsonProperty("Flag")]
		internal 丟丏不业专丄上丆丞 Flag; //Field offset: 0x28
		[JsonProperty("Enabled")]
		internal bool Enabled; //Field offset: 0x2C

		public 下丑丒上东丗上一专() { }

	}

	[JsonProperty("Parameters")]
	internal List<下丑丒上东丗上一专> Parameters; //Field offset: 0x10
	[JsonProperty("System")]
	internal 七专丗三上七一万与 System; //Field offset: 0x18

	public 丞丒丂丁丕丁丏丗且() { }

}
