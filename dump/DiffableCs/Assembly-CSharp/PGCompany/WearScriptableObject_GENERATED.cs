namespace PGCompany;

public class WearScriptableObject_GENERATED : ScriptableObject
{
	[HideInInspector]
	[SerializeField]
	public string DictionaryInfosJson; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	public string DictionaryWearInfoByIdJson; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	public string DictionaryWearIdsJson; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	public string WearIdConverterToServerJson; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	public string WearIdConverterToOriginJson; //Field offset: 0x38
	public Dictionary<CategoryNames, List`1<丂丏丞与丘丝上丗东>> DictionaryInfos; //Field offset: 0x40
	public Dictionary<String, 丞东一丄丆世丛下丑> DictionaryWearInfoById; //Field offset: 0x48
	public Dictionary<CategoryNames, List`1<List`1<String>>> DictionaryWearIds; //Field offset: 0x50
	public Dictionary<String, Int32> WearIdConverterToServer; //Field offset: 0x58
	public Dictionary<Int32, String> WearIdConverterToOrigin; //Field offset: 0x60

	public WearScriptableObject_GENERATED() { }

	public void 不东三东东丌与与丟() { }

}
