//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Forward Events (Legacy)")]
public class UIForwardEvents : MonoBehaviour
{
	public GameObject target; //Field offset: 0x20
	public bool onHover; //Field offset: 0x28
	public bool onPress; //Field offset: 0x29
	public bool onClick; //Field offset: 0x2A
	public bool onDoubleClick; //Field offset: 0x2B
	public bool onSelect; //Field offset: 0x2C
	public bool onDrag; //Field offset: 0x2D
	public bool onDrop; //Field offset: 0x2E
	public bool onSubmit; //Field offset: 0x2F
	public bool onScroll; //Field offset: 0x30

	public UIForwardEvents() { }

	private void OnClick() { }

	private void OnDoubleClick() { }

	private void OnDrag(Vector2 丏丟七东上上且丑且) { }

	private void OnDrop(GameObject 上且不丌万丒丛一丆) { }

	private void OnHover(bool 三丛与业业三丛丒三) { }

	private void OnPress(bool 丏不七丁丑丞东丁下) { }

	private void OnScroll(float 丏丟七东上上且丑且) { }

	private void OnSelect(bool 丑上七丁万丙不丈丟) { }

	private void OnSubmit() { }

}
