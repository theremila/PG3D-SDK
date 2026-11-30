namespace UnityStandardAssets.ImageEffects;

[AddComponentMenu("Image Effects/Other/Screen Overlay")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ScreenOverlay : PostEffectsBase
{
	internal enum OverlayBlendMode : int
	{
		Additive = 0,
		ScreenBlend = 1,
		Multiply = 2,
		Overlay = 3,
		AlphaBlend = 4,
	}

	public OverlayBlendMode blendMode; //Field offset: 0x28
	public float intensity; //Field offset: 0x2C
	public Texture2D texture; //Field offset: 0x30
	public Shader overlayShader; //Field offset: 0x38
	private Material overlayMaterial; //Field offset: 0x40

	public ScreenOverlay() { }

	public virtual bool CheckResources() { }

	private void OnRenderImage(RenderTexture source, RenderTexture destination) { }

}
