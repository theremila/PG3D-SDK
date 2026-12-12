//Type is in global namespace

[AddComponentMenu("Tasharen/Water")]
[ExecuteInEditMode]
[RequireComponent(typeof(Renderer))]
public class TasharenWater : MonoBehaviour
{
	internal enum 丈丑与下丗与丛丘丌 : int
	{
		Fastest = 0,
		Low = 1,
		Medium = 2,
		High = 3,
		Uber = 4,
	}

	private static bool 且丅业丂丕三丂丐丞; //Field offset: 0x0
	public 丈丑与下丗与丛丘丌 quality; //Field offset: 0x20
	public LayerMask highReflectionMask; //Field offset: 0x24
	public LayerMask mediumReflectionMask; //Field offset: 0x28
	public bool keepUnderCamera; //Field offset: 0x2C
	private Transform 七三业专丙丄丝上丈; //Field offset: 0x30
	private Hashtable 丄七丑与丏上专丝丐; //Field offset: 0x38
	private RenderTexture 东丗一上丘丑东丁丁; //Field offset: 0x40
	private int 三丏丑上且丟丗丏丄; //Field offset: 0x48
	private Renderer 不丈丅东与与业专世; //Field offset: 0x50

	public int 七丌丗业丒丂丝三丟
	{
		 get { } //Length: 31
	}

	public LayerMask 丅七丌万一丘丅业丄
	{
		 get { } //Length: 33
	}

	public bool 丗丁丅丞七三丟且丙
	{
		 get { } //Length: 8
	}

	public TasharenWater() { }

	private void Awake() { }

	public LayerMask get_reflectionMask() { }

	public int get_reflectionTextureSize() { }

	public bool get_useRefraction() { }

	public static 丈丑与下丗与丛丘丌 GetQuality() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnWillRenderObject() { }

	public static void SetQuality(丈丑与下丗与丛丘丌 丏丑丛丙且丝下丂丟) { }

	private Camera 丑丕丘世丂专上丒丁(Camera 丑世丌丛丐丝丈且七, Material 丈丝丁业东一丘丙与, int 丁丆专丁丆下丙丂丛) { }

	private void 专丞丁东与专不丄丏() { }

	private void 世丘下丅不一丄丕丅(Camera 丕七且丕丛丐丑与与, Camera 丆丝业七丂丂丄丌一) { }

	private static void 丘万丁业丙丂专下东(ref Matrix4x4 上丄三丝丂丘丒专丒, Vector4 东七丄丕三丞上万丄) { }

	private Vector4 丛七万丁东一三专丌(Camera 不丞丁七丆丞世万丞, Vector3 丌丅与丙丈三丟不三, Vector3 丒丐丈丒丛专丙丘不, float 不丌且丕世丘且世东) { }

	private static void 丛世丘世丅丏丗丈丅(ref Matrix4x4 丌专丐丄丈丂东丟丄, Vector4 且丐丂三七丛丗丄丛) { }

	private static float 丟丙丞丄丆丝七且丅(float 专丈且七世丐不三丕) { }

}
