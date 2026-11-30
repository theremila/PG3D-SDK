//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag-Resize Widget")]
public class UIDragResize : MonoBehaviour
{
	public UIWidget target; //Field offset: 0x20
	public 与与丗丟下丌丟丙丛 pivot; //Field offset: 0x28
	public int minWidth; //Field offset: 0x2C
	public int minHeight; //Field offset: 0x30
	public int maxWidth; //Field offset: 0x34
	public int maxHeight; //Field offset: 0x38
	public bool updateAnchors; //Field offset: 0x3C
	private Plane 上三丝三丆丐丒丅不; //Field offset: 0x40
	private Vector3 丐丐丅世专与且且东; //Field offset: 0x50
	private Vector3 与丑丝下丌丟丗丟七; //Field offset: 0x5C
	private int 丌丗丄丆丂不丆丅三; //Field offset: 0x68
	private int 丏丆丈丏东下丏上丏; //Field offset: 0x6C
	private bool 丕丆业丝丐丕丏七万; //Field offset: 0x70

	public UIDragResize() { }

	private void OnDrag(Vector2 delta) { }

	private void OnDragEnd() { }

	private void OnDragStart() { }

}
