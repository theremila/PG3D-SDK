//Type is in global namespace

[ExecuteInEditMode]
public class GlobalShaderParams : MonoBehaviour
{
	public Texture GlobalTex; //Field offset: 0x20
	public string globaltexName; //Field offset: 0x28
	public float GlobalFloat1; //Field offset: 0x30
	public string globalFloatName1; //Field offset: 0x38
	public float GlobalFloat2; //Field offset: 0x40
	public string globalFloatName2; //Field offset: 0x48
	public float GlobalFloat3; //Field offset: 0x50
	public string globalFloatName3; //Field offset: 0x58

	public GlobalShaderParams() { }

	private void OnDestroy() { }

	private void OnEnable() { }

}
