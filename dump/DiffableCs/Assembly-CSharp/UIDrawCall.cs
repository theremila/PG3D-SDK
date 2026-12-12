//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Draw Call")]
[ExecuteInEditMode]
public class UIDrawCall : MonoBehaviour
{
	internal enum 丙丆丙且东专丁且丈 : int
	{
		None = 0,
		TextureMask = 1,
		SoftClip = 3,
		ConstrainButDontClip = 4,
	}

	internal sealed class 丟且七丄一丄丙丅丕 : MulticastDelegate
	{

		public 丟且七丄一丄丙丅丕(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(Material 丈丝丁业东一丘丙与, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(Material 丈丝丁业东一丘丙与) { }

	}

	private static 专丒三丂丘丞三三丂<UIDrawCall> 下与丑东丆丐专专丑; //Field offset: 0x0
	private const int 丝丒东丂丕世东上丄; //Field offset: 0x0
	private static 专丒三丂丘丞三三丂<UIDrawCall> 丏下丌丂丅业丑丏上; //Field offset: 0x8
	private static List<Int32[]> 丟三万丆丑丒丛专丅; //Field offset: 0x10
	private static Int32[] 万上丏专丑丂业丟三; //Field offset: 0x18
	private static Int32[] 不业世一与丗世丂万; //Field offset: 0x20
	[HideInInspector]
	public int widgetCount; //Field offset: 0x20
	[HideInInspector]
	public int depthStart; //Field offset: 0x24
	[HideInInspector]
	public int depthEnd; //Field offset: 0x28
	[HideInInspector]
	public UIPanel manager; //Field offset: 0x30
	[HideInInspector]
	public UIPanel panel; //Field offset: 0x38
	[HideInInspector]
	public Texture2D clipTexture; //Field offset: 0x40
	[HideInInspector]
	public bool alwaysOnScreen; //Field offset: 0x48
	[HideInInspector]
	public 专丒三丂丘丞三三丂<Vector3> verts; //Field offset: 0x50
	[HideInInspector]
	public 专丒三丂丘丞三三丂<Vector3> norms; //Field offset: 0x58
	[HideInInspector]
	public 专丒三丂丘丞三三丂<Vector4> tans; //Field offset: 0x60
	[HideInInspector]
	public 专丒三丂丘丞三三丂<Vector2> uvs; //Field offset: 0x68
	[HideInInspector]
	public 专丒三丂丘丞三三丂<Color32> cols; //Field offset: 0x70
	private Material 丐丌丌业下东丕丕丏; //Field offset: 0x78
	private Texture 世且丛丞丂丅上丂丙; //Field offset: 0x80
	private Texture 丌丈丛丏专七业一丈; //Field offset: 0x88
	private Shader 世丗丂不丗丌三丏丝; //Field offset: 0x90
	private int 下丙下专丏不丒且丗; //Field offset: 0x98
	private Transform 七三业专丙丄丝上丈; //Field offset: 0xA0
	private Mesh 不丄丙丅丘专不且丝; //Field offset: 0xA8
	private MeshFilter 丐丞且丟丙丑世丙与; //Field offset: 0xB0
	private MeshRenderer 丏丟丙丈丝丒专七世; //Field offset: 0xB8
	private Material 丁丑丆一世世三不丐; //Field offset: 0xC0
	private Int32[] 丄丛丟丈丅丞丞东丄; //Field offset: 0xC8
	private bool 世丈丛丒一七三丙丛; //Field offset: 0xD0
	private bool 丌且丆七一世丛丘不; //Field offset: 0xD1
	private int 丛丑三世丘一丟丗丄; //Field offset: 0xD4
	private int 丆七丕丑万丞且丒业; //Field offset: 0xD8
	public bool isDirty; //Field offset: 0xDC
	private bool 一丟万丗丆下上万丆; //Field offset: 0xDD
	public 丟且七丄一丄丙丅丕 onRender; //Field offset: 0xE0
	private string 一专一业七丁下万不; //Field offset: 0xE8
	private StringBuilder 业丛下下丌丅丑丛且; //Field offset: 0xF0
	private string 丌下丟丟丆上丌东七; //Field offset: 0xF8

	public Material 一丈丝丛上一东丟丄
	{
		 get { } //Length: 5
		 set { } //Length: 131
	}

	public Texture 丆东专丁丅丈丛丐专
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public static 专丒三丂丘丞三三丂<UIDrawCall> 万上不丐与东丟上上
	{
		 get { } //Length: 79
	}

	public Shader 万专丝丌丙东丅专丌
	{
		 get { } //Length: 8
		 set { } //Length: 231
	}

	public int 三丅丗不丂七七丈万
	{
		 get { } //Length: 137
	}

	public int 三丑丘丒丂丟丄东上
	{
		 get { } //Length: 133
		 set { } //Length: 238
	}

	public Transform 上专七万丂丅丑七丙
	{
		 get { } //Length: 136
	}

	public int 下丙丟丂丏丂丝且丝
	{
		 get { } //Length: 116
	}

	public bool 不丞下丐七丞丏丗不
	{
		 get { } //Length: 11
	}

	public Material 丏丞七丕丆三丄一丒
	{
		 get { } //Length: 8
	}

	public int 丒专七丄七且丈丛丌
	{
		 get { } //Length: 7
		 set { } //Length: 150
	}

	public static 专丒三丂丘丞三三丂<UIDrawCall> 丘东与三三丅丂丗与
	{
		 get { } //Length: 78
	}

	public Texture 丛丈丁东丒丟丈世丙
	{
		 get { } //Length: 8
		 set { } //Length: 210
	}

	[Obsolete("Use UIDrawCall.activeList")]
	public static 专丒三丂丘丞三三丂<UIDrawCall> 丞世丟丐丄丆一不丞
	{
		 get { } //Length: 78
	}

	private static UIDrawCall() { }

	public UIDrawCall() { }

	private void Awake() { }

	public static void ClearAll() { }

	public static int Count(UIPanel 与丛丆丌与丞丂丗丐) { }

	public static UIDrawCall Create(UIPanel 与丛丆丌与丞丂丗丐, Material 丈丝丁业东一丘丙与, Texture 业丕且万丘丁七丟丟, Shader 万专丝丌丙东丅专丌, Texture 丝一上丟丐不丄丄丄) { }

	public static void Destroy(UIDrawCall 一丁丁三七丙丏丂丗) { }

	public static 专丒三丂丘丞三三丂<UIDrawCall> get_activeList() { }

	public Material get_baseMaterial() { }

	public Transform get_cachedTransform() { }

	public Material get_dynamicMaterial() { }

	public int get_finalRenderQueue() { }

	public static 专丒三丂丘丞三三丂<UIDrawCall> get_inactiveList() { }

	public bool get_isClipped() { }

	public static 专丒三丂丘丞三三丂<UIDrawCall> get_list() { }

	public Texture get_mainTexture() { }

	public Texture get_maskTexture() { }

	public int get_renderQueue() { }

	public Shader get_shader() { }

	public int get_sortingOrder() { }

	public int get_triangles() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnWillRenderObject() { }

	public static void ReleaseAll() { }

	public static void ReleaseInactive() { }

	public void set_baseMaterial(Material 丞丟丙丅下万丒丙七) { }

	public void set_mainTexture(Texture 丞丟丙丅下万丒丙七) { }

	public void set_maskTexture(Texture 丞丟丙丅下万丒丙七) { }

	public void set_renderQueue(int 丞丟丙丅下万丒丙七) { }

	public void set_shader(Shader 丞丟丙丅下万丒丙七) { }

	public void set_sortingOrder(int 丞丟丙丅下万丒丙七) { }

	public void UpdateGeometry(int 丅丒丌与丐世东上丅) { }

	private void 一丏丘丑丁丕且世七(int 东三丑丗丟丟丑丘与, Vector4 上上且丟专丌丛丘丒, Vector2 丘丙一与丆一丅三七, float 丏东丞丗丈七丁丐万) { }

	private Int32[] 七丗丞丌丑丄下丁丛(int 丛丂世东丝丅丘丘丆, int 丈与丌丝丗下丗丁丐) { }

	private void 丆且下丂丙丕丌丆丛() { }

	private static UIDrawCall 丌不七丈丞丐丈丞三(string 丞七专万丞丐一三丒) { }

	private static UIDrawCall 丌不七丈丞丐丈丞三(string 丞七专万丞丐一三丒, UIPanel 上丗丐丗万专下丞丗, Material 丈丝丁业东一丘丙与, Texture 业丕且万丘丁七丟丟, Shader 万专丝丌丙东丅专丌, Texture 丝一上丟丐不丄丄丄) { }

	private void 丒东与丂丛一丕业丒() { }

	private Material 专万业丘业上万世一() { }

	private void 丗丈丘丁丌丟丝丘丑() { }

	private void 业丑不丏丗且七丞下() { }

}
