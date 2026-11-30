//Type is in global namespace

[CreateAssetMenu(fileName = "PlaceableItemSettingsSO", menuName = "Rilisoft/SO/Placeble Item Settings SO")]
[JsonObject(MemberSerialization::OptIn (1))]
public class PlaceableItemSettingsSO : ScriptableObject
{
	public PlaceableItemSettings placeableItemSettings; //Field offset: 0x18

	public PlaceableItemSettingsSO() { }

}
