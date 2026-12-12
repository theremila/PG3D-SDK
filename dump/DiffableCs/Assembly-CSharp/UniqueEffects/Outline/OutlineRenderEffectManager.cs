namespace UniqueEffects.Outline;

[DisallowMultipleComponent]
public sealed class OutlineRenderEffectManager : MonoBehaviour
{
	internal enum 三一丐丑丟丙专万丛 : int
	{
		Alpha = 0,
		Premultiplied = 1,
		Additive = 2,
		Multiplicative = 3,
	}

	internal enum 丒七三丌世丆七丏丅 : int
	{
		Kawase = 0,
		Gaussian = 1,
		Bilateral = 2,
	}

	[CompilerGenerated]
	private sealed class 丞丑且丟业专丛三丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OutlineRenderEffectManager <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丞丑且丟业专丛三丏(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private const string 丘不上下丅丘下丕上; //Field offset: 0x0
	private static readonly HashSet<OutlineEffectComponent> 丘三七上业三业丝丂; //Field offset: 0x0
	private const string 丄万丅丐七万丒丐丟; //Field offset: 0x0
	private const int 丗一万丁丏丅丅三不; //Field offset: 0x0
	private const int 上丈三三且万丘丏世; //Field offset: 0x0
	private const int 丗上世丛世丙下世丘; //Field offset: 0x0
	private const int 丆且丑不丂丅丕丑丏; //Field offset: 0x0
	private const int 丘丒七丄丅业丄丌与; //Field offset: 0x0
	private const int 三上丁丄丄七与丕丈; //Field offset: 0x0
	private const int 丁上丘丏丌世且丒且; //Field offset: 0x0
	private const string 一世丗丈业东七丗丞; //Field offset: 0x0
	private const float 丈丕丕丛丑不不七一; //Field offset: 0x0
	private const string 一业世丄业丂与且专; //Field offset: 0x0
	private const string 丕丂丟万丁丝丐专下; //Field offset: 0x0
	private const string 七丅丒且丐丞丈丛世; //Field offset: 0x0
	private static readonly HashSet<CharacterDepthPrepassComponent> 丝一丒一丈东丕丏丞; //Field offset: 0x8
	private static readonly HashSet<Mesh> 世专丏东丆一丆世丌; //Field offset: 0x10
	private static readonly HashSet<Mesh> 三丝丘下丂三与丕专; //Field offset: 0x18
	private static readonly Dictionary<SkinnedMeshRenderer, Mesh> 专丐丝与丑丁下不丒; //Field offset: 0x20
	private static readonly List<SkinnedMeshRenderer> 丌丝东丛丌丞丅丄丆; //Field offset: 0x28
	private static readonly int 下丛上与世丌丈世丛; //Field offset: 0x30
	private static readonly int 上业业丁丈丛丐专丙; //Field offset: 0x34
	private static readonly int 丆丏三丟丁上东与丈; //Field offset: 0x38
	private static readonly int 业下丟丛丄三上丄下; //Field offset: 0x3C
	private static readonly int 专丒东七七一丟丞三; //Field offset: 0x40
	private static readonly int 丝丁七丆丌下丄与三; //Field offset: 0x44
	private static readonly int 丈丈丆丘与业丑丄丆; //Field offset: 0x48
	private static readonly int 丄世丁丘丕丌丌丒东; //Field offset: 0x4C
	private static readonly int 一丘丞丁下丕丅与万; //Field offset: 0x50
	private static readonly int 丆丞丌丈丘世万丟丏; //Field offset: 0x54
	private static readonly int 丗万业丅丄丛丅丗丁; //Field offset: 0x58
	private static readonly int 丝丆上下丟丏七丟丁; //Field offset: 0x5C
	private static readonly int 丕丈丒一丐上专下丂; //Field offset: 0x60
	private static readonly int 丞丟丗丒丙丄丕丅丐; //Field offset: 0x64
	private static readonly int 丙丐三丂不丗七世下; //Field offset: 0x68
	private static Camera[] 下丌丌丙丏上丆丙丁; //Field offset: 0x70
	private static int 万丒丆丕丈丕七三丝; //Field offset: 0x78
	private static OutlineRenderEffectManager 上业三三专丝世业世; //Field offset: 0x80
	private static bool 七世专不丆世丑与丛; //Field offset: 0x88
	private static bool 七丞丁上丕丅不世上; //Field offset: 0x89
	private static float 丝丛丂七丐丒丒丈丐; //Field offset: 0x8C
	[Header("Outline")]
	[SerializeField]
	private float minOffset; //Field offset: 0x20
	[SerializeField]
	private float maxOffset; //Field offset: 0x24
	[SerializeField]
	private float minDistance; //Field offset: 0x28
	[SerializeField]
	private float maxDistance; //Field offset: 0x2C
	[Range(1, 4)]
	[SerializeField]
	private int downsample; //Field offset: 0x30
	[Range(0, 8)]
	[SerializeField]
	private int blurIterations; //Field offset: 0x34
	[SerializeField]
	private 丒七三丌世丆七丏丅 blurMode; //Field offset: 0x38
	[FormerlySerializedAs("blurOffset")]
	[SerializeField]
	private float minBlurOffset; //Field offset: 0x3C
	[SerializeField]
	private bool blurOffsetByDistance; //Field offset: 0x40
	[SerializeField]
	private float maxBlurOffset; //Field offset: 0x44
	[SerializeField]
	private float blurMinDistance; //Field offset: 0x48
	[SerializeField]
	private float blurMaxDistance; //Field offset: 0x4C
	[SerializeField]
	private bool separateBlurPasses; //Field offset: 0x50
	[SerializeField]
	private float bilateralDepthThreshold; //Field offset: 0x54
	[SerializeField]
	private float intensity; //Field offset: 0x58
	[Header("Near Camera Cull")]
	[SerializeField]
	private bool hideNearCamera; //Field offset: 0x5C
	[Min(0)]
	[SerializeField]
	private float hideDistance; //Field offset: 0x60
	[Min(0)]
	[SerializeField]
	private float showDistance; //Field offset: 0x64
	[SerializeField]
	private 三一丐丑丟丙专万丛 finalBlendMode; //Field offset: 0x68
	[SerializeField]
	private bool debugLogging; //Field offset: 0x6C
	private readonly Dictionary<OutlineEffectComponent, Material> 丛下与丏东丑丄丆丙; //Field offset: 0x70
	private Camera 与业丏丑三且不丞七; //Field offset: 0x78
	private CommandBuffer 丝丛丌丐丐丅丈且丟; //Field offset: 0x80
	private RenderTexture 丈与丙丙上东丄丑七; //Field offset: 0x88
	private Material 丌丘丛一丄下丞七丂; //Field offset: 0x90
	private Material 下丞丆七丌业丕丞丙; //Field offset: 0x98
	private Material 丌丑三下丞业丗万东; //Field offset: 0xA0
	private Material 且万七丗丌丛丞丝且; //Field offset: 0xA8
	private OutlineRenderEffectCameraHook 丆丕丙丒丗丁丈丘丝; //Field offset: 0xB0
	private int 丐丘丛世丏万万丒丐; //Field offset: 0xB8
	private int 东丂七丞一三丆三丙; //Field offset: 0xBC
	private int 丒七丈七万丄丑丄三; //Field offset: 0xC0
	private readonly Dictionary<String, String> 七三丛世丂丒东丞丑; //Field offset: 0xC8
	private readonly HashSet<OutlineEffectComponent> 业丏丐丁丟丘上世丁; //Field offset: 0xD0
	private Coroutine 上七丝丂丌丁丁丘丗; //Field offset: 0xD8
	private int 万东丐丕三且丑七下; //Field offset: 0xE0

	internal static bool 丆丝不世一七上东丛
	{
		internal get { } //Length: 706
	}

	public static OutlineRenderEffectManager 丑一三丏不丞上丅万
	{
		 get { } //Length: 585
	}

	private static int 丞丟丅上一七丕万三
	{
		private get { } //Length: 229
	}

	private static OutlineRenderEffectManager() { }

	public OutlineRenderEffectManager() { }

	public static void BindSkinnedMesh(SkinnedMeshRenderer 丌业丕丐三丒丙丕丕, Mesh 东万丄丐与下丈丅丁) { }

	public static OutlineRenderEffectManager get_Instance() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public static bool PrepareOutlineNormals(Mesh 东万丄丐与下丈丅丁) { }

	public static void PrepareOutlineNormals(Renderer 丌业丕丐三丒丙丕丕) { }

	public static void PrepareOutlineNormals(OutlineEffectComponent 丛一丞丏三丌丙丛丞) { }

	public static void Register(OutlineEffectComponent 丛一丞丏三丌丙丛丞) { }

	public static void RegisterDepthPrepass(CharacterDepthPrepassComponent 丛一丞丏三丌丙丛丞) { }

	public static void SetDirty() { }

	public static void Unregister(OutlineEffectComponent 丛一丞丏三丌丙丛丞) { }

	public static void UnregisterDepthPrepass(CharacterDepthPrepassComponent 丛一丞丏三丌丙丛丞) { }

	private void Update() { }

	private void 一七丆东丌丛丅且丕() { }

	private void 一三万丝不丐与丑七() { }

	private void 一东丆东丘丈东下一() { }

	private void 丂且丆上万丆丑世且() { }

	private RenderTexture 丂且下世丛丘丛专丄(out RenderTexture 且东丛世丛丄丏丘丏) { }

	private void 丂丟上业丏丂与下丞() { }

	private void 七七丘丏丄七丁丝上() { }

	private static RenderTextureDescriptor 七丕丞丑下丛丁丈丂(int 丗丅不丝万丝丂丁上, int 丟且丗与丙丛七丗万) { }

	private void 丅东丂下专丅东世丆() { }

	private static float 万与丞且与东丑丕丂(OutlineEffectComponent 丛一丞丏三丌丙丛丞, Vector3 业丅丞丛丄丒丅丆丗) { }

	internal void 万世丙丞上丁世上丐(OutlineRenderEffectCameraHook 丗七丗三丗世丞一专, Camera 丙丘丘七一丁丕七丁) { }

	private static void 丈七丒世三丗丒与七() { }

	private static int 丈上上丛丐丘丗丞丁() { }

	private void 丈不三丁丑下万一丝() { }

	private RenderTexture 丈世且丐业与下丞丕(out RenderTexture 且东丛世丛丄丏丘丏) { }

	private void 三丂丒丐丘世一丆万() { }

	private void 上上东丄丄丙丞七丑() { }

	private void 丌丟丌丂七万丑丝专(OutlineEffectComponent 丛一丞丏三丌丙丛丞) { }

	private void 不丝丂万丑丌丒丆丈() { }

	private void 与上丘丆丆丆丁丗丄() { }

	internal static bool 与丌丞丟丁丌丅丑丌() { }

	private void 丏丌专丄丙与丞丒丘(Material 丑业三丛丞丝丑丈三) { }

	internal void 丏专不且丙丐世丝丂(OutlineRenderEffectCameraHook 丗七丗三丗世丞一专, Camera 丙丘丘七一丁丕七丁, RenderTexture 丕万世丒专丄业不丝, RenderTexture 丁丆丞丒世一丂丐丄) { }

	private Camera 丏丗丞上丌丌丅丄下() { }

	private RenderTexture 丐丏丝与东丂丈丟丈() { }

	private static bool 丑一世一且东丗一业(Camera 专丅丌专三且专世下) { }

	private static bool 丑丁丁七下丑上丛专(Camera 专丅丌专三且专世下) { }

	private void 丑丏专且东丌且丑丆() { }

	private bool 丑丑与一丙丐一丛丛(OutlineEffectComponent 丛一丞丏三丌丙丛丞) { }

	private void 丑世不丅七七不东七() { }

	private static bool 丑东七丝下业东世丁(Camera 专丅丌专三且专世下) { }

	private bool 丒丄丟丏丘且丗下丁() { }

	private static bool 专丞丅丆下东一与丝() { }

	private static Camera 丗上丁丞业丙丒上丁() { }

	private void 且丌丕丅丅业下丟业(string 丒丕三丗七且丑丄且) { }

	private void 且丑万丅丕业丈丄东(Material 丑业三丛丞丝丑丈三) { }

	private static string 且丘七业下丐丆三丄(Camera 专丅丌专三且专世下) { }

	private RenderTexture 丕丒丝与丘东万丘东(int 专丄丂丁丐不世丛丏, bool 丛丂且上不丄丂丁丌, out RenderTexture 且东丛世丛丄丏丘丏) { }

	private void 丕专不丛丝丗世丆丗(Renderer 丌业丕丐三丒丙丕丕, Material 丑业三丛丞丝丑丈三) { }

	private static void 丕丟七丙一丘丂三丐(out int 丟丅丑且业七丛丛专, out int 丑丈三丛丙丅丟丑丛) { }

	private static void 世丐丈丅三丄一万三(object 丕世上丌丆丌丑丆且) { }

	private void 世丙丌下丒丝不东丈(float 三丗丈丐专上东丆丟) { }

	private static Mesh 世业与丅丈万与丟丆(Renderer 丌业丕丐三丒丙丕丕) { }

	[IteratorStateMachine(typeof(丞丑且丟业专丛三丏))]
	private IEnumerator 丘东不丌丁丅与丌不() { }

	private static string 丘丝世丁丅下丁丌与(object 丕世上丌丆丌丑丆且) { }

	private static bool 丙丅与丕丂业丐丏丑(Camera 丐不专丞丗丛丁丘丌, Camera 七丕不丛三丄丅丝七) { }

	private static Material 业丑不丏丗且七丞下(string 丒不丈七东东丑且上) { }

	private static void 业丕东七东丝丅丟三() { }

	private static int 东丂丙丈丛丗丒丏丆(Renderer 丌业丕丐三丒丙丕丕) { }

	private static void 东丕丘丞丌业丌丒丈() { }

	private RenderTexture 丝丄丐万与丈下丏丌(out RenderTexture 且东丛世丛丄丏丘丏) { }

	private static bool 丞上不丘丄业东丄丝(OutlineEffectComponent 丛一丞丏三丌丙丛丞) { }

	private static void 丞丌丞世万丟业专丝(SkinnedMeshRenderer 丌业丕丐三丒丙丕丕, Mesh 东万丄丐与下丈丅丁) { }

	private Material 丞专丕不东丘丆丝丐(OutlineEffectComponent 丛一丞丏三丌丙丛丞) { }

	private void 丟一丙且丌且丙丈丐() { }

	private void 丟下下丙东东不丗丅() { }

	private static int 丟丏下业且丕与丕丘(Camera 专丅丌专三且专世下) { }

}
