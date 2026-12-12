namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::GameModeNotifications (178), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丒上与专丆下业专丁
{
	public class 万与丛三丕东一丒业
	{
		[JsonProperty("p")]
		internal string Place; //Field offset: 0x10
		[JsonProperty("k")]
		internal string LabelKey; //Field offset: 0x18
		[JsonProperty("e")]
		internal bool IsEnabled; //Field offset: 0x20
		[JsonProperty("c")]
		internal int Cooldown; //Field offset: 0x24

		public 万与丛三丕东一丒业() { }

	}

	[JsonProperty("s")]
	internal List<万与丛三丕东一丒业> PlaceSettings; //Field offset: 0x10

	public 丒上与专丆下业专丁() { }

}
