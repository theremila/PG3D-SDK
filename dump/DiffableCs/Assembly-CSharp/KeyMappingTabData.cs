//Type is in global namespace

internal sealed class KeyMappingTabData
{
	[SerializeField]
	internal string id; //Field offset: 0x10
	[SerializeField]
	internal string locKey; //Field offset: 0x18
	[SerializeField]
	internal List<KeyActionData> keyActions; //Field offset: 0x20

	public KeyMappingTabData() { }

}
