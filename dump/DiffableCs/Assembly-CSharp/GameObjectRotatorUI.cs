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
	private float 丂丐丌丁下且专万丁; //Field offset: 0x4C

	public GameObjectRotatorUI() { }

	private void OnDrag(Vector2 一丏上丌丈丈丘万丁) { }

	private void OnEnable() { }

	public void ResetRotation() { }

	private void Update() { }

	private void 丘丟丐业丕不不丝万(Vector2 一丏上丌丈丈丘万丁) { }

}
