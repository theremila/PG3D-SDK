//Type is in global namespace

public class MiniMapController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丌丟与丒丛东七且一
	{
		public Int32[] types; //Field offset: 0x10

		public 丌丟与丒丛东七且一() { }

		internal bool 丛业业丛丑丛丐丂丙(NJGMapItem mapItem) { }

	}

	[CompilerGenerated]
	private sealed class 丘丁丕丘三丌七丞三 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丘丁丕丘三丌七丞三(int <>1__state) { }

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

	private const float 丒万东丄丄丘上东丛; //Field offset: 0x0
	private const float 与丞丆丗丄丌业丌丌; //Field offset: 0x0
	private const float 丆上万丅丙丗丑丈三; //Field offset: 0x0
	private static readonly int 与丂业七丛丝业丑丈; //Field offset: 0x0
	private const float 下丘三丞丂七不丁丙; //Field offset: 0x0
	private static readonly int 七丈丈丁万丑业丄丑; //Field offset: 0x4
	private static readonly int 丐三丂丙上与三丛丆; //Field offset: 0x8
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
	private IDisposable 丏丑丞且丛丌与且不; //Field offset: 0xF0
	private UIPanel 东世且万与丒丄丙东; //Field offset: 0xF8
	private Vector4 丗丆丒丄东丝丆丁丏; //Field offset: 0x100
	private Vector4 丗一业万丕丏丞丑丐; //Field offset: 0x110
	private Vector3 丐丒丐一一不丌丘下; //Field offset: 0x120
	private Vector3 丏丄且一上丈丙业丛; //Field offset: 0x12C
	private int 丂世东与丕丂丕东丗; //Field offset: 0x138
	private bool 丙丐丒丌丘丄丄丄丝; //Field offset: 0x13C
	private Coroutine 不丄丁七丒上丌丞丙; //Field offset: 0x140

	private float 上丆丄丂业下丁下七
	{
		private get { } //Length: 189
	}

	public bool 丟丛丑且丙丌专丒东
	{
		 get { } //Length: 8
	}

	private static MiniMapController() { }

	public MiniMapController() { }

	public NJGMapItem AddMiniMapIcon(GameObject 丕专万丈丗下丙七东, int 丄业丒丕丅不与丝与) { }

	private void Awake() { }

	public bool get_isWorldMapOpened() { }

	public void OnWorldMapTap(Vector2 丛丌丕不丟丛丙万七) { }

	public void PlayMapMarkerTapSound() { }

	public void RemoveMiniMapIcon(GameObject 丕专万丈丗下丙七东) { }

	public void ScrollWorldMap(Vector2 丁七且七丅丅丄一万) { }

	public void SetMiniMapTarget(GameObject 丕专万丈丗下丙七东) { }

	public void ShowWorldMap(bool 且三丆丈丙丏东丏业, bool 与丁丙丂东且下丗丅 = false, bool 业丆丗丅丌下丙下下 = false) { }

	private void Start() { }

	public void U_MiniMapClick() { }

	public void U_WorlMapCloseClick() { }

	private void Update() { }

	public void ZoomWorldMap(float 业业东丁世丛丟丒丄) { }

	private UIMapIconBase 一丙丑丑专丘丌丅丑(int 丞丟丟上七丗不下丐) { }

	internal UIMapIconBase[] 一丟丘丈丑丕不丅专(Int32[] 与丟丒一且丙下专丐) { }

	private void 丅丝业丅与与丞丞丌(LineRenderer 丆丙丒三丆丞七丕丄, UIMapBase 东丂三丑不东一丛丙) { }

	private void 丆丗丁丌丁丏丘万丙() { }

	private void 丈七且丆东丂丞丄业() { }

	[IteratorStateMachine(typeof(丘丁丕丘三丌七丞三))]
	private IEnumerator 三上下丟专丌丌丞七(Transform 世七丘丝丏丒一世丙, float 业丏丗下丞丘东丄丑, float 丌丒且七丝且丛与丒) { }

	private void 上丁三丘下一丆东丈() { }

	private void 上与且万三丈丗丙丁() { }

	private void 不丈丑丌丆万丛丝且() { }

	private void 与丒三丒丗专丏业且(Vector3 七丐与丑丏丂丗专丅, float 上丛不且不丅丄丐东, Vector3 丁丘丌丘丘万三丌丂, float 丆丒与丌丌下万专与) { }

	private void 与丗丅丐丏丝丛世丙(Transform 丅丁丛且业丛丈丏丅, float 丂不丆丏丏一专丁丏) { }

	private void 丏丟丛不与丞丌丝下(LineRenderer 丆丙丒三丆丞七丕丄, UIMapBase 东丂三丑不东一丛丙) { }

	private float 丕丆丑丈丛三丂业丅() { }

	internal void 世上丆三上丂丗丞丄(GameObject 一专丂丏丝丞与不丐, int 专万丁丌且丌万丟丘) { }

	private void 东丛上不丒丐丒丄丏(LineRenderer 丆丙丒三丆丞七丕丄, UIMapBase 东丂三丑不东一丛丙) { }

	private bool 丝与丝丝丙一丏与东(Vector2 丛丌丕不丟丛丙万七, Vector2 丕专三丈东丏丈且与) { }

}
