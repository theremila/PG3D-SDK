//Type is in global namespace

[CreateAssetMenu(fileName = "KeyMappingViewData", menuName = "Rilisoft/SO/KeyMappingData")]
internal sealed class KeyMappingViewData : ScriptableObject
{
	[SerializeField]
	private List<KeyMappingTabData> keyMappingTabData; //Field offset: 0x18

	internal List<KeyMappingTabData> KeyMappingTabData
	{
		internal get { } //Length: 5
	}

	public KeyMappingViewData() { }

	internal List<KeyMappingTabData> get_KeyMappingTabData() { }

	internal Dictionary<KeyMappingTabData, List`1<KeyActionData>> 丈丁丘丄丟丐丌与上(List<七丐世下丑丆丁丛丕> 上丕上丒丌丘丞丏丌) { }

	internal List<KeyActionData> 丏丘三丝东丏丘七丈(List<七丐世下丑丆丁丛丕> 上丕上丒丌丘丞丏丌) { }

}
