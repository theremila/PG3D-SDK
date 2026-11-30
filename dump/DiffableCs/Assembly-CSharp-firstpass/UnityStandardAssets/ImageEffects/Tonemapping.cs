namespace UnityStandardAssets.ImageEffects;

[AddComponentMenu("Image Effects/Color Adjustments/Tonemapping")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class Tonemapping : PostEffectsBase
{
	internal enum AdaptiveTexSize : int
	{
		Square16 = 16,
		Square32 = 32,
		Square64 = 64,
		Square128 = 128,
		Square256 = 256,
		Square512 = 512,
		Square1024 = 1024,
	}

	internal enum TonemapperType : int
	{
		SimpleReinhard = 0,
		UserCurve = 1,
		Hable = 2,
		Photographic = 3,
		OptimizedHejiDawson = 4,
		AdaptiveReinhard = 5,
		AdaptiveReinhardAutoWhite = 6,
	}

	public TonemapperType type; //Field offset: 0x28
	public AdaptiveTexSize adaptiveTextureSize; //Field offset: 0x2C
	public AnimationCurve remapCurve; //Field offset: 0x30
	private Texture2D curveTex; //Field offset: 0x38
	public float exposureAdjustment; //Field offset: 0x40
	public float middleGrey; //Field offset: 0x44
	public float white; //Field offset: 0x48
	public float adaptionSpeed; //Field offset: 0x4C
	public Shader tonemapper; //Field offset: 0x50
	public bool validRenderTextureFormat; //Field offset: 0x58
	private Material tonemapMaterial; //Field offset: 0x60
	private RenderTexture rt; //Field offset: 0x68
	private RenderTextureFormat rtFormat; //Field offset: 0x70

	public Tonemapping() { }

	public virtual bool CheckResources() { }

	private bool CreateInternalRenderTexture() { }

	private void OnDisable() { }

	[ImageEffectTransformsToLDR]
	private void OnRenderImage(RenderTexture source, RenderTexture destination) { }

	public float UpdateCurve() { }

}
