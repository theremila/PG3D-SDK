//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Panel")]
[ExecuteInEditMode]
public class UIPanel : UIRect
{
	internal sealed class 一七丝丆七丅世丗丕 : MulticastDelegate
	{

		public 一七丝丆七丅世丗丕(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(UIPanel 与丛丆丌与丞丂丗丐, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(UIPanel 与丛丆丌与丞丂丗丐) { }

	}

	internal enum 万丛上丏丏丘不丌七 : int
	{
		Automatic = 0,
		StartAt = 1,
		Explicit = 2,
	}

	internal sealed class 丒丂丈专丕丂三三丑 : MulticastDelegate
	{

		public 丒丂丈专丕丂三三丑(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	internal sealed class 专丏丆丈丐业丙丌丐 : MulticastDelegate
	{

		public 专丏丆丈丐业丙丌丐(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	public static List<UIPanel> list; //Field offset: 0x0
	private static Single[] 丑东丟专丐丄一下七; //Field offset: 0x8
	private static Vector3[] 丅三东丌丂丟一世丛; //Field offset: 0x10
	private static int 丘七一与丒丑上一专; //Field offset: 0x18
	public 丒丂丈专丕丂三三丑 onGeometryUpdated; //Field offset: 0x98
	public 专丏丆丈丐业丙丌丐 onRenderQueueUpdated; //Field offset: 0xA0
	public bool showInPanelTool; //Field offset: 0xA8
	public bool generateNormals; //Field offset: 0xA9
	public bool widgetsAreStatic; //Field offset: 0xAA
	public bool cullWhileDragging; //Field offset: 0xAB
	public bool alwaysOnScreen; //Field offset: 0xAC
	public bool anchorOffset; //Field offset: 0xAD
	public bool softBorderPadding; //Field offset: 0xAE
	public 万丛上丏丏丘不丌七 renderQueue; //Field offset: 0xB0
	public int startingRenderQueue; //Field offset: 0xB4
	public List<UIWidget> widgets; //Field offset: 0xB8
	public List<UIDrawCall> drawCalls; //Field offset: 0xC0
	public Matrix4x4 worldToLocal; //Field offset: 0xC8
	public Vector4 drawCallClipRange; //Field offset: 0x108
	public 一七丝丆七丅世丗丕 onClipMove; //Field offset: 0x118
	[HideInInspector]
	[SerializeField]
	private Texture2D mClipTexture; //Field offset: 0x120
	[HideInInspector]
	[SerializeField]
	private float mAlpha; //Field offset: 0x128
	[HideInInspector]
	[SerializeField]
	private 丙丆丙且东专丁且丈 mClipping; //Field offset: 0x12C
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
	private bool 东丕丝丌世丆丙丄丈; //Field offset: 0x150
	private bool 丈丟丟丞且丝世丘丅; //Field offset: 0x151
	[SerializeField]
	private Vector2 mClipOffset; //Field offset: 0x154
	private int 丌丁丞万下丟丘丞丙; //Field offset: 0x15C
	private int 下丟七丒丏丐东业丌; //Field offset: 0x160
	private int 丕丐丁丟丁且丟丛丗; //Field offset: 0x164
	private Vector2 丝下东与世丁丂丗丑; //Field offset: 0x168
	private Vector2 一丟下与丟丏不丏一; //Field offset: 0x170
	private bool 东一丌丅一业丛丐上; //Field offset: 0x178
	private bool 丛丅丕七不上丑与且; //Field offset: 0x179
	private bool 丞专与丂丙丈丈丗丙; //Field offset: 0x17A
	private UIPanel 丒丐丞丟下丆丞东丘; //Field offset: 0x180
	internal Vector2 七东丈丐上三与丕丒; //Field offset: 0x188
	private UIScrollView 与一世下丕专丁丅下; //Field offset: 0x190
	private 丟且七丄一丄丙丅丕 丝丗不且丏万丄丘一; //Field offset: 0x198
	private bool 丟三丈丝七三丌万丙; //Field offset: 0x1A0

	public virtual Vector3[] 丁丗一丗业丅且专丟
	{
		 get { } //Length: 1501
	}

	public bool 丅丛丌丄七且丆丈上
	{
		 get { } //Length: 137
	}

	public static int 丆丆丌丅丆丅丄丘下
	{
		 get { } //Length: 252
	}

	public Vector3 万丙三万丈丈丂上东
	{
		 get { } //Length: 725
	}

	public Vector4 丈丈丐丈专不丐七丂
	{
		 get { } //Length: 212
	}

	public int 三丑丘丒丂丟丄东上
	{
		 get { } //Length: 7
		 set { } //Length: 22
	}

	public Vector2 丏专丙且丙丝万丑不
	{
		 get { } //Length: 25
		 set { } //Length: 77
	}

	public bool 丐丞一丄一业业丒上
	{
		 get { } //Length: 23
	}

	public Vector2 丒一下不丈专丂丏丙
	{
		 get { } //Length: 25
		 set { } //Length: 183
	}

	public bool 专丞丟业业业丟业上
	{
		 get { } //Length: 8
	}

	public float 丗丅不丝万丝丂丁上
	{
		 get { } //Length: 99
	}

	public int 丗与东七丂丂不世万
	{
		 get { } //Length: 7
		 set { } //Length: 208
	}

	public virtual float 丗丑丝丛不丄业丁万
	{
		 get { } //Length: 9
		 set { } //Length: 249
	}

	public 丙丆丙且东专丁且丈 丗丝丗丕七丘丝丕丅
	{
		 get { } //Length: 7
		 set { } //Length: 32
	}

	public virtual bool 丕丆且万丟丕东丆丅
	{
		 get { } //Length: 11
	}

	public Vector4 丕丙丑丅丄东丝丙下
	{
		 get { } //Length: 14
		 set { } //Length: 307
	}

	public int 丘三丂七丘万东丒三
	{
		 get { } //Length: 138
	}

	public Texture2D 丙丌三丙下丄丑丒业
	{
		 get { } //Length: 8
		 set { } //Length: 133
	}

	public bool 丙丕下丏专与不不丌
	{
		 get { } //Length: 141
	}

	[Obsolete("Use 'hasClipping' or 'hasCumulativeClipping' instead")]
	public bool 业专丙丘专丌丝丏三
	{
		 get { } //Length: 7
	}

	public UIPanel 东丏丌丒专不丆下丒
	{
		 get { } //Length: 8
	}

	[Obsolete("Use 'finalClipRegion' or 'baseClipRegion' instead")]
	public Vector4 东丏丟三丘专丁丘丙
	{
		 get { } //Length: 14
		 set { } //Length: 30
	}

	public virtual Vector3[] 丞丏丐丘不丁丌丏丘
	{
		 get { } //Length: 693
	}

	public float 丟且丗与丙丛七丗万
	{
		 get { } //Length: 103
	}

	private static UIPanel() { }

	public UIPanel() { }

	public void AddWidget(UIWidget 丘丒业丂丙丆丒丂丝) { }

	public bool Affects(UIWidget 丘丒业丂丙丆丒丂丝) { }

	protected virtual void Awake() { }

	public override Vector3 CalculateConstrainOffset(Vector2 万上丁丕丆丟不三丙, Vector2 丛丆丗专丗一世丙专) { }

	public virtual float CalculateFinalAlpha(int 丞丟丌三上三一丏且) { }

	public static int CompareFunc(UIPanel 专丈且七世丐不三丕, UIPanel 丂业上丁七丆丐七且) { }

	public bool ConstrainTargetToBounds(Transform 上世业且丁丝且丆丘, bool 丟三丘且丅专东丒丙) { }

	public bool ConstrainTargetToBounds(Transform 上世业且丁丝且丆丘, ref Bounds 不专七与丘世上下丙, bool 丟三丘且丅专东丒丙) { }

	public bool FillDrawCall(UIDrawCall 一丁丁三七丙丏丂丗) { }

	public static UIPanel Find(Transform 丝丏丗丛专不丅丗丘, bool 丄丟丑丐东不丈丝上, int 丒丑万一专丁丑丐丐) { }

	public static UIPanel Find(Transform 丝丏丗丛专不丅丗丘, bool 丄丟丑丐东不丈丝上) { }

	public static UIPanel Find(Transform 丝丏丗丛专不丅丗丘) { }

	public UIDrawCall FindDrawCall(UIWidget 丘丒业丂丙丆丒丂丝) { }

	public virtual float get_alpha() { }

	public Vector4 get_baseClipRegion() { }

	public virtual bool get_canBeAnchored() { }

	public int get_clipCount() { }

	public Vector2 get_clipOffset() { }

	public 丙丆丙且东专丁且丈 get_clipping() { }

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

	public virtual Vector3[] GetSides(Transform 下丕丙专丕丅且丅丝) { }

	public Vector2 GetViewSize() { }

	public Vector2 GetWindowSize() { }

	public virtual void Invalidate(bool 丝与且万东丄丛丗专) { }

	public bool IsVisible(Vector3 专丈且七世丐不三丕, Vector3 丂业上丁七丆丐七且, Vector3 不丆上东丆东丘丆丒, Vector3 世七七丄丆丌丈丂上) { }

	public bool IsVisible(Vector3 东丁不丄丆业丟丌丂) { }

	public bool IsVisible(UIWidget 丘丒业丂丙丆丒丂丝) { }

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

	public void RemoveWidget(UIWidget 丘丒业丂丙丆丒丂丝) { }

	public virtual void set_alpha(float 丞丟丙丅下万丒丙七) { }

	public void set_baseClipRegion(Vector4 丞丟丙丅下万丒丙七) { }

	public void set_clipOffset(Vector2 丞丟丙丅下万丒丙七) { }

	public void set_clipping(丙丆丙且东专丁且丈 丞丟丙丅下万丒丙七) { }

	public void set_clipRange(Vector4 丞丟丙丅下万丒丙七) { }

	public void set_clipSoftness(Vector2 丞丟丙丅下万丒丙七) { }

	public void set_clipTexture(Texture2D 丞丟丙丅下万丒丙七) { }

	public void set_depth(int 丞丟丙丅下万丒丙七) { }

	public void set_sortingOrder(int 丞丟丙丅下万丒丙七) { }

	[ContextMenu("Set Dirty")]
	public void SetDirty() { }

	public virtual void SetRect(float 丛丟丆丅丆丞丟丗丁, float 世下业丈东丟万丝丂, float 丗丅不丝万丝丂丁上, float 丟且丗与丙丛七丗万) { }

	public void SortWidgets() { }

	private void 丁且世丙丈丕万与三() { }

	private void 丂丑丟丙丞专一丏丒() { }

	protected virtual void 丅丞丒万丛业丟专专() { }

	private void 丆东丛七一丞丟一丝() { }

	private void 万丑丐丂世不丐专丐() { }

	private void 丈丒丙专丐一丞丒与() { }

	protected virtual void 下东三丏与专万且丟() { }

	protected virtual void 丌丑丒丑丗丗万丘丏() { }

	private void 丛专丕上世丛丙丝三() { }

	private void 丞丗丂丆丆丐丗丏丂() { }

	private void 丟丄丏丅丛丌丒七丈() { }

}
