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

	private void OnDrag(Vector2 一丏上丌丈丈丘万丁) { }

	private void OnDrop(GameObject 丂丄丝丂业一丝丆丟) { }

	private void OnHover(bool 业世丐东丐丗丞万丌) { }

	private void OnPress(bool 上丝上丏丟丑万丘丂) { }

	private void OnScroll(float 一丏上丌丈丈丘万丁) { }

	private void OnSelect(bool 不业业丏不丅下丌七) { }

	private void OnSubmit() { }

}
