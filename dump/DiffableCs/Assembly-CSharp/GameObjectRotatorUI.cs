//Type is in global namespace

public class GameObjectRotatorUI : MonoBehaviour
{
	public bool resetOnEnable; //Field offset: 0x20
	[Header("Self Rotate")]
	public bool selfRotate; //Field offset: 0x21
	public float selfRotateTimeOut; //Field offset: 0x24
	public float selfRotateSpeed; //Field offset: 0x28
	[Header("Reset By Time")]
	public bool resetByTime; //Field offset: 0x2C
	public float resetTimeOut; //Field offset: 0x30
	public float resetSpeed; //Field offset: 0x34
	public Transform objectToRotate; //Field offset: 0x38
	public Vector3 defaultRotation; //Field offset: 0x40
	private float 七专丙丗丏丝一专万; //Field offset: 0x4C

	public GameObjectRotatorUI() { }

	private void OnDrag(Vector2 丏丟七东上上且丑且) { }

	private void OnEnable() { }

	public void ResetRotation() { }

	private void Update() { }

	private void 丐丌丘丐与东不七丆(Vector2 丏丟七东上上且丑且) { }

}
