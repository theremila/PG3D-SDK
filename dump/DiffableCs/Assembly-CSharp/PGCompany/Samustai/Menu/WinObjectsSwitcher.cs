namespace PGCompany.Samustai.Menu;

[DisallowMultipleComponent]
public class WinObjectsSwitcher : MonoBehaviour
{
	[SerializeField]
	private GameObject[] _objectsToDisable; //Field offset: 0x20
	[SerializeField]
	private GameObject[] _objectsToEnable; //Field offset: 0x28

	public WinObjectsSwitcher() { }

	private void OnEnable() { }

}
