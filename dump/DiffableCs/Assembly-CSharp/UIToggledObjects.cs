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

	private void 不丆与丅丟丑七下丝(GameObject 上且不丌万丒丛一丆, bool 丗丁丈丒丕三丗东丅) { }

}
