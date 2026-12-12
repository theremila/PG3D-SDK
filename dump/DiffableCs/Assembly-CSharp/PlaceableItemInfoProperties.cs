//Type is in global namespace

[CreateAssetMenu(fileName = "PlaceableItem_InfoProperties", menuName = "Rilisoft/SO/PlaceableItem InfoProperties")]
internal sealed class PlaceableItemInfoProperties : ScriptableObject
{
	private static PlaceableItemInfoProperties _instance; //Field offset: 0x0
	public List<InfoPropertyData> infoPropertiesList; //Field offset: 0x18
	public Dictionary<世一且专丒丑丌丒与, InfoPropertyData> _infoPropertiesDict; //Field offset: 0x20

	public Dictionary<世一且专丒丑丌丒与, InfoPropertyData> InfoPropertiesDict
	{
		 get { } //Length: 484
	}

	public static PlaceableItemInfoProperties Instance
	{
		 get { } //Length: 239
	}

	public PlaceableItemInfoProperties() { }

	public Dictionary<世一且专丒丑丌丒与, InfoPropertyData> get_InfoPropertiesDict() { }

	public static PlaceableItemInfoProperties get_Instance() { }

	public static InfoPropertyData 丒丁丕丙丝丗上万丈(PlaceableItemSettings 丏丂丈丂三丑丁丛丆, 世一且专丒丑丌丒与 丂三丞丑丐七下上丐) { }

	public static InfoPropertyData 丞万且丛丈丑万丈不(PlaceableItemSettings 丏丂丈丂三丑丁丛丆, 世一且专丒丑丌丒与 丂三丞丑丐七下上丐) { }

	public static InfoPropertyData 丞万且丛丈丑万丈不(世一且专丒丑丌丒与 与丗且上丟丈下不丈, float 丞丟丙丅下万丒丙七) { }

}
