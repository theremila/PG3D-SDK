//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Activate")]
public class UIButtonActivate : MonoBehaviour
{
	public GameObject target; //Field offset: 0x20
	public bool state; //Field offset: 0x28

	public UIButtonActivate() { }

	private void OnClick() { }

}
