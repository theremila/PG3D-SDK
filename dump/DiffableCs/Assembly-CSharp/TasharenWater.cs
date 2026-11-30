//Type is in global namespace

[AddComponentMenu("Tasharen/Water")]
[ExecuteInEditMode]
[RequireComponent(typeof(Renderer))]
public class TasharenWater : MonoBehaviour
{
	internal enum 丒丄丝一世丈东下丁 : int
	{
		Fastest = 0,
		Low = 1,
		Medium = 2,
		High = 3,
		Uber = 4,
	}

	private static bool 业与丗七七丞万丑丈; //Field offset: 0x0
	public 丒丄丝一世丈东下丁 quality; //Field offset: 0x20
	public LayerMask highReflectionMask; //Field offset: 0x24
	public LayerMask mediumReflectionMask; //Field offset: 0x28
	public bool keepUnderCamera; //Field offset: 0x2C
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0x30
	private Hashtable 三不丄丟世丄一丒万; //Field offset: 0x38
	private RenderTexture 业专丌丛丏丝东丏世; //Field offset: 0x40
	private int 上丟一丑世专丁七丆; //Field offset: 0x48
	private Renderer 上下七三世丞丌丒且; //Field offset: 0x50

	public int 一丗丛丆下三丁丛丑
	{
		 get { } //Length: 31
	}

	public bool 不七七丕世丘丌丂丐
	{
		 get { } //Length: 8
	}

	public LayerMask 丑丙三丏丛专丌下丈
	{
		 get { } //Length: 33
	}

	public TasharenWater() { }

	private void Awake() { }

	public LayerMask get_reflectionMask() { }

	public int get_reflectionTextureSize() { }

	public bool get_useRefraction() { }

	public static 丒丄丝一世丈东下丁 GetQuality() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnWillRenderObject() { }

	public static void SetQuality(丒丄丝一世丈东下丁 丗丕丕丞丂丝丆丐丂) { }

	private void 上七丟丒丝丗万丈丄(Camera 丘一丝专丗业三七丏, Camera 丗业丁丌世业专一与) { }

	private Vector4 丐丒丘上且丌丄与专(Camera 丏丘专三丌万上上丕, Vector3 丝不丗丙丏丌万丌丂, Vector3 丌丘七丞丐丝丟丛世, float 丘丛上且专丐丐丈丟) { }

	private Camera 丒丑七专且世丗丈业(Camera 万与七丕丟丝万丒世, Material 万东专世七业与丞七, int 丂与丕下丞丂万丈丒) { }

	private void 专丛与丝七东丛不一() { }

	private static float 丗万丈上一不丂不七(float 丛一丑三一下丌世与) { }

	private static void 丙丑上丛丈业丟丈丈(ref Matrix4x4 下且丒丘丄丝万丝丏, Vector4 业丟与丐丏丙七丆业) { }

	private static void 东丝丝下丒世丗下丘(ref Matrix4x4 万丕丙丘丗丌丌丟丌, Vector4 丆丗丙丗与丒丁不丅) { }

}
