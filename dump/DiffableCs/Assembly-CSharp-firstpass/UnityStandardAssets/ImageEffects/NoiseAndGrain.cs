namespace UnityStandardAssets.ImageEffects;

[AddComponentMenu("Image Effects/Noise/Noise And Grain (Filmic)")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class NoiseAndGrain : PostEffectsBase
{
	private static float TILE_AMOUNT; //Field offset: 0x0
	public float intensityMultiplier; //Field offset: 0x28
	public float generalIntensity; //Field offset: 0x2C
	public float blackIntensity; //Field offset: 0x30
	public float whiteIntensity; //Field offset: 0x34
	public float midGrey; //Field offset: 0x38
	public bool dx11Grain; //Field offset: 0x3C
	public float softness; //Field offset: 0x40
	public bool monochrome; //Field offset: 0x44
	public Vector3 intensities; //Field offset: 0x48
	public Vector3 tiling; //Field offset: 0x54
	public float monochromeTiling; //Field offset: 0x60
	public FilterMode filterMode; //Field offset: 0x64
	public Texture2D noiseTexture; //Field offset: 0x68
	public Shader noiseShader; //Field offset: 0x70
	private Material noiseMaterial; //Field offset: 0x78
	public Shader dx11NoiseShader; //Field offset: 0x80
	private Material dx11NoiseMaterial; //Field offset: 0x88

	private static NoiseAndGrain() { }

	public NoiseAndGrain() { }

	public virtual bool CheckResources() { }

	private static void DrawNoiseQuadGrid(RenderTexture source, RenderTexture dest, Material fxMaterial, Texture2D noise, int passNr) { }

	private void OnRenderImage(RenderTexture source, RenderTexture destination) { }

}
