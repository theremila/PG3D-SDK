namespace Rilisoft;

[一七七丙丕丘丏东下(ConfigId::GameEvents (2), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class GameEventsDataContainer
{
	[JsonProperty("events")]
	internal List<GameEventData> Events; //Field offset: 0x10
	[JsonProperty("chance_data")]
	internal GameEventDropChanceData DropChanceData; //Field offset: 0x18

	public GameEventsDataContainer() { }

}
