namespace NJG;

public abstract class UIMapBase : MonoBehaviour
{
	internal enum 丄丗丕一丘丟丌丝专 : int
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

	internal sealed class 丆上丅东丄且丒下专 : MulticastDelegate
	{

		public 丆上丅东丄且丒下专(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	[CompilerGenerated]
	private sealed class 三丏丙丅丐下丁且万 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 三丏丙丅丐下丁且万(int <>1__state) { }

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

	public 丆上丅东丄且丒下专 iconsUpdated; //Field offset: 0x20
	public 且世丙丝东丆丆丒上 shaderType; //Field offset: 0x28
	public Texture maskTexture; //Field offset: 0x30
	public float mapBorderRadius; //Field offset: 0x38
	public Vector2 margin; //Field offset: 0x3C
	public 丄丗丕一丘丟丌丝专 pivot; //Field offset: 0x44
	[SerializeField]
	protected float mBaseZoom; //Field offset: 0x48
	protected float 丌七丟丙三上下丈丅; //Field offset: 0x4C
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
	public 丛丐丝丏丌丌丟东业 panningEasing; //Field offset: 0x90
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
	protected bool 丗丛丞下丘丙丝与且; //Field offset: 0xEA
	[CompilerGenerated]
	private bool <丞丄丂上一丛万不丂>k__BackingField; //Field offset: 0xEB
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
	protected Vector3 三且丈世与丝丝丏丗; //Field offset: 0x1C0
	protected Vector3 上丂与三上丑丝丙七; //Field offset: 0x1CC
	protected int 七业丅丁丞东丄丁丕; //Field offset: 0x1D8
	private float 上丏且下七丅专丐丅; //Field offset: 0x1DC
	private float 一丏丂万丈下且丅与; //Field offset: 0x1E0
	private float 世丅丅且专丞且丛专; //Field offset: 0x1E4
	protected Texture 三丝下上丅丄丞丅丁; //Field offset: 0x1E8
	protected List<UIMapIconBase> 丒专下丞下上丞丛丈; //Field offset: 0x1F0
	protected int 丛丛七丌上丛丛丙丟; //Field offset: 0x1F8
	protected NJGMapBase 丐且丈丑丏丌专丂不; //Field offset: 0x200
	protected bool 丑世丝世丏丟丐一一; //Field offset: 0x208
	[SerializeField]
	protected Renderer mRenderer; //Field offset: 0x210
	[SerializeField]
	protected Color mColor; //Field offset: 0x218
	protected Quaternion 丛丅一丁丅丐丒丁丂; //Field offset: 0x228
	protected Vector3 丞丙七丛专丆丛丆丐; //Field offset: 0x238
	[SerializeField]
	private 丛丐丝丏丌丌丟东业 mZoomEasing; //Field offset: 0x244
	private Vector2 丗三丏丞丞专上与世; //Field offset: 0x248
	private bool 丙专丄丗三专万丈万; //Field offset: 0x250
	protected Vector3 万丆东丝丒业一下丏; //Field offset: 0x254
	private int 七丆丝丝丟三专丑业; //Field offset: 0x260
	[SerializeField]
	private Vector3 mArrScale; //Field offset: 0x264
	private Camera 业丘丁丞世东三与丈; //Field offset: 0x270
	private bool 丞丑专丌专丁丝丗与; //Field offset: 0x278
	private Transform 丝丈丛丞世丁丘丄丟; //Field offset: 0x280
	private LineRenderer 七丘上专业丞丐丗丘; //Field offset: 0x288
	[SerializeField]
	protected Vector2 mMapScaleSize; //Field offset: 0x290
	protected bool 万丙且且万丙三万丈; //Field offset: 0x298
	protected Vector3 丙丕不丝丘丅丈丈丛; //Field offset: 0x29C
	private Vector3 万丑丒丆丄丘丝丞丕; //Field offset: 0x2A8
	protected Vector2 丈丂丄丐丒丛丁七丏; //Field offset: 0x2B4
	private GameObject 丗一丛丗东丒世丁丏; //Field offset: 0x2C0
	private Mesh 丁专丄丆三丐丑丘丟; //Field offset: 0x2C8
	private Material 丟且丆七丞丁丏丄丞; //Field offset: 0x2D0
	private int 万七且东丙丞一丈业; //Field offset: 0x2D8
	private int 专丕丁与业丟三丝丗; //Field offset: 0x2DC
	private Color 且一下世丞且丁丝丂; //Field offset: 0x2E0
	private float 万业丅丝丗世万丒丗; //Field offset: 0x2F0
	private Vector3 七丆与上万不丒丘丝; //Field offset: 0x2F4
	private Vector3 丆丞丗丙上三丒丝业; //Field offset: 0x300
	private Vector2 丟上丛一丆丌丐丂丝; //Field offset: 0x30C
	protected Vector2 丌丈与与丌专不丏丐; //Field offset: 0x314
	protected Transform 万丄丈丕下丅东丆丌; //Field offset: 0x320
	private Animation 丘丅三万丛上丂下丝; //Field offset: 0x328
	private bool 丐丄丗丛丄丁丈丘丞; //Field offset: 0x330
	private bool 万丌丗上一下专丏专; //Field offset: 0x331

	public override bool 丂丙业丑且丁三丘与
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override Color 丆丟三丈丝丅丞丙丑
	{
		 get { } //Length: 14
		 set { } //Length: 78
	}

	protected bool 万丅丂丁不丑丕丄丝
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float 丈丈上丛专世且不一
	{
		 get { } //Length: 6
		 set { } //Length: 35
	}

	public float 上与专丟丁万丞专丂
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	public Transform 上专七万丂丅丑七丙
	{
		 get { } //Length: 136
	}

	public override Transform 下丈丘下与东丒七丂
	{
		 get { } //Length: 318
	}

	public bool 丐丑丒下丁丞上上丑
	{
		 get { } //Length: 185
	}

	public override Material 丑业三丛丞丝丑丈三
	{
		 get { } //Length: 140
		 set { } //Length: 57
	}

	public bool 丒丒丏丅下丏丙丈丕
	{
		 get { } //Length: 20
	}

	public override Renderer 丒丕丌丁丙且丕世丟
	{
		 get { } //Length: 286
		 set { } //Length: 19
	}

	public override Vector2 专业业丗丄丐丄丏丒
	{
		 get { } //Length: 73
		 set { } //Length: 96
	}

	public int 丗与东七丂丂不世万
	{
		 get { } //Length: 73
		 set { } //Length: 86
	}

	public 丛丐丝丏丌丌丟东业 世丄丈丁万丌丗丌与
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	protected override Vector3 业丂业不万与丞三丛
	{
		 get { } //Length: 59
	}

	public Transform 东丄丈三丟丌丅上业
	{
		 get { } //Length: 192
	}

	public override Vector3 丝丂丒丈专七丝丗丝
	{
		 get { } //Length: 108
	}

	public bool 丟丆专丑丙丐丏丒不
	{
		 get { } //Length: 111
	}

	public override Vector2 丟且丅丛丛上丏丌与
	{
		 get { } //Length: 123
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

	public 丛丐丝丏丌丌丟东业 get_zoomEasing() { }

	public Vector3 GetDirection(Vector3 上丁丄东专丅丂丏下) { }

	public Vector2 GetDirection(Vector2 上丁丄东专丅丂丏下) { }

	public override UIMapIconBase GetEntry(NJGMapItem 丒丝丅丏丕丌丑东下) { }

	public override void Hide() { }

	public Vector3 MapToWorld(Vector2 丌丅与丙丈三丟不三) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void ResetPanning() { }

	public void set_depth(int 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void set_isMouseOver(bool 丞丟丙丅下万丒丙七) { }

	public override void set_mapColor(Color 丞丟丙丅下万丒丙七) { }

	public override void set_mapScale(Vector2 丞丟丙丅下万丒丙七) { }

	public override void set_material(Material 丞丟丙丅下万丒丙七) { }

	public override void set_planeRenderer(Renderer 丞丟丙丅下万丒丙七) { }

	public void set_scaleOnMoving(float 丞丟丙丅下万丒丙七) { }

	public void set_zoom(float 丞丟丙丅下万丒丙七) { }

	public void set_zoomEasing(丛丐丝丏丌丌丟东业 丞丟丙丅下万丒丙七) { }

	public override void Show() { }

	protected override void Start() { }

	public void Toggle() { }

	protected override void Update() { }

	public void UpdateScrollPosition(bool 丌丁丑丕与丞丄丐丝 = false) { }

	public void WorldScrollPosition() { }

	public Vector2 WorldToMap(Vector3 东丁不丄丆业丟丌丂) { }

	public void ZoomIn(float 三丗丑下丒丅丌不丕) { }

	public void ZoomOut(float 三丗丑下丒丅丌不丕) { }

	protected override void 一丈丕丆丂世丛丆丌() { }

	protected override void 一世丈不丕丑下万丑() { }

	protected bool 一东丐丛丈丄且丗世() { }

	protected override Vector3 丂丐丝一三丞与万东() { }

	protected void 丆丝与丞丛丅丁丑三(bool 丞丟丙丅下万丒丙七) { }

	private void 万且且万丌三一丐丘() { }

	private void 万丘丌丕丑丐丒一丟() { }

	[IteratorStateMachine(typeof(三丏丙丅丐下丁且万))]
	private IEnumerator 丈丒丟丆丂丅丝丆丕() { }

	private void 下下不丕丂丙下丝丈(float 丈丈上丛专世且不一) { }

	protected override void 丌丌丂丁丒丛丂七丗(UIMapIconBase 且三丛丘一丄业丟丒) { }

	protected override void 丌丑丒丑丗丗万丘丏() { }

	protected override void 丌丟七丌七一世丈下() { }

	protected override void 不丟丒丄不下丗东东() { }

	protected void 丐上且丙与丄一与丝() { }

	protected override void 丑丕丂万专上丟丌丞() { }

	private void 丗丆下丈上专丏丝丏() { }

	protected override void 且丝丘丁丆世丁三下(UIMapIconBase 丌三丅丗丄丒且丁丆) { }

	protected override bool 世丆丑丛丗丒丅丁三() { }

	protected override Transform 世丗专丙丄一一丒丁() { }

	protected override void 丘七丌丕丞丂且丌专() { }

	private void 业丐丟与丏世丑丅丕(Vector3 丟不丏丐三丈丏不业) { }

	protected override void 东丐且与丙丕一丝下(Vector2 丐丆丟专不专丙丙业) { }

	protected override void 丝且丝丟丌丄万丏丈(NJGMapItem 万丙且丕丑丛丕下下) { }

	protected bool 丞丑不丂丝丟丒东七(Vector2 丌丅与丙丈三丟不三) { }

	protected override void 丞丗丂丆专丛且一且() { }

}
