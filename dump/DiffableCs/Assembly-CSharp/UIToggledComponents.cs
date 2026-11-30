//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Toggled Components")]
[ExecuteInEditMode]
[RequireComponent(typeof(UIToggle))]
public class UIToggledComponents : MonoBehaviour
{
	public List<MonoBehaviour> activate; //Field offset: 0x20
	public List<MonoBehaviour> deactivate; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private MonoBehaviour target; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private bool inverse; //Field offset: 0x38

	public UIToggledComponents() { }

	private void Awake() { }

	public void Toggle() { }

}
