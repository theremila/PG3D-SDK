//Type is in global namespace

internal sealed class PitEventMapActivator : PGBehaviour
{
	[SerializeField]
	internal List<GameObject> _listActivateObject; //Field offset: 0x50
	[SerializeField]
	internal List<GameObject> _listDeactivateObject; //Field offset: 0x58

	public PitEventMapActivator() { }

	private void Start() { }

}
