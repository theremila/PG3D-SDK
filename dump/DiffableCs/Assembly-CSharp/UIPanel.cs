//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Panel")]
[ExecuteInEditMode]
public class UIPanel : UIRect
{
	internal enum 上丑一丗且三丆丟东 : int
	{
		Automatic = 0,
		StartAt = 1,
		Explicit = 2,
	}

	internal sealed class 丌世丗下丂万世丝丒 : MulticastDelegate
	{

		public 丌世丗下丂万世丝丒(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(UIPanel 三丄上丁丛七丝丄丛, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(UIPanel 三丄上丁丛七丝丄丛) { }

	}

	internal sealed class 丐丕且丅与丌下三丝 : MulticastDelegate
	{

		public 丐丕且丅与丌下三丝(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	internal sealed class 东且丆丈业丞丄丈一 : MulticastDelegate
	{

		public 东且丆丈业丞丄丈一(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	public static List<UIPanel> list; //Field offset: 0x0
	private static Single[] 万丞丕东不不丗丅丙; //Field offset: 0x8
	private static Vector3[] 丅业东世丞丒下上不; //Field offset: 0x10
	private static int 丈丒丛且丅丐丗专丂; //Field offset: 0x18
	public 丐丕且丅与丌下三丝 onGeometryUpdated; //Field offset: 0x98
	public 东且丆丈业丞丄丈一 onRenderQueueUpdated; //Field offset: 0xA0
	public bool showInPanelTool; //Field offset: 0xA8
	public bool generateNormals; //Field offset: 0xA9
	public bool widgetsAreStatic; //Field offset: 0xAA
	public bool cullWhileDragging; //Field offset: 0xAB
	public bool alwaysOnScreen; //Field offset: 0xAC
	public bool anchorOffset; //Field offset: 0xAD
	public bool softBorderPadding; //Field offset: 0xAE
	public 上丑一丗且三丆丟东 renderQueue; //Field offset: 0xB0
	public int startingRenderQueue; //Field offset: 0xB4
	public List<UIWidget> widgets; //Field offset: 0xB8
	public List<UIDrawCall> drawCalls; //Field offset: 0xC0
	public Matrix4x4 worldToLocal; //Field offset: 0xC8
	public Vector4 drawCallClipRange; //Field offset: 0x108
	public 丌世丗下丂万世丝丒 onClipMove; //Field offset: 0x118
	[HideInInspector]
	[SerializeField]
	private Texture2D mClipTexture; //Field offset: 0x120
	[HideInInspector]
	[SerializeField]
	private float mAlpha; //Field offset: 0x128
	[HideInInspector]
	[SerializeField]
	private 丘丗丙丟丘东丅丐丝 mClipping; //Field offset: 0x12C
	[HideInInspector]
	[SerializeField]
	private Vector4 mClipRange; //Field offset: 0x130
	[HideInInspector]
	[SerializeField]
	private Vector2 mClipSoftness; //Field offset: 0x140
	[HideInInspector]
	[SerializeField]
	private int mDepth; //Field offset: 0x148
	[HideInInspector]
	[SerializeField]
	private int mSortingOrder; //Field offset: 0x14C
	private bool 丂丐丌与丘丞丐丌丌; //Field offset: 0x150
	private bool 与专丏丘且专丘上一; //Field offset: 0x151
	[SerializeField]
	private Vector2 mClipOffset; //Field offset: 0x154
	private int 下丏专与丞三丛丆与; //Field offset: 0x15C
	private int 丁七丙丈丐丄丗丁丑; //Field offset: 0x160
	private int 三与丑丘丁丂业丙三; //Field offset: 0x164
	private Vector2 丈丄专三丝丌丄丅丗; //Field offset: 0x168
	private Vector2 三三七丘丌丆专丞专; //Field offset: 0x170
	private bool 一万丆与丗万且丕且; //Field offset: 0x178
	private bool 上下丟丘丅丐丑丕七; //Field offset: 0x179
	private bool 与业东丒丁丕三三丟; //Field offset: 0x17A
	private UIPanel 丏与丞丕七丒丘不丁; //Field offset: 0x180
	internal Vector2 丘七上下丏丞业东丆; //Field offset: 0x188
	private UIScrollView 丞且且丑下专万丘丆; //Field offset: 0x190
	private 丏丏七丘与丑丕丐东 丈下上丌丆丝世上世; //Field offset: 0x198
	private bool 上丌丐丘世丗丝丗丙; //Field offset: 0x1A0

	[Obsolete("Use 'finalClipRegion' or 'baseClipRegion' instead")]
	public Vector4 丁丑不丆不专丐三丂
	{
		 get { } //Length: 14
		 set { } //Length: 30
	}

	public float 丂丈丛世丒丟丐一不
	{
		 get { } //Length: 103
	}

	public int 丄世一丏世与丟丝丑
	{
		 get { } //Length: 7
		 set { } //Length: 208
	}

	public Texture2D 丆丒丙不丈业丙丏七
	{
		 get { } //Length: 8
		 set { } //Length: 133
	}

	public bool 丆业丁三七世七东丞
	{
		 get { } //Length: 23
	}

	public Vector3 万上万丁丝丙丁一且
	{
		 get { } //Length: 725
	}

	public 丘丗丙丟丘东丅丐丝 丈丄三丕丒丒东丗业
	{
		 get { } //Length: 7
		 set { } //Length: 32
	}

	public int 下丁三丏丑与七一专
	{
		 get { } //Length: 138
	}

	public virtual bool 丐七万丁丝世丏且丌
	{
		 get { } //Length: 11
	}

	public bool 丐与不丏丗专七丛且
	{
		 get { } //Length: 137
	}

	public Vector4 丐丕丙且专丑丕三丈
	{
		 get { } //Length: 212
	}

	[Obsolete("Use 'hasClipping' or 'hasCumulativeClipping' instead")]
	public bool 丒丂世东万与一丞丟
	{
		 get { } //Length: 7
	}

	public int 丒且业丆丕丈丟丂丈
	{
		 get { } //Length: 7
		 set { } //Length: 22
	}

	public bool 丒丛不丏丄丒下丒丘
	{
		 get { } //Length: 8
	}

	public UIPanel 专专丏丗东东上不丁
	{
		 get { } //Length: 8
	}

	public virtual Vector3[] 且下丈不丘世丄专东
	{
		 get { } //Length: 1501
	}

	public float 丘丒下丛丒丂丅丄丐
	{
		 get { } //Length: 99
	}

	public Vector2 丘丛丏一丑丏丌丘东
	{
		 get { } //Length: 25
		 set { } //Length: 77
	}

	public static int 丙丈丁丄丆丏丟丐丁
	{
		 get { } //Length: 252
	}

	public virtual Vector3[] 业上丒且且专丟丏下
	{
		 get { } //Length: 693
	}

	public Vector2 业丝丏丛丕丝专丝上
	{
		 get { } //Length: 25
		 set { } //Length: 183
	}

	public virtual float 丝上丏一与丘丅丞丈
	{
		 get { } //Length: 9
		 set { } //Length: 249
	}

	public Vector4 丝丙丂不一丏七丆丌
	{
		 get { } //Length: 14
		 set { } //Length: 307
	}

	public bool 丟丝一一业且丛丗世
	{
		 get { } //Length: 141
	}

	private static UIPanel() { }

	public UIPanel() { }

	public void AddWidget(UIWidget 三丝丏万丒丆丙丟丙) { }

	public bool Affects(UIWidget 三丝丏万丒丆丙丟丙) { }

	protected virtual void Awake() { }

	public override Vector3 CalculateConstrainOffset(Vector2 丘世丁丑丁世东三丌, Vector2 丄与丄丅丕世丝丆七) { }

	public virtual float CalculateFinalAlpha(int 东且丟业上不丕且上) { }

	public static int CompareFunc(UIPanel 丛一丑三一下丌世与, UIPanel 丆丅专一丑世丕丞丟) { }

	public bool ConstrainTargetToBounds(Transform 下丑丞丛丛丏世丐丆, bool 不丒世三丟三丞专丐) { }

	public bool ConstrainTargetToBounds(Transform 下丑丞丛丛丏世丐丆, ref Bounds 上丞世且下丞丆与与, bool 不丒世三丟三丞专丐) { }

	public bool FillDrawCall(UIDrawCall 丆东不丁丁丐丈上丕) { }

	public static UIPanel Find(Transform 丛丝丄丒丝丘丗丟丝, bool 专世丝七丂丆且丞丗, int 丂丐丆上丐丙丒丞丂) { }

	public static UIPanel Find(Transform 丛丝丄丒丝丘丗丟丝, bool 专世丝七丂丆且丞丗) { }

	public static UIPanel Find(Transform 丛丝丄丒丝丘丗丟丝) { }

	public UIDrawCall FindDrawCall(UIWidget 三丝丏万丒丆丙丟丙) { }

	public virtual float get_alpha() { }

	public Vector4 get_baseClipRegion() { }

	public virtual bool get_canBeAnchored() { }

	public int get_clipCount() { }

	public Vector2 get_clipOffset() { }

	public 丘丗丙丟丘东丅丐丝 get_clipping() { }

	public Vector4 get_clipRange() { }

	public bool get_clipsChildren() { }

	public Vector2 get_clipSoftness() { }

	public Texture2D get_clipTexture() { }

	public int get_depth() { }

	public Vector3 get_drawCallOffset() { }

	public Vector4 get_finalClipRegion() { }

	public bool get_halfPixelOffset() { }

	public bool get_hasClipping() { }

	public bool get_hasCumulativeClipping() { }

	public float get_height() { }

	public virtual Vector3[] get_localCorners() { }

	public static int get_nextUnusedDepth() { }

	public UIPanel get_parentPanel() { }

	public int get_sortingOrder() { }

	public bool get_usedForUI() { }

	public float get_width() { }

	public virtual Vector3[] get_worldCorners() { }

	public virtual Vector3[] GetSides(Transform 万业丆万世七丅一一) { }

	public Vector2 GetViewSize() { }

	public Vector2 GetWindowSize() { }

	public virtual void Invalidate(bool 业丈三三丁丄三世丞) { }

	public bool IsVisible(Vector3 丛一丑三一下丌世与, Vector3 丆丅专一丑世丕丞丟, Vector3 且丗丌东丕东丏三丙, Vector3 丈上丙业丅丈丏丑业) { }

	public bool IsVisible(Vector3 丘丒一东与世不丌与) { }

	public bool IsVisible(UIWidget 三丝丏万丒丆丙丟丙) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void ParentHasChanged() { }

	[ContextMenu("Force Refresh")]
	public void RebuildAllDrawCalls() { }

	[ContextMenu("Refresh")]
	public void Refresh() { }

	public static void RefreshAllPanels() { }

	public void RemoveWidget(UIWidget 三丝丏万丒丆丙丟丙) { }

	public virtual void set_alpha(float 丞丟丟上七丗不下丐) { }

	public void set_baseClipRegion(Vector4 丞丟丟上七丗不下丐) { }

	public void set_clipOffset(Vector2 丞丟丟上七丗不下丐) { }

	public void set_clipping(丘丗丙丟丘东丅丐丝 丞丟丟上七丗不下丐) { }

	public void set_clipRange(Vector4 丞丟丟上七丗不下丐) { }

	public void set_clipSoftness(Vector2 丞丟丟上七丗不下丐) { }

	public void set_clipTexture(Texture2D 丞丟丟上七丗不下丐) { }

	public void set_depth(int 丞丟丟上七丗不下丐) { }

	public void set_sortingOrder(int 丞丟丟上七丗不下丐) { }

	[ContextMenu("Set Dirty")]
	public void SetDirty() { }

	public virtual void SetRect(float 丈丞丗丞丞丂世丆丒, float 丅三丟丌不丙丙丆世, float 丘丒下丛丒丂丅丄丐, float 丂丈丛世丒丟丐一不) { }

	public void SortWidgets() { }

	private void 七丝专且丕丈丏业丂() { }

	private void 上东丝七且丝丆三丗() { }

	private void 下三且下一丑专丝专() { }

	private void 与不丆丌万专丌上专() { }

	protected virtual void 与且下丐丏且丗丛一() { }

	protected virtual void 世丛七丙世专丅丝一() { }

	private void 东丛丞丟丙丐丙东世() { }

	protected virtual void 丝丂一世丛三丘丏万() { }

	private void 丞万丞不丝万丞上丑() { }

	private void 丟丈丘丏丑丘丅丕与() { }

	private void 丟丐丕丒上与丞下丒() { }

}
