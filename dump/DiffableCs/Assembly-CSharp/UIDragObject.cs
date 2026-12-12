//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag Object")]
[ExecuteInEditMode]
public class UIDragObject : MonoBehaviour
{
	internal enum 业东丈丁万丘丏丄丁 : int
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
	public 业东丈丁万丘丏丄丁 dragEffect; //Field offset: 0x48
	public float momentumAmount; //Field offset: 0x4C
	[SerializeField]
	protected Vector3 scale; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private float scrollWheelFactor; //Field offset: 0x5C
	private Plane 丅丛万丂丆世丌三丌; //Field offset: 0x60
	private Vector3 丅丛世东丝且万万丈; //Field offset: 0x70
	private Vector3 丑不与丛专丑丄七丞; //Field offset: 0x7C
	private Vector3 丌丕丙世丒三丕丌丅; //Field offset: 0x88
	private Vector3 业丅丏丆丝一丝丛丛; //Field offset: 0x94
	private Bounds 丛丏业上一与丌丘丛; //Field offset: 0xA0
	private int 丘三丝专丆丘专上丕; //Field offset: 0xB8
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0xBC
	private bool 世业业一专丁丙七丂; //Field offset: 0xBD

	public Vector3 丅世丌与东丂丝丅丆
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

	private void OnDrag(Vector2 一丏上丌丈丈丘万丁) { }

	private void OnEnable() { }

	private void OnPress(bool 上丝上丏丟丑万丘丂) { }

	private void OnScroll(float 一丏上丌丈丈丘万丁) { }

	public void set_dragMovement(Vector3 丞丟丙丅下万丒丙七) { }

	private void 丘丛丟丈不专不丌丆(Vector3 丝三丒丙丆丂丒业丁) { }

	private void 丘丝丑丐丙丆丘丈且() { }

	private void 丘丞丅丕丗七丐丏业() { }

}
