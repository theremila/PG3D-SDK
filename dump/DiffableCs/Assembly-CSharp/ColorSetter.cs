//Type is in global namespace

[ExecuteInEditMode]
[RequireComponent(typeof(Renderer))]
public class ColorSetter : MonoBehaviour
{
	[SerializeField]
	private Color color; //Field offset: 0x20
	[SerializeField]
	private string ColorPropertyName; //Field offset: 0x30

	public ColorSetter() { }

	private void Start() { }

}
