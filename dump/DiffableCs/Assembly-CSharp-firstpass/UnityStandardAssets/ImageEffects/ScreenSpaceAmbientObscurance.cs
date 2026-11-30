namespace UnityStandardAssets.ImageEffects;

[AddComponentMenu("Image Effects/Rendering/Screen Space Ambient Obscurance")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
internal class ScreenSpaceAmbientObscurance : PostEffectsBase
{
	[Range(0, 3)]
	public float intensity; //Field offset: 0x28
	[Range(0.1, 3)]
	public float radius; //Field offset: 0x2C
	[Range(0, 3)]
	public int blurIterations; //Field offset: 0x30
	[Range(0, 5)]
	public float blurFilterDistance; //Field offset: 0x34
	[Range(0, 1)]
	public int downsample; //Field offset: 0x38
	public Texture2D rand; //Field offset: 0x40
	public Shader aoShader; //Field offset: 0x48
	private Material aoMaterial; //Field offset: 0x50

	public ScreenSpaceAmbientObscurance() { }

	public virtual bool CheckResources() { }

	private void OnDisable() { }

	[ImageEffectOpaque]
	private void OnRenderImage(RenderTexture source, RenderTexture destination) { }

}
