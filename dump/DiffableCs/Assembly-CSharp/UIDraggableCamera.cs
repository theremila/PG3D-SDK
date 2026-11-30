//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Draggable Camera")]
[RequireComponent(typeof(Camera))]
public class UIDraggableCamera : MonoBehaviour
{
	public Transform rootForBounds; //Field offset: 0x20
	public Vector2 scale; //Field offset: 0x28
	public float scrollWheelFactor; //Field offset: 0x30
	public 七丏丏下丐丌丟东下 dragEffect; //Field offset: 0x34
	public bool smoothDragStart; //Field offset: 0x38
	public float momentumAmount; //Field offset: 0x3C
	private Camera 丁丞丁七丂丈东丅业; //Field offset: 0x40
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0x48
	private bool 丂丅丝三丟上丌丕东; //Field offset: 0x50
	private Vector2 丁丏下且七万丈丕丗; //Field offset: 0x54
	private Bounds 下丏丒丘专丟丅七三; //Field offset: 0x5C
	private float 丄七丄丏丟丛万丅丞; //Field offset: 0x74
	private UIRoot 且丘万丞丛且丈一丁; //Field offset: 0x78
	private bool 丁丅不丏下丛上下东; //Field offset: 0x80

	public Vector2 丞丈丕丏丕一丂丝七
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public UIDraggableCamera() { }

	public bool ConstrainToBounds(bool 不丒世三丟三丞专丐) { }

	public void Drag(Vector2 丏丟七东上上且丑且) { }

	public Vector2 get_currentMomentum() { }

	public void Press(bool 丅丅丏丟七丐下丘丘) { }

	public void Scroll(float 丏丟七东上上且丑且) { }

	public void set_currentMomentum(Vector2 丞丟丟上七丗不下丐) { }

	private void Start() { }

	private void Update() { }

	private Vector3 东丑三上丛七丟丏上() { }

}
