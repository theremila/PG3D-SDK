//Type is in global namespace

internal class StonesActivateController : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> _listStones; //Field offset: 0x20

	public StonesActivateController() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnPhotonCustomRoomPropertiesChanged() { }

}
