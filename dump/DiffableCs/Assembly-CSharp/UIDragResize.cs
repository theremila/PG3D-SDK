//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag-Resize Widget")]
public class UIDragResize : MonoBehaviour
{
	public UIWidget target; //Field offset: 0x20
	public 丄丗丕一丘丟丌丝专 pivot; //Field offset: 0x28
	public int minWidth; //Field offset: 0x2C
	public int minHeight; //Field offset: 0x30
	public int maxWidth; //Field offset: 0x34
	public int maxHeight; //Field offset: 0x38
	public bool updateAnchors; //Field offset: 0x3C
	private Plane 丅丛万丂丆世丌三丌; //Field offset: 0x40
	private Vector3 丕丗世丌丄丒下万丆; //Field offset: 0x50
	private Vector3 丙专专丗丙丅丒一丛; //Field offset: 0x5C
	private int 丁下七丒丘丕上丒一; //Field offset: 0x68
	private int 丂丁丞丑七丏丘三丝; //Field offset: 0x6C
	private bool 丄丅不丂三万不丁万; //Field offset: 0x70

	public UIDragResize() { }

	private void OnDrag(Vector2 delta) { }

	private void OnDragEnd() { }

	private void OnDragStart() { }

}
