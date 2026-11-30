namespace UnityStandardAssets.ImageEffects;

[AddComponentMenu("Image Effects/Camera/Tilt Shift (Lens Blur)")]
[RequireComponent(typeof(Camera))]
internal class TiltShift : PostEffectsBase
{
	internal enum TiltShiftMode : int
	{
		TiltShiftMode = 0,
		IrisMode = 1,
	}

	internal enum TiltShiftQuality : int
	{
		Preview = 0,
		Normal = 1,
		High = 2,
	}

	public TiltShiftMode mode; //Field offset: 0x28
	public TiltShiftQuality quality; //Field offset: 0x2C
	[Range(0, 15)]
	public float blurArea; //Field offset: 0x30
	[Range(0, 25)]
	public float maxBlurSize; //Field offset: 0x34
	[Range(0, 1)]
	public int downsample; //Field offset: 0x38
	public Shader tiltShiftShader; //Field offset: 0x40
	private Material tiltShiftMaterial; //Field offset: 0x48

	public TiltShift() { }

	public virtual bool CheckResources() { }

	private void OnRenderImage(RenderTexture source, RenderTexture destination) { }

}
