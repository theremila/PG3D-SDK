//Type is in global namespace

[ExecuteInEditMode]
public class LightTuner : MonoBehaviour
{
	public Light[] lighters; //Field offset: 0x20
	public float value; //Field offset: 0x28
	public bool apply; //Field offset: 0x2C

	public LightTuner() { }

	private void Start() { }

	private void Update() { }

}
