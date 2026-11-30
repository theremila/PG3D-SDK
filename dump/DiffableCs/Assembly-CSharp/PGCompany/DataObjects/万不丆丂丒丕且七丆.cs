namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::GameModeNotifications (178), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 万不丆丂丒丕且七丆
{
	public class 丕丝不丗丁丙世丌丑
	{
		[JsonProperty("p")]
		internal string Place; //Field offset: 0x10
		[JsonProperty("k")]
		internal string LabelKey; //Field offset: 0x18
		[JsonProperty("e")]
		internal bool IsEnabled; //Field offset: 0x20
		[JsonProperty("c")]
		internal int Cooldown; //Field offset: 0x24

		public 丕丝不丗丁丙世丌丑() { }

	}

	[JsonProperty("s")]
	internal List<丕丝不丗丁丙世丌丑> PlaceSettings; //Field offset: 0x10

	public 万不丆丂丒丕且七丆() { }

}
