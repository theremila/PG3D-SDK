namespace NJG;

public abstract class UIMapBase : MonoBehaviour
{
	internal enum 与与丗丟下丌丟丙丛 : int
	{
		BottomLeft = 0,
		Left = 1,
		TopLeft = 2,
		Top = 3,
		TopRight = 4,
		Right = 5,
		BottomRight = 6,
		Bottom = 7,
		Center = 8,
	}

	[CompilerGenerated]
	private sealed class 丒专东丁丞丄丅丞七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIMapBase <>4__this; //Field offset: 0x20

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
		public 丒专东丁丞丄丅丞七(int <>1__state) { }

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

	internal sealed class 世一丛三丁且世丂丒 : MulticastDelegate
	{

		public 世一丛三丁且世丂丒(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	public 世一丛三丁且世丂丒 iconsUpdated; //Field offset: 0x20
	public 丈一万上丕丞丝丐丙 shaderType; //Field offset: 0x28
	public Texture maskTexture; //Field offset: 0x30
	public float mapBorderRadius; //Field offset: 0x38
	public Vector2 margin; //Field offset: 0x3C
	public 与与丗丟下丌丟丙丛 pivot; //Field offset: 0x44
	[SerializeField]
	protected float mBaseZoom; //Field offset: 0x48
	protected float 且丌与丙世七与丅三; //Field offset: 0x4C
	public float complexZoom; //Field offset: 0x50
	[SerializeField]
	public float scaleOnMovingFactor; //Field offset: 0x54
	[SerializeField]
	public float zoomAmount; //Field offset: 0x58
	public Transform target; //Field offset: 0x60
	public string targetTag; //Field offset: 0x68
	public Transform iconRootParent; //Field offset: 0x70
	[SerializeField]
	public float minZoom; //Field offset: 0x78
	[SerializeField]
	public float maxZoom; //Field offset: 0x7C
	[Range(0, 1)]
	[SerializeField]
	public float zoomSpeed; //Field offset: 0x80
	[SerializeField]
	public KeyCode zoomInKey; //Field offset: 0x84
	[SerializeField]
	public KeyCode zoomOutKey; //Field offset: 0x88
	[SerializeField]
	public bool limitBounds; //Field offset: 0x8C
	[SerializeField]
	public bool rotateWithPlayer; //Field offset: 0x8D
	[SerializeField]
	public bool mouseWheelEnabled; //Field offset: 0x8E
	[SerializeField]
	public bool panning; //Field offset: 0x8F
	[SerializeField]
	public 丒丑世丈丘且专丘一 panningEasing; //Field offset: 0x90
	[SerializeField]
	public float panningSpeed; //Field offset: 0x94
	[SerializeField]
	public float panningSensitivity; //Field offset: 0x98
	[SerializeField]
	public bool panningMoveBack; //Field offset: 0x9C
	[SerializeField]
	public KeyCode[] keysInUse; //Field offset: 0xA0
	[SerializeField]
	public Vector2 panningPosition; //Field offset: 0xA8
	public float mapAngle; //Field offset: 0xB0
	public Vector2 scrollPosition; //Field offset: 0xB4
	public bool drawDirectionalLines; //Field offset: 0xBC
	public Shader linesShader; //Field offset: 0xC0
	public int linePoints; //Field offset: 0xC8
	public Color lineColor; //Field offset: 0xCC
	public float lineWidth; //Field offset: 0xDC
	public List<Transform> controlPoints; //Field offset: 0xE0
	[SerializeField]
	public bool calculateBorder; //Field offset: 0xE8
	[SerializeField]
	public bool tapOnMap; //Field offset: 0xE9
	protected bool 世万丐东丐东丟丗丒; //Field offset: 0xEA
	[CompilerGenerated]
	private bool <东丞丑东丄丐上丗东>k__BackingField; //Field offset: 0xEB
	[HideInInspector]
	[SerializeField]
	protected Transform mMapTrans; //Field offset: 0xF0
	[HideInInspector]
	[SerializeField]
	protected Vector3 mZoom; //Field offset: 0xF8
	[HideInInspector]
	[SerializeField]
	protected List<UIMapIconBase> mList; //Field offset: 0x108
	[HideInInspector]
	[SerializeField]
	protected Transform mIconRoot; //Field offset: 0x110
	[HideInInspector]
	[SerializeField]
	protected Transform mTrans; //Field offset: 0x118
	[HideInInspector]
	[SerializeField]
	protected Vector2 mMapScale; //Field offset: 0x120
	[HideInInspector]
	[SerializeField]
	protected Vector2 mMapHalfScale; //Field offset: 0x128
	[HideInInspector]
	[SerializeField]
	protected Vector2 mIconScale; //Field offset: 0x130
	[HideInInspector]
	[SerializeField]
	protected Matrix4x4 mMatrix; //Field offset: 0x138
	[HideInInspector]
	[SerializeField]
	protected Matrix4x4 rMatrix; //Field offset: 0x178
	[HideInInspector]
	[SerializeField]
	protected bool mMapScaleChanged; //Field offset: 0x1B8
	[HideInInspector]
	[SerializeField]
	protected int mDepth; //Field offset: 0x1BC
	protected Vector3 世丘丘业世万三丘与; //Field offset: 0x1C0
	protected Vector3 丐世丞丙丄丘业丞丒; //Field offset: 0x1CC
	protected int 丘万东万上丌丐丂丐; //Field offset: 0x1D8
	private float 丆丅业与下丛丈丄丐; //Field offset: 0x1DC
	private float 丌丌万丐上东与下万; //Field offset: 0x1E0
	private float 且一七丒丂丆丏丐丛; //Field offset: 0x1E4
	protected Texture 丄丝丈丈丒万丞世丏; //Field offset: 0x1E8
	protected List<UIMapIconBase> 丞上丅一且世丈丞丄; //Field offset: 0x1F0
	protected int 一丄丛与丝专丒丁丒; //Field offset: 0x1F8
	protected NJGMapBase 东丂三丑不东一丛丙; //Field offset: 0x200
	protected bool 丈丁一一下东丕丕丟; //Field offset: 0x208
	[SerializeField]
	protected Renderer mRenderer; //Field offset: 0x210
	[SerializeField]
	protected Color mColor; //Field offset: 0x218
	protected Quaternion 丑丕丂丝丘丕丞丑丌; //Field offset: 0x228
	protected Vector3 丐万丄丞且上丙丈丒; //Field offset: 0x238
	[SerializeField]
	private 丒丑世丈丘且专丘一 mZoomEasing; //Field offset: 0x244
	private Vector2 丅丁且丏丏丒业业丅; //Field offset: 0x248
	private bool 丁与且上与三丅七丐; //Field offset: 0x250
	protected Vector3 丌丁丄三专丁一丁丄; //Field offset: 0x254
	private int 丛丛丌业丛丟丑三一; //Field offset: 0x260
	[SerializeField]
	private Vector3 mArrScale; //Field offset: 0x264
	private Camera 丘与丐下丄万丄丅丒; //Field offset: 0x270
	private bool 丏丘丁且东三且世下; //Field offset: 0x278
	private Transform 万丞丘与东丞丗丛丛; //Field offset: 0x280
	private LineRenderer 丙七三丝上丝三万不; //Field offset: 0x288
	[SerializeField]
	protected Vector2 mMapScaleSize; //Field offset: 0x290
	protected bool 三丙丝丌不丂丆上丝; //Field offset: 0x298
	protected Vector3 丑丝丑下三丒丘万丕; //Field offset: 0x29C
	private Vector3 万丛业世且一不丈丗; //Field offset: 0x2A8
	protected Vector2 丌七丗丏与上七丑丑; //Field offset: 0x2B4
	private GameObject 丈丕丛一丐丌丟七不; //Field offset: 0x2C0
	private Mesh 业丛丙专丆丈丛世丁; //Field offset: 0x2C8
	private Material 丕丄下七万世丙丕下; //Field offset: 0x2D0
	private int 专且丛业业丅丑下下; //Field offset: 0x2D8
	private int 丝与丒丛不丁丑丅丐; //Field offset: 0x2DC
	private Color 丂上丗业下业丈下丒; //Field offset: 0x2E0
	private float 丗世丞丙丗专一丄丈; //Field offset: 0x2F0
	private Vector3 丒上且丟丙丐丟丟丐; //Field offset: 0x2F4
	private Vector3 丝丂丑丏丒丒丞丙七; //Field offset: 0x300
	private Vector2 专丅与丑丈丐丑业丝; //Field offset: 0x30C
	protected Vector2 丌三丄丙丝一丛世丕; //Field offset: 0x314
	protected Transform 下丑丁丏丛丘丞丈丟; //Field offset: 0x320
	private Animation 三丟丐一丏丑七丄且; //Field offset: 0x328
	private bool 不丐丘三丕专世丂丄; //Field offset: 0x330
	private bool 与万一丙专下丄东丁; //Field offset: 0x331

	public bool 丁丘丈丙丞丒丟业丆
	{
		 get { } //Length: 111
	}

	public override Vector3 丂三丆丐丈丞丌专丞
	{
		 get { } //Length: 108
	}

	public int 丄世一丏世与丟丝丑
	{
		 get { } //Length: 73
		 set { } //Length: 86
	}

	public Transform 丅与世丗丂丟丝七下
	{
		 get { } //Length: 192
	}

	public override bool 上专丆一专与丕下丗
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	protected bool 下丏下下下丘丗丕丐
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public bool 下丗丗丒丘世丘丛丞
	{
		 get { } //Length: 185
	}

	public Transform 丌丙下丆业丒且一丄
	{
		 get { } //Length: 136
	}

	public override Renderer 不丈不与丙上丑丌丂
	{
		 get { } //Length: 286
		 set { } //Length: 19
	}

	public override Vector2 与七丆下丞丟丅丌丐
	{
		 get { } //Length: 123
	}

	public bool 丐丄丏丛丁丅三业与
	{
		 get { } //Length: 20
	}

	public override Material 丒丐丘丞七丅丁丙丛
	{
		 get { } //Length: 140
		 set { } //Length: 57
	}

	public override Color 丒丛丏丕业丐与丆与
	{
		 get { } //Length: 14
		 set { } //Length: 78
	}

	public float 专丕丐上丑上丏东下
	{
		 get { } //Length: 6
		 set { } //Length: 35
	}

	public override Vector2 且与丆丄三丂丘专世
	{
		 get { } //Length: 73
		 set { } //Length: 96
	}

	public float 丙与东丌丕丞三万东
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	protected override Vector3 业丄丌下丅东丈世东
	{
		 get { } //Length: 59
	}

	public override Transform 丛不七一下丒丏丘丛
	{
		 get { } //Length: 318
	}

	public 丒丑世丈丘且专丘一 东丂与世丘丁丘七七
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	protected UIMapBase() { }

	protected override void Awake() { }

	public void ComputeWorldTransform() { }

	public override Vector3 get_arrowScale() { }

	public Transform get_cachedTransform() { }

	public int get_depth() { }

	public Transform get_iconRoot() { }

	public bool get_isMouseOut() { }

	[CompilerGenerated]
	public override bool get_isMouseOver() { }

	public bool get_isPanning() { }

	public bool get_isVisible() { }

	public override Color get_mapColor() { }

	public override Vector2 get_mapHalfScale() { }

	public override Vector2 get_mapScale() { }

	public override Material get_material() { }

	public override Renderer get_planeRenderer() { }

	public override Transform get_rendererTransform() { }

	public float get_scaleOnMoving() { }

	public float get_zoom() { }

	public 丒丑世丈丘且专丘一 get_zoomEasing() { }

	public Vector3 GetDirection(Vector3 三三丟丝丕丝上丕专) { }

	public Vector2 GetDirection(Vector2 三三丟丝丕丝上丕专) { }

	public override UIMapIconBase GetEntry(NJGMapItem 业丂丘丗不上丛世丝) { }

	public override void Hide() { }

	public Vector3 MapToWorld(Vector2 丝不丗丙丏丌万丌丂) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void ResetPanning() { }

	public void set_depth(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void set_isMouseOver(bool 丞丟丟上七丗不下丐) { }

	public override void set_mapColor(Color 丞丟丟上七丗不下丐) { }

	public override void set_mapScale(Vector2 丞丟丟上七丗不下丐) { }

	public override void set_material(Material 丞丟丟上七丗不下丐) { }

	public override void set_planeRenderer(Renderer 丞丟丟上七丗不下丐) { }

	public void set_scaleOnMoving(float 丞丟丟上七丗不下丐) { }

	public void set_zoom(float 丞丟丟上七丗不下丐) { }

	public void set_zoomEasing(丒丑世丈丘且专丘一 丞丟丟上七丗不下丐) { }

	public override void Show() { }

	protected override void Start() { }

	public void Toggle() { }

	protected override void Update() { }

	public void UpdateScrollPosition(bool 丄东专丗三不东丄丏 = false) { }

	public void WorldScrollPosition() { }

	public Vector2 WorldToMap(Vector3 丘丒一东与世不丌与) { }

	public void ZoomIn(float 下业丕上世一丛丆丘) { }

	public void ZoomOut(float 下业丕上世一丛丆丘) { }

	protected override void 丂丄丛丘丒丅丏丄丙(UIMapIconBase 与丟与且业业业丕东) { }

	protected void 丂丛上丝东丘丝丗专(bool 丞丟丟上七丗不下丐) { }

	private void 七七世丂丞丕丏丌三() { }

	protected override void 七东一丕专丁丂丕丅() { }

	protected override void 万上上且丏丞丏丐丕() { }

	protected bool 万不东下且下七世丄() { }

	private void 三七丛丙东丟三丄丟(Vector3 世丑业丄东丁世丙丕) { }

	private void 下丐丟丒丘丘下一丌(float 专丕丐上丑上丏东下) { }

	protected override bool 丌丅丆丘万丈七丞三() { }

	protected override void 不丙丒三丝万丅丁丘() { }

	protected override void 与丙下丛丄丏丝丆三(NJGMapItem 世丅丐丆丘业丂丒丂) { }

	protected override void 丏万丝丑上丈与世丁() { }

	protected override void 丏专丈上丁丒业丅丄(Vector2 丈丗丘丒七丙丂丁上) { }

	protected override void 丐丛七丝业丐丏下丑() { }

	protected override void 丑丂丑丁丛专丞七七() { }

	private void 丑丟丈上丌丂丙丐万() { }

	private void 丗丗丁专丗与丁下一() { }

	protected override Vector3 且与丐一不丙与丕丅() { }

	protected void 且丐丐丒七丁丂丙七() { }

	protected override void 且丞下且一世丕丛三() { }

	protected override void 丘丆丈万三万丒丌下(UIMapIconBase 丈不世上世丑丏丕丌) { }

	[IteratorStateMachine(typeof(丒专东丁丞丄丅丞七))]
	private IEnumerator 业专丙东丏丅七丐丙() { }

	protected override Transform 丛东万下东丞不丘丘() { }

	protected override void 丝丂一世丛三丘丏万() { }

	protected bool 丟三不丂丝下丆丝丙(Vector2 丝不丗丙丏丌万丌丂) { }

}
