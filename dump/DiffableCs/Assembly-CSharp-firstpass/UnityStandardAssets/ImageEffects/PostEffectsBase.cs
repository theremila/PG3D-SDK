namespace UnityStandardAssets.ImageEffects;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PostEffectsBase : MonoBehaviour
{
	protected bool supportHDRTextures; //Field offset: 0x20
	protected bool supportDX11; //Field offset: 0x21
	protected bool isSupported; //Field offset: 0x22

	public PostEffectsBase() { }

	public override bool CheckResources() { }

	private bool CheckShader(Shader s) { }

	protected Material CheckShaderAndCreateMaterial(Shader s, Material m2Create) { }

	protected bool CheckSupport() { }

	protected bool CheckSupport(bool needDepth) { }

	protected bool CheckSupport(bool needDepth, bool needHdr) { }

	protected Material CreateMaterial(Shader s, Material m2Create) { }

	protected void DrawBorder(RenderTexture dest, Material material) { }

	public bool Dx11Support() { }

	protected void NotSupported() { }

	private void OnEnable() { }

	protected void ReportAutoDisable() { }

	protected void Start() { }

}
