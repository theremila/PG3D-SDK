//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Toggled Objects")]
public class UIToggledObjects : MonoBehaviour
{
	public List<GameObject> activate; //Field offset: 0x20
	public List<GameObject> deactivate; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private GameObject target; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private bool inverse; //Field offset: 0x38

	public UIToggledObjects() { }

	private void Awake() { }

	public void Toggle() { }

	private void 丈不万丟东专丟业丒(GameObject 丂丄丝丂业一丝丆丟, bool 丒丕三丗七且丑丄且) { }

}
