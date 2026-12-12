//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Draggable Camera")]
[RequireComponent(typeof(Camera))]
public class UIDraggableCamera : MonoBehaviour
{
	public Transform rootForBounds; //Field offset: 0x20
	public Vector2 scale; //Field offset: 0x28
	public float scrollWheelFactor; //Field offset: 0x30
	public 业东丈丁万丘丏丄丁 dragEffect; //Field offset: 0x34
	public bool smoothDragStart; //Field offset: 0x38
	public float momentumAmount; //Field offset: 0x3C
	private Camera 丄丄丌东丝丏丙丄丛; //Field offset: 0x40
	private Transform 七三业专丙丄丝上丈; //Field offset: 0x48
	private bool 世业业一专丁丙七丂; //Field offset: 0x50
	private Vector2 丌丕丙世丒三丕丌丅; //Field offset: 0x54
	private Bounds 丛丏业上一与丌丘丛; //Field offset: 0x5C
	private float 业丅丏丆丝一丝丛丛; //Field offset: 0x74
	private UIRoot 七丁丗与丟丁丄三三; //Field offset: 0x78
	private bool 三业丑丟丈业东东丑; //Field offset: 0x80

	public Vector2 三丌丒丄丝不丑不丘
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public UIDraggableCamera() { }

	public bool ConstrainToBounds(bool 丟三丘且丅专东丒丙) { }

	public void Drag(Vector2 一丏上丌丈丈丘万丁) { }

	public Vector2 get_currentMomentum() { }

	public void Press(bool 丁丟丗丏丑丙七丑不) { }

	public void Scroll(float 一丏上丌丈丈丘万丁) { }

	public void set_currentMomentum(Vector2 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	private void Update() { }

	private Vector3 丞且丟丌下丅丏丌丐() { }

}
