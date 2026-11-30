//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag Object")]
[ExecuteInEditMode]
public class UIDragObject : MonoBehaviour
{
	internal enum 七丏丏下丐丌丟东下 : int
	{
		None = 0,
		Momentum = 1,
		MomentumAndSpring = 2,
	}

	public Transform target; //Field offset: 0x20
	public UIPanel panelRegion; //Field offset: 0x28
	public Vector3 scrollMomentum; //Field offset: 0x30
	public bool restrictWithinPanel; //Field offset: 0x3C
	public UIRect contentRect; //Field offset: 0x40
	public 七丏丏下丐丌丟东下 dragEffect; //Field offset: 0x48
	public float momentumAmount; //Field offset: 0x4C
	[SerializeField]
	protected Vector3 scale; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private float scrollWheelFactor; //Field offset: 0x5C
	private Plane 上三丝三丆丐丒丅不; //Field offset: 0x60
	private Vector3 丁万丏丄丟下三丘上; //Field offset: 0x70
	private Vector3 上丗丞丑万丒丐丞丈; //Field offset: 0x7C
	private Vector3 丁丏下且七万丈丕丗; //Field offset: 0x88
	private Vector3 丄七丄丏丟丛万丅丞; //Field offset: 0x94
	private Bounds 下丏丒丘专丟丅七三; //Field offset: 0xA0
	private int 丈与与丁丘丑丈业丂; //Field offset: 0xB8
	private bool 丈丑丂丑万丁业七世; //Field offset: 0xBC
	private bool 丂丅丝三丟上丌丕东; //Field offset: 0xBD

	public Vector3 丐世丟万世专万丛丘
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public UIDragObject() { }

	public void CancelMovement() { }

	public void CancelSpring() { }

	public Vector3 get_dragMovement() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnDrag(Vector2 丏丟七东上上且丑且) { }

	private void OnEnable() { }

	private void OnPress(bool 丏不七丁丑丞东丁下) { }

	private void OnScroll(float 丏丟七东上上且丑且) { }

	public void set_dragMovement(Vector3 丞丟丟上七丗不下丐) { }

	private void 三丌世上丂丕丌上下(Vector3 七丌下与丂且丅万一) { }

	private void 丏不丁上专丝丄一东() { }

	private void 且与业丏东东世丗丏() { }

}
