namespace UnityStandardAssets.ImageEffects;

[AddComponentMenu("Image Effects/Rendering/Sun Shafts")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class SunShafts : PostEffectsBase
{
	internal enum ShaftsScreenBlendMode : int
	{
		Screen = 0,
		Add = 1,
	}

	internal enum SunShaftsResolution : int
	{
		Low = 0,
		Normal = 1,
		High = 2,
	}

	public SunShaftsResolution resolution; //Field offset: 0x28
	public ShaftsScreenBlendMode screenBlendMode; //Field offset: 0x2C
	public Transform sunTransform; //Field offset: 0x30
	public int radialBlurIterations; //Field offset: 0x38
	public Color sunColor; //Field offset: 0x3C
	public Color sunThreshold; //Field offset: 0x4C
	public float sunShaftBlurRadius; //Field offset: 0x5C
	public float sunShaftIntensity; //Field offset: 0x60
	public float maxRadius; //Field offset: 0x64
	public bool useDepthTexture; //Field offset: 0x68
	public Shader sunShaftsShader; //Field offset: 0x70
	private Material sunShaftsMaterial; //Field offset: 0x78
	public Shader simpleClearShader; //Field offset: 0x80
	private Material simpleClearMaterial; //Field offset: 0x88

	public SunShafts() { }

	public virtual bool CheckResources() { }

	private void OnRenderImage(RenderTexture source, RenderTexture destination) { }

}
