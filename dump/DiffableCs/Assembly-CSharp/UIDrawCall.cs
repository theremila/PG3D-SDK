//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Draw Call")]
[ExecuteInEditMode]
public class UIDrawCall : MonoBehaviour
{
	internal sealed class 丏丏七丘与丑丕丐东 : MulticastDelegate
	{

		public 丏丏七丘与丑丕丐东(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(Material 万东专世七业与丞七, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(Material 万东专世七业与丞七) { }

	}

	internal enum 丘丗丙丟丘东丅丐丝 : int
	{
		None = 0,
		TextureMask = 1,
		SoftClip = 3,
		ConstrainButDontClip = 4,
	}

	private static 丞丛与丝丒丆上丘不<UIDrawCall> 丑丟丛丏万丙丗丟丏; //Field offset: 0x0
	private const int 业丕丘丈与丛丄丌丈; //Field offset: 0x0
	private static 丞丛与丝丒丆上丘不<UIDrawCall> 业丝上丁丂丑丂上下; //Field offset: 0x8
	private static List<Int32[]> 丒丟丌丑丈丁丌下丙; //Field offset: 0x10
	private static Int32[] 东一丅丆丛丝不上丅; //Field offset: 0x18
	private static Int32[] 丘不丑一丂不丙万丕; //Field offset: 0x20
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
	public 丞丛与丝丒丆上丘不<Vector3> verts; //Field offset: 0x50
	[HideInInspector]
	public 丞丛与丝丒丆上丘不<Vector3> norms; //Field offset: 0x58
	[HideInInspector]
	public 丞丛与丝丒丆上丘不<Vector4> tans; //Field offset: 0x60
	[HideInInspector]
	public 丞丛与丝丒丆上丘不<Vector2> uvs; //Field offset: 0x68
	[HideInInspector]
	public 丞丛与丝丒丆上丘不<Color32> cols; //Field offset: 0x70
	private Material 世与丆三丅与三丒不; //Field offset: 0x78
	private Texture 丛丑丈万且丞东丕与; //Field offset: 0x80
	private Texture 专下万丕世丛丗业丏; //Field offset: 0x88
	private Shader 丕丞世三一丞业且业; //Field offset: 0x90
	private int 丙丗丆业丆世专丒业; //Field offset: 0x98
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0xA0
	private Mesh 丂下丏丛且与上业丁; //Field offset: 0xA8
	private MeshFilter 丌丆七丈丈世业丑七; //Field offset: 0xB0
	private MeshRenderer 与丗专丑世下东丈丐; //Field offset: 0xB8
	private Material 丌下丁丗丂丏一丅且; //Field offset: 0xC0
	private Int32[] 丛丁丘丗东丞丌丛丗; //Field offset: 0xC8
	private bool 丛上丞丞且与下与丏; //Field offset: 0xD0
	private bool 世与丄世丂丁丗丝丄; //Field offset: 0xD1
	private int 万下丞丂万丂丌丟丞; //Field offset: 0xD4
	private int 丄三东专丁一丅丂丌; //Field offset: 0xD8
	public bool isDirty; //Field offset: 0xDC
	private bool 万不丂丐丙丆丐业丐; //Field offset: 0xDD
	public 丏丏七丘与丑丕丐东 onRender; //Field offset: 0xE0
	private string 丆丐上且一丘丄丈丅; //Field offset: 0xE8
	private StringBuilder 上丒一丂丏丂丕业七; //Field offset: 0xF0
	private string 丝丗丛不丐丏七上丏; //Field offset: 0xF8

	public Material 丂丄且丆丘三东三不
	{
		 get { } //Length: 8
	}

	public int 丅丟业丆不一丆且世
	{
		 get { } //Length: 7
		 set { } //Length: 150
	}

	public static 丞丛与丝丒丆上丘不<UIDrawCall> 丆丈丞上丑世上丐丌
	{
		 get { } //Length: 79
	}

	public Transform 丌丙下丆业丒且一丄
	{
		 get { } //Length: 136
	}

	public int 丒且业丆丕丈丟丂丈
	{
		 get { } //Length: 133
		 set { } //Length: 255
	}

	public bool 且三丅下丈不丆专丝
	{
		 get { } //Length: 11
	}

	[Obsolete("Use UIDrawCall.activeList")]
	public static 丞丛与丝丒丆上丘不<UIDrawCall> 且不世丌丄丘丁丄丈
	{
		 get { } //Length: 78
	}

	public static 丞丛与丝丒丆上丘不<UIDrawCall> 世丄丏丏丑丑丌丆与
	{
		 get { } //Length: 78
	}

	public int 丘丑丐丈丟丌丂一专
	{
		 get { } //Length: 137
	}

	public int 丙丌东丐丏丅丒丗七
	{
		 get { } //Length: 116
	}

	public Texture 丛七丁三丞丛不三专
	{
		 get { } //Length: 8
		 set { } //Length: 210
	}

	public Shader 丛三丂一丄丕丙三丙
	{
		 get { } //Length: 8
		 set { } //Length: 231
	}

	public Texture 丛丐丝丁丏丆且丌不
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public Material 丛丝与丒丛丂丘三丑
	{
		 get { } //Length: 5
		 set { } //Length: 131
	}

	private static UIDrawCall() { }

	public UIDrawCall() { }

	private void Awake() { }

	public static void ClearAll() { }

	public static int Count(UIPanel 三丄上丁丛七丝丄丛) { }

	public static UIDrawCall Create(UIPanel 三丄上丁丛七丝丄丛, Material 万东专世七业与丞七, Texture 丁东丆丐万丌丅丝且, Shader 丛三丂一丄丕丙三丙, Texture 上丁丐丈丞七丕万丛) { }

	public static void Destroy(UIDrawCall 丆东不丁丁丐丈上丕) { }

	public static 丞丛与丝丒丆上丘不<UIDrawCall> get_activeList() { }

	public Material get_baseMaterial() { }

	public Transform get_cachedTransform() { }

	public Material get_dynamicMaterial() { }

	public int get_finalRenderQueue() { }

	public static 丞丛与丝丒丆上丘不<UIDrawCall> get_inactiveList() { }

	public bool get_isClipped() { }

	public static 丞丛与丝丒丆上丘不<UIDrawCall> get_list() { }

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

	public void set_baseMaterial(Material 丞丟丟上七丗不下丐) { }

	public void set_mainTexture(Texture 丞丟丟上七丗不下丐) { }

	public void set_maskTexture(Texture 丞丟丟上七丗不下丐) { }

	public void set_renderQueue(int 丞丟丟上七丗不下丐) { }

	public void set_shader(Shader 丞丟丟上七丗不下丐) { }

	public void set_sortingOrder(int 丞丟丟上七丗不下丐) { }

	public void UpdateGeometry(int 七上丈下丟上丙丆业) { }

	private void 七丅丞丐丌东丘丞丅() { }

	private Material 丆丄丌丄世且与丟与() { }

	private void 丈一上丑万丙三丅丕() { }

	private void 丏专丞世丒上一下丈() { }

	private static UIDrawCall 世丄丅丄七三不丅且(string 丐下丄丆丏世丁一一, UIPanel 丌丘上丘丒丂丈三丁, Material 万东专世七业与丞七, Texture 丁东丆丐万丌丅丝且, Shader 丛三丂一丄丕丙三丙, Texture 上丁丐丈丞七丕万丛) { }

	private static UIDrawCall 世丄丅丄七三不丅且(string 丐下丄丆丏世丁一一) { }

	private void 丘不丗丕丞丕丕丗丗(int 丏丛七专三丕丆世一, Vector4 丙丁三三丘万丞专专, Vector2 丁东丌世丁丌与东丁, float 丞万丐丏万世下丅丕) { }

	private Int32[] 丞丟丅丅下万丒丛丗(int 三且丆丁不下且丝丝, int 与丞丕且万丂世丅丐) { }

	private void 丟万丞丐丂且丈丅一() { }

}
