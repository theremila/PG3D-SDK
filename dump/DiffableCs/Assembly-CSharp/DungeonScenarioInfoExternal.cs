//Type is in global namespace

public sealed class DungeonScenarioInfoExternal : ScriptableObject
{
	public List<ListZoneSpawnDungeonSettings> listsRulesForZones; //Field offset: 0x18
	public List<ZoneSpawnDungeonSettings> _listSpawnZone; //Field offset: 0x20
	public List<ListZoneSpawnDungeonSettings> _allSettingsListSpawnZone; //Field offset: 0x28
	public string nameSpawnFlask; //Field offset: 0x30
	public List<String> additionalMobs; //Field offset: 0x38

	public DungeonScenarioInfoExternal() { }

}
