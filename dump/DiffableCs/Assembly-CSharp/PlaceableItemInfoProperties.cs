//Type is in global namespace

[CreateAssetMenu(fileName = "PlaceableItem_InfoProperties", menuName = "Rilisoft/SO/PlaceableItem InfoProperties")]
internal sealed class PlaceableItemInfoProperties : ScriptableObject
{
	private static PlaceableItemInfoProperties _instance; //Field offset: 0x0
	public List<InfoPropertyData> infoPropertiesList; //Field offset: 0x18
	public Dictionary<丈东万丌与与一丞业, InfoPropertyData> _infoPropertiesDict; //Field offset: 0x20

	public Dictionary<丈东万丌与与一丞业, InfoPropertyData> InfoPropertiesDict
	{
		 get { } //Length: 484
	}

	public static PlaceableItemInfoProperties Instance
	{
		 get { } //Length: 239
	}

	public PlaceableItemInfoProperties() { }

	public Dictionary<丈东万丌与与一丞业, InfoPropertyData> get_InfoPropertiesDict() { }

	public static PlaceableItemInfoProperties get_Instance() { }

	public static InfoPropertyData 上丐一万丟丘丄世丙(PlaceableItemSettings 丏丆业业丘东下三丁, 丈东万丌与与一丞业 丕丕丙丟下三丁业丕) { }

	public static InfoPropertyData 上丐一万丟丘丄世丙(丈东万丌与与一丞业 与丝丆丕上一丌丈万, float 丞丟丟上七丗不下丐) { }

	public static InfoPropertyData 不七三万七一东上万(PlaceableItemSettings 丏丆业业丘东下三丁, 丈东万丌与与一丞业 丕丕丙丟下三丁业丕) { }

}
