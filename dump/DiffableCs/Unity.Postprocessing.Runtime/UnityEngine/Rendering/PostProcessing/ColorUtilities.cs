namespace UnityEngine.Rendering.PostProcessing;

public static class ColorUtilities
{
	private const float logC_cut; //Field offset: 0x0
	private const float logC_a; //Field offset: 0x0
	private const float logC_b; //Field offset: 0x0
	private const float logC_c; //Field offset: 0x0
	private const float logC_d; //Field offset: 0x0
	private const float logC_e; //Field offset: 0x0
	private const float logC_f; //Field offset: 0x0

	public static Vector3 CIExyToLMS(float x, float y) { }

	public static Vector3 ColorToGain(Vector4 color) { }

	public static Vector3 ColorToInverseGamma(Vector4 color) { }

	public static Vector3 ColorToLift(Vector4 color) { }

	public static Vector3 ComputeColorBalance(float temperature, float tint) { }

	public static float LinearToLogC(float x) { }

	public static float LogCToLinear(float x) { }

	public static float StandardIlluminantY(float x) { }

	public static uint ToHex(Color c) { }

	public static Color ToRGBA(uint hex) { }

}
