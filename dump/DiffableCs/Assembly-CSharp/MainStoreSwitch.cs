//Type is in global namespace

internal sealed class MainStoreSwitch : PGBehaviour
{
	[SerializeField]
	internal List<GameObject> ifEnabled; //Field offset: 0x50
	[SerializeField]
	internal List<GameObject> ifDisabled; //Field offset: 0x58

	public MainStoreSwitch() { }

	private void OnEnable() { }

}
