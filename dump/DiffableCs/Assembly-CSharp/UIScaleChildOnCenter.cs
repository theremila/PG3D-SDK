//Type is in global namespace

[ExecuteInEditMode]
public class UIScaleChildOnCenter : MonoBehaviour
{
	public UIPanel panel; //Field offset: 0x20
	public Vector3 center; //Field offset: 0x28
	public float deltaToScale; //Field offset: 0x34
	public float scale; //Field offset: 0x38

	public UIScaleChildOnCenter() { }

	private void LateUpdate() { }

	private void Start() { }

}
