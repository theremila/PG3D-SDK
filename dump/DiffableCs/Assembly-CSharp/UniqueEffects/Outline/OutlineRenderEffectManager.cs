namespace UniqueEffects.Outline;

[DisallowMultipleComponent]
public sealed class OutlineRenderEffectManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 下丈业丒不丑丁一三 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 下丈业丒不丑丁一三(int <>1__state) { }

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

	internal enum 丒丏丐丛丌不丌与与 : int
	{
		Alpha = 0,
		Premultiplied = 1,
		Additive = 2,
		Multiplicative = 3,
	}

	internal enum 丛丁丞丌丗丕丝丘东 : int
	{
		Kawase = 0,
		Gaussian = 1,
		Bilateral = 2,
	}

	private const string 七丐丝丐上丒不世丕; //Field offset: 0x0
	private static readonly HashSet<OutlineEffectComponent> 丆丒丌专世丙上七丄; //Field offset: 0x0
	private const string 业丌丂丘丌七丘七世; //Field offset: 0x0
	private const int 丄丙丈下丐七丙丞万; //Field offset: 0x0
	private const int 丘丞丟丈丟七丌七丆; //Field offset: 0x0
	private const int 丐丒丗七业丟丞且丅; //Field offset: 0x0
	private const int 丛丗丞七丝丕东专一; //Field offset: 0x0
	private const int 世不万不丞丈东丒丞; //Field offset: 0x0
	private const int 下丄不上业丏丒丄三; //Field offset: 0x0
	private const int 丕丟三丟世丂丑丅万; //Field offset: 0x0
	private const string 世上万东上丄上与一; //Field offset: 0x0
	private const float 丙专世丄丆丕上丘丝; //Field offset: 0x0
	private const string 且丐丘丞且丅丑业丌; //Field offset: 0x0
	private const string 业丗万丛丏业丛丞三; //Field offset: 0x0
	private const string 且一且万丏不丈丟丌; //Field offset: 0x0
	private static readonly HashSet<CharacterDepthPrepassComponent> 丅丒世专丁丅丂不业; //Field offset: 0x8
	private static readonly HashSet<Mesh> 丑上万业业东丙丕东; //Field offset: 0x10
	private static readonly HashSet<Mesh> 且上丄专丆丞三丘丞; //Field offset: 0x18
	private static readonly Dictionary<SkinnedMeshRenderer, Mesh> 三业丞丒丆东东东丕; //Field offset: 0x20
	private static readonly List<SkinnedMeshRenderer> 专世上专丆丘丕万丁; //Field offset: 0x28
	private static readonly int 丕且上不丗丁三与丗; //Field offset: 0x30
	private static readonly int 丈七丐丏上丏丐丙一; //Field offset: 0x34
	private static readonly int 且业丅丅丁丏世丏东; //Field offset: 0x38
	private static readonly int 丒上丁上丕不上丏丘; //Field offset: 0x3C
	private static readonly int 丗丂世世丙丟下丁与; //Field offset: 0x40
	private static readonly int 世丄专且世丒丏丟专; //Field offset: 0x44
	private static readonly int 丂丘不丁丆不下丛三; //Field offset: 0x48
	private static readonly int 丙丄世七丈万丐丌不; //Field offset: 0x4C
	private static readonly int 东丕丌丏万东丞专丕; //Field offset: 0x50
	private static readonly int 下丘丌三不丙业丕丑; //Field offset: 0x54
	private static readonly int 上上丒业丑丘丕七万; //Field offset: 0x58
	private static readonly int 不丌丂丅一与丏丏七; //Field offset: 0x5C
	private static readonly int 世下丑丗丘丕丝丏丅; //Field offset: 0x60
	private static readonly int 且丂不上上万丏丕丄; //Field offset: 0x64
	private static readonly int 丝丄世丒业丅下下不; //Field offset: 0x68
	private static Camera[] 丈丈丈下与丟丞丈与; //Field offset: 0x70
	private static int 丌丝丞上丆丕上丐一; //Field offset: 0x78
	private static OutlineRenderEffectManager 下万丝丛业丁一丕丁; //Field offset: 0x80
	private static bool 一丝丕七丏丈丒丌丅; //Field offset: 0x88
	private static bool 且专不丗丞世一丈丘; //Field offset: 0x89
	private static float 不丛丏丁丏丗一一丕; //Field offset: 0x8C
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
	private 丛丁丞丌丗丕丝丘东 blurMode; //Field offset: 0x38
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
	private 丒丏丐丛丌不丌与与 finalBlendMode; //Field offset: 0x68
	[SerializeField]
	private bool debugLogging; //Field offset: 0x6C
	private readonly Dictionary<OutlineEffectComponent, Material> 且世丟丒业丄丆丗与; //Field offset: 0x70
	private Camera 丙东专且且七业世丞; //Field offset: 0x78
	private CommandBuffer 业不丆丆丙丈下专七; //Field offset: 0x80
	private RenderTexture 丞丕业专丛且丑业丄; //Field offset: 0x88
	private Material 专丁丗丁丑万下丝丕; //Field offset: 0x90
	private Material 丙万丞丏丐且丌丂丅; //Field offset: 0x98
	private Material 世下丘下丘下且丁丄; //Field offset: 0xA0
	private Material 丁业丌丗丆丘世丙丐; //Field offset: 0xA8
	private OutlineRenderEffectCameraHook 丂丄七三且丕丐丝东; //Field offset: 0xB0
	private int 专一万丞且世业三一; //Field offset: 0xB8
	private int 一丒丂三丛丏世丒丑; //Field offset: 0xBC
	private int 丈丁丂丆业丝丁丕丆; //Field offset: 0xC0
	private readonly Dictionary<String, String> 且丑丛业丗下业丘业; //Field offset: 0xC8
	private readonly HashSet<OutlineEffectComponent> 丙世丁东丝世世东且; //Field offset: 0xD0
	private Coroutine 丕东一专丏丌丗万丁; //Field offset: 0xD8
	private int 丄丟丒且丙下丙东丝; //Field offset: 0xE0

	internal static bool 七七丐三丆万且世业
	{
		internal get { } //Length: 706
	}

	private static int 丈丁丛丁丅丕下上世
	{
		private get { } //Length: 229
	}

	public static OutlineRenderEffectManager 丒丘丆丒丟丕万东东
	{
		 get { } //Length: 585
	}

	private static OutlineRenderEffectManager() { }

	public OutlineRenderEffectManager() { }

	public static void BindSkinnedMesh(SkinnedMeshRenderer 丂且上丘业上不丌丟, Mesh 且上万丁丙丌丘且一) { }

	public static OutlineRenderEffectManager get_Instance() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public static bool PrepareOutlineNormals(Mesh 且上万丁丙丌丘且一) { }

	public static void PrepareOutlineNormals(Renderer 丂且上丘业上不丌丟) { }

	public static void PrepareOutlineNormals(OutlineEffectComponent 丙丙东丅丈丐丆丞与) { }

	public static void Register(OutlineEffectComponent 丙丙东丅丈丐丆丞与) { }

	public static void RegisterDepthPrepass(CharacterDepthPrepassComponent 丙丙东丅丈丐丆丞与) { }

	public static void SetDirty() { }

	public static void Unregister(OutlineEffectComponent 丙丙东丅丈丐丆丞与) { }

	public static void UnregisterDepthPrepass(CharacterDepthPrepassComponent 丙丙东丅丈丐丆丞与) { }

	private void Update() { }

	private RenderTexture 丁丂丒丁丙七丂丞丐() { }

	private Camera 丁丂丗丐不丆丝丘丐() { }

	private static void 丁丙丄丅丈丆丂丂丒() { }

	private static bool 丂丆东下丘丞丁丛东(Camera 丂与世与丛丁丂三不) { }

	private static void 丂三七万丌丝丟下丐() { }

	private bool 丂专业丁上上且丆且(OutlineEffectComponent 丙丙东丅丈丐丆丞与) { }

	private void 丂世丗万一丞与万丕() { }

	private void 七三丟万丄下丐丕丙() { }

	private void 丄丑丅丏丁丌下万丙() { }

	private void 丄丕东与且丙丝不丞() { }

	internal static bool 丄丙与丈丂专下专丄() { }

	private void 丅丂专丟丑丟与不不() { }

	private static void 丅三丅丈丄一丒且丟(out int 丘且丝丘丕三一世上, out int 七丁丗丄丙东丁丂丂) { }

	private static bool 丅丌专万丛丝与丐丏(Camera 上丒丕三丛一丐丕东, Camera 丙万丞丒专三丒专丙) { }

	private void 丅丏丈丘丗三丂七丘() { }

	private static string 丆不丅丁丘三丅一丆(object 且丄丐丄丒丌东丙万) { }

	private static int 万与丛东丛丐丝丅丞() { }

	[IteratorStateMachine(typeof(下丈业丒不丑丁一三))]
	private IEnumerator 万专丁三世七东丛丒() { }

	private void 万丞丂七丐丒丈丂三(string 丗丁丈丒丕三丗东丅) { }

	private RenderTexture 万丟丞不丙丑业一丁(int 丂丞丆丘丐万业丗业, bool 世丟丆丄且东七不一, out RenderTexture 世下丗丒不丕世丕丂) { }

	private static bool 丈丙上丙不丗丘丂丅(Camera 丂与世与丛丁丂三不) { }

	private void 三丄业万丕丛丞丁丁() { }

	private static void 三丐与丂丆丏且万丙(SkinnedMeshRenderer 丂且上丘业上不丌丟, Mesh 且上万丁丙丌丘且一) { }

	private void 三丝丂丟业三万下丛() { }

	private void 上东丑下丝与且丟丅(float 丙丏丅一丐世业丒丆) { }

	private static int 下与且专丒丄丒丂与(Camera 丂与世与丛丁丂三不) { }

	private static int 下丏三七丗丂丐丝丛(Renderer 丂且上丘业上不丌丟) { }

	private void 下丝丈丞丁丕一专丒() { }

	private static Mesh 丌七丅丝丁丄业七东(Renderer 丂且上丘业上不丌丟) { }

	private Material 丌丈丕丄上东丕万丑(OutlineEffectComponent 丙丙东丅丈丐丆丞与) { }

	private RenderTexture 丌与世丘下丞七下丝(out RenderTexture 世下丗丒不丕世丕丂) { }

	private static bool 不三不专丅丞丑世丗() { }

	private void 不丙与且丆丑丘丙丄(OutlineEffectComponent 丙丙东丅丈丐丆丞与) { }

	private void 与丟上丌业丝丒三世() { }

	private static Material 丏专丞世丒上一下丈(string 丘七七七丙与一一丂) { }

	private static bool 丏丟与世丐下丝万万(Camera 丂与世与丛丁丂三不) { }

	private void 丐且丑丏丑丒专丞丌() { }

	private static RenderTextureDescriptor 丑丁丒丒丅丁世丘且(int 丘丒下丛丒丂丅丄丐, int 丂丈丛世丒丟丐一不) { }

	private void 丒丄丑丒一七丘三下() { }

	private static bool 丒丝丏与丗丈丅一上(OutlineEffectComponent 丙丙东丅丈丐丆丞与) { }

	private RenderTexture 专下丏丘丁业丆七丕(out RenderTexture 世下丗丒不丕世丕丂) { }

	private void 专丏丞且丆不丅丒丐(Material 丒丐丘丞七丅丁丙丛) { }

	private void 专丟丅七下丈丑东丈(Renderer 丂且上丘业上不丌丟, Material 丒丐丘丞七丅丁丙丛) { }

	private static void 丗丙丑且与上丞一专() { }

	internal void 丗丝业丝丅丕丒丄七(OutlineRenderEffectCameraHook 丁丞下丌万丏丝专丕, Camera 丝丆丅丄丆丌丕一丁) { }

	private void 且丞丘万专丘丒与世(Material 丒丐丘丞七丅丁丙丛) { }

	private void 丘七上七丌丞丅丌丌() { }

	private static Camera 丙下丄东丆丛丕丐且() { }

	private void 丙丗丗丝三丁丂丟世() { }

	private static string 业七丑丌丄丄与丅且(Camera 丂与世与丛丁丂三不) { }

	private static float 丛丑七不丄丘世世三(OutlineEffectComponent 丙丙东丅丈丐丆丞与, Vector3 丞东一万与七丁世丝) { }

	private bool 丛丕丘丄丅丞上东丌() { }

	private void 东七丙丘丒丞一不丛() { }

	internal void 丝丛丅一下丘上三丄(OutlineRenderEffectCameraHook 丁丞下丌万丏丝专丕, Camera 丝丆丅丄丆丌丕一丁, RenderTexture 与七万丘且上丅丘丌, RenderTexture 丛七丘丕三三下丐东) { }

	private static void 丝丛丅三丙丝丑世与(object 且丄丐丄丒丌东丙万) { }

	private RenderTexture 丞万丂丘丕丕东丆且(out RenderTexture 世下丗丒不丕世丕丂) { }

	private void 丟丒且丗业业丕丒丝() { }

}
