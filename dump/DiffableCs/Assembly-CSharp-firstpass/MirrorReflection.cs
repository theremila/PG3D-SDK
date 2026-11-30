//Type is in global namespace

[ExecuteInEditMode]
public class MirrorReflection : MonoBehaviour
{
	private static bool s_InsideRendering; //Field offset: 0x0
	public bool m_DisablePixelLights; //Field offset: 0x20
	public int m_TextureSize; //Field offset: 0x24
	public float m_ClipPlaneOffset; //Field offset: 0x28
	public LayerMask m_ReflectLayers; //Field offset: 0x2C
	private Hashtable m_ReflectionCameras; //Field offset: 0x30
	private RenderTexture m_ReflectionTexture; //Field offset: 0x38
	private int m_OldReflectionTextureSize; //Field offset: 0x40

	public MirrorReflection() { }

	private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane) { }

	private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane) { }

	private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign) { }

	private void CreateMirrorObjects(Camera currentCamera, out Camera reflectionCamera) { }

	private void OnDisable() { }

	public void OnWillRenderObject() { }

	private static float sgn(float a) { }

	private void UpdateCameraModes(Camera src, Camera dest) { }

}
