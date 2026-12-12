//Type is in global namespace

public class MiniMapController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 不丛丆且丘丗丘专丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MiniMapController <>4__this; //Field offset: 0x20
		public Transform playerIcon; //Field offset: 0x28
		public float scaleSpeed; //Field offset: 0x30
		public float maxScale; //Field offset: 0x34
		private float <scale>5__2; //Field offset: 0x38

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
		public 不丛丆且丘丗丘专丐(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 且丞丙丅丌丑丞丙丏
	{
		public Int32[] types; //Field offset: 0x10

		public 且丞丙丅丌丑丞丙丏() { }

		internal bool 丛丑一丈丒不丐丗丘(NJGMapItem mapItem) { }

	}

	private const float 与下丈三世丐丁丕丌; //Field offset: 0x0
	private const float 丅丒丕丞丗且上丐丐; //Field offset: 0x0
	private const float 丏丒丕业与丝与与丅; //Field offset: 0x0
	private static readonly int 丂丆丘丟专下丐丁丕; //Field offset: 0x0
	private const float 万业万丐且且丞一丟; //Field offset: 0x0
	private static readonly int 丗与丟丙专下一丘丈; //Field offset: 0x4
	private static readonly int 且丆丂专丌一丌丒上; //Field offset: 0x8
	[SerializeField]
	private NJGMap mapInstance; //Field offset: 0x20
	[Header("MiniMap Base")]
	[SerializeField]
	private UIWidget miniMapWidget; //Field offset: 0x28
	[SerializeField]
	private UISprite miniMapSpriteRenderQueue; //Field offset: 0x30
	[SerializeField]
	private UISprite miniMapSafePathSpriteRenderQueue; //Field offset: 0x38
	[SerializeField]
	private UISprite miniMapDangerPathSpriteRenderQueue; //Field offset: 0x40
	[SerializeField]
	private UISprite miniMapShuttlePathSpriteRenderQueue; //Field offset: 0x48
	[Header("WorldMap Base")]
	[SerializeField]
	private UIWidget worldMapWidget; //Field offset: 0x50
	[SerializeField]
	private UISprite worldMapSpriteRenderQueue; //Field offset: 0x58
	[SerializeField]
	private UISprite worldMapSafePathSpriteRenderQueue; //Field offset: 0x60
	[SerializeField]
	private UISprite worldMapDangerPathSpriteRenderQueue; //Field offset: 0x68
	[SerializeField]
	private UISprite worldMapShuttlePathSpriteRenderQueue; //Field offset: 0x70
	[Header("Safe Paths")]
	[SerializeField]
	private LineRenderer miniMapSafePathRenderer; //Field offset: 0x78
	[SerializeField]
	private LineRenderer worldMapSafePathRenderer; //Field offset: 0x80
	[Header("Danger Paths")]
	[SerializeField]
	private LineRenderer miniMapDangerPathRenderer; //Field offset: 0x88
	[SerializeField]
	private LineRenderer worldMapDangerPathRenderer; //Field offset: 0x90
	[Header("Shuttle Paths")]
	[SerializeField]
	private LineRenderer miniMapShuttlePathRenderer; //Field offset: 0x98
	[SerializeField]
	private LineRenderer worldMapShuttlePathRenderer; //Field offset: 0xA0
	[Header("MiniMap Texts")]
	[SerializeField]
	private UILabel miniMapTextLabelBase; //Field offset: 0xA8
	[SerializeField]
	private UIPanel miniMapTextsPanel; //Field offset: 0xB0
	[SerializeField]
	private Transform miniMapTextsRoot; //Field offset: 0xB8
	[Header("WorldMap Texts")]
	[SerializeField]
	private UILabel worldMapTextLabelBase; //Field offset: 0xC0
	[SerializeField]
	private UIPanel worldMapTextsPanel; //Field offset: 0xC8
	[SerializeField]
	private Transform worldMapTextsRoot; //Field offset: 0xD0
	[Header("Map Misc")]
	[SerializeField]
	private bool TextsUnderIcons; //Field offset: 0xD8
	[SerializeField]
	private AnimationCurve safeZoneBorderWidth; //Field offset: 0xE0
	[SerializeField]
	private AudioClip setMarkerSound; //Field offset: 0xE8
	private IDisposable 下丈下丅丑丑丏丞丈; //Field offset: 0xF0
	private UIPanel 丑丁丑丂丁丑七丑且; //Field offset: 0xF8
	private Vector4 七丈世丄一上三丒丞; //Field offset: 0x100
	private Vector4 三专下丞丌万下丐一; //Field offset: 0x110
	private Vector3 丙丂丕丛丟丁上万丈; //Field offset: 0x120
	private Vector3 世丏三丑丛一丞丈专; //Field offset: 0x12C
	private int 丑东丈下上不世与丞; //Field offset: 0x138
	private bool 丂丌与七上丛三丌丒; //Field offset: 0x13C
	private Coroutine 东丞丂世丐东丄丁七; //Field offset: 0x140

	private float 丏三不七一丙万丝丕
	{
		private get { } //Length: 189
	}

	public bool 专七丁丛丗丟丄世东
	{
		 get { } //Length: 8
	}

	private static MiniMapController() { }

	public MiniMapController() { }

	public NJGMapItem AddMiniMapIcon(GameObject 不丂丛丄丒业专丑丗, int 丞三万丂三世丐丞上) { }

	private void Awake() { }

	public bool get_isWorldMapOpened() { }

	public void OnWorldMapTap(Vector2 丁丂丆丗且丂丘东丁) { }

	public void PlayMapMarkerTapSound() { }

	public void RemoveMiniMapIcon(GameObject 不丂丛丄丒业专丑丗) { }

	public void ScrollWorldMap(Vector2 万东七丌三下丏一丘) { }

	public void SetMiniMapTarget(GameObject 不丂丛丄丒业专丑丗) { }

	public void ShowWorldMap(bool 专丙丏丒不三三三与, bool 与且丂丟丐丅下不下 = false, bool 且且丆丒丆丞丗丂丝 = false) { }

	private void Start() { }

	public void U_MiniMapClick() { }

	public void U_WorlMapCloseClick() { }

	private void Update() { }

	public void ZoomWorldMap(float 东丘丞丙三丙丘丏丟) { }

	internal UIMapIconBase[] 丄丌丒三丂上下丗丌(Int32[] 丈一丅世丕不东万丄) { }

	private void 丅下一下丁丒业丂丌() { }

	[IteratorStateMachine(typeof(不丛丆且丘丗丘专丐))]
	private IEnumerator 万业丈丂不丕东丙且(Transform 丅丛丘丈上丅一丙万, float 丈丈丌丗丘世丄丏一, float 丆不下与丌丘丈丏一) { }

	private void 丈万万丄丑且丒丁一() { }

	private void 不下一丄丈与丑上丗(Transform 七业业丞丒丁下丁且, float 丏上丗七丙丈下丑上) { }

	internal void 与丄专七丒与丅上丟(GameObject 丒丘丙丘丏丒丕丒丐, int 丐丄丈业丆七丆不丕) { }

	private void 丏丟不丄下东下丅丈() { }

	private float 专丑丑丑丗业且丏丗() { }

	private void 世业丅业三丘丗丛丝(LineRenderer 与丅丒丑东丕丄丐七, UIMapBase 丐且丈丑丏丌专丂不) { }

	private UIMapIconBase 丘丑丁东不七丑七丞(int 丞丟丙丅下万丒丙七) { }

	private void 丘丞且业丕丟上丗丁() { }

	private void 丙丅丘与丝丅丛丌丅() { }

	private void 丙三万丙丂专世万丛(LineRenderer 与丅丒丑东丕丄丐七, UIMapBase 丐且丈丑丏丌专丂不) { }

	private void 业业丄七且且丟丛丝(Vector3 不丘一丑丑丒丝丙丕, float 丏世专丄丙三丆丙业, Vector3 丄丏丏丈丞丄丁丟七, float 东丟三且丌丏七丏丐) { }

	private bool 丛上丝丂万下业丅丌(Vector2 丁丂丆丗且丂丘东丁, Vector2 下丑世万丏丏世丅丞) { }

	private void 丟丑丈上丘丗三丞下(LineRenderer 与丅丒丑东丕丄丐七, UIMapBase 丐且丈丑丏丌专丂不) { }

}
