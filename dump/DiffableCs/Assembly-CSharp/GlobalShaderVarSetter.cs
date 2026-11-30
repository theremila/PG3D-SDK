//Type is in global namespace

[ExecuteInEditMode]
public class GlobalShaderVarSetter : MonoBehaviour
{
	internal class FloatShaderVariable
	{
		public string VariableName; //Field offset: 0x10
		public float Float; //Field offset: 0x18

		public FloatShaderVariable() { }

		public void 不丆与丅丟丑七下丝() { }

	}

	internal class TextureShaderVariable
	{
		public string VariableName; //Field offset: 0x10
		public Texture2D Texture; //Field offset: 0x18

		public TextureShaderVariable() { }

		public void 不丆与丅丟丑七下丝() { }

	}

	internal class VectorShaderVariable
	{
		public string VariableName; //Field offset: 0x10
		public Vector4 Vector; //Field offset: 0x18

		public VectorShaderVariable() { }

		public void 不丆与丅丟丑七下丝() { }

	}

	private static GlobalKeyword 业丑与丆丞丁三万丏; //Field offset: 0x0
	public bool StartOnly; //Field offset: 0x20
	public VectorShaderVariable[] VectorVariables; //Field offset: 0x28
	public TextureShaderVariable[] TextureVariables; //Field offset: 0x30
	public FloatShaderVariable[] FloatVariables; //Field offset: 0x38

	public GlobalShaderVarSetter() { }

	private void Start() { }

	private void Update() { }

	private void 丕丒丙东世三丐下丈() { }

}
