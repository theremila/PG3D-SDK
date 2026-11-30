//Type is in global namespace

public class DragTrigerer : MonoBehaviour
{
	public bool isDraging; //Field offset: 0x20
	public Vector2 TotalDelta; //Field offset: 0x24
	public Vector2 Delta; //Field offset: 0x2C
	public DragTrigerer[] coTriggers; //Field offset: 0x38

	public DragTrigerer() { }

	private void OnApplicationFocus(bool hasFocus) { }

	public void OnDrag(Vector2 delta) { }

	private void OnDragEnd() { }

	private void OnDragStart() { }

	private void OnEnable() { }

	public void Reset() { }

	private void 专丝丌丞丐丏上丒丟() { }

}
