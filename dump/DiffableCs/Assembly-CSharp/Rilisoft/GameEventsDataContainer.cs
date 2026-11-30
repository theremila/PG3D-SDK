namespace Rilisoft;

[丑丗丐丈下丂丑丕与(ConfigId::GameEvents (2), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class GameEventsDataContainer
{
	[JsonProperty("events")]
	internal List<GameEventData> Events; //Field offset: 0x10
	[JsonProperty("chance_data")]
	internal GameEventDropChanceData DropChanceData; //Field offset: 0x18

	public GameEventsDataContainer() { }

}
