namespace PGCompany.GameModeHub;

[丑丗丐丈下丂丑丕与(ConfigId::GameModeHub (124), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 不丙丑丗丏丈丗丌丗
{
	[JsonProperty("c")]
	internal List<下专丟丁一丛不丄丗> Categories; //Field offset: 0x10
	[JsonProperty("m")]
	internal List<一丅上丟丏丄丅下丆> Modes; //Field offset: 0x18
	[JsonProperty("cs")]
	internal 万丐丗丅专丅丗丝丑 CommonSettings; //Field offset: 0x20
	[JsonProperty("nnm")]
	internal Dictionary<String, List`1<String>> NotNewMaps; //Field offset: 0x28
	[JsonProperty("gm")]
	internal List<丌丝不不万丏一三丗> GameModeSettings; //Field offset: 0x30
	[JsonProperty("fb")]
	internal Dictionary<业与东丞七丛万且丝, List`1<String>> FastBattleSettings; //Field offset: 0x38

	public 不丙丑丗丏丈丗丌丗() { }

}
