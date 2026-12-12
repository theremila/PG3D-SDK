//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Widget")]
[ExecuteInEditMode]
public class UIWidget : UIRect
{
	internal sealed class 七丛丄丐丌专丌丘丆 : MulticastDelegate
	{

		public 七丛丄丐丌专丌丘丆(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(Vector3 东丁不丄丆业丟丌丂, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override bool EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override bool Invoke(Vector3 东丁不丄丆业丟丌丂) { }

	}

	internal enum 丄丗丕一丘丟丌丝专 : int
	{
		TopLeft = 0,
		Top = 1,
		TopRight = 2,
		Left = 3,
		Center = 4,
		Right = 5,
		BottomLeft = 6,
		Bottom = 7,
		BottomRight = 8,
	}

	internal sealed class 不丆专业丄且丘丘专 : MulticastDelegate
	{

		public 不丆专业丄且丘丘专(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(UIWidget 一丟业丝七丕与三东, int 丒不下丛丗丂丟丁丑, 专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(UIWidget 一丟业丝七丕与三东, int 丒不下丛丗丂丟丁丑, 专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	}

	internal enum 丘丁丂七丙三丘丟丑 : int
	{
		Free = 0,
		BasedOnWidth = 1,
		BasedOnHeight = 2,
	}

	internal sealed class 丝丄万上丈丛三丌丗 : MulticastDelegate
	{

		public 丝丄万上丈丛三丌丗(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	[SerializeField]
	private bool _isMinimapLabel; //Field offset: 0x98
	[HideInInspector]
	[SerializeField]
	protected Color mColor; //Field offset: 0x9C
	[HideInInspector]
	[SerializeField]
	protected 丄丗丕一丘丟丌丝专 mPivot; //Field offset: 0xAC
	[HideInInspector]
	[SerializeField]
	protected int mWidth; //Field offset: 0xB0
	[HideInInspector]
	[SerializeField]
	protected int mHeight; //Field offset: 0xB4
	[HideInInspector]
	[SerializeField]
	protected int mDepth; //Field offset: 0xB8
	public 丝丄万上丈丛三丌丗 onChange; //Field offset: 0xC0
	public 丟且七丄一丄丙丅丕 mOnRender; //Field offset: 0xC8
	public bool autoResizeBoxCollider; //Field offset: 0xD0
	public bool hideIfOffScreen; //Field offset: 0xD1
	public 丘丁丂七丙三丘丟丑 keepAspectRatio; //Field offset: 0xD4
	public float aspectRatio; //Field offset: 0xD8
	public UIPanel panel; //Field offset: 0xE0
	public 丂丗下丈丘下丒业丄 geometry; //Field offset: 0xE8
	public bool fillGeometry; //Field offset: 0xF0
	protected bool 丝且丐丄丌丗丘丁且; //Field offset: 0xF1
	protected Vector4 东丏丒丄丆丏世丛与; //Field offset: 0xF4
	private Matrix4x4 且丆上丛丌下业丑东; //Field offset: 0x104
	private bool 丒丐三丙专丟丌丐丄; //Field offset: 0x144
	private bool 丒与丛丈丐丒业丙丌; //Field offset: 0x145
	private bool 丕丒与丝丈上东丐丐; //Field offset: 0x146
	private float 丗专丈下一丅丐丈丆; //Field offset: 0x148
	private bool 下与丟丘七三丐与业; //Field offset: 0x14C
	public UIDrawCall drawCall; //Field offset: 0x150
	protected Vector3[] 丅三东丌丂丟一世丛; //Field offset: 0x158
	private int 下丟七丒丏丐东业丌; //Field offset: 0x160
	private int 丌丁丞万下丟丘丞丙; //Field offset: 0x164
	private Vector3 丐丁且与丂世丒且丆; //Field offset: 0x168
	private Vector3 丑业丄丁丄丝丆丑丝; //Field offset: 0x174

	public Color color
	{
		 get { } //Length: 14
		 set { } //Length: 170
	}

	public 丄丗丕一丘丟丌丝专 一三丛丆与七与万丗
	{
		 get { } //Length: 7
		 set { } //Length: 491
	}

	public override int 一丙不上三东业丗丙
	{
		 get { } //Length: 6
	}

	public virtual Vector3[] 丁丗一丗业丅且专丟
	{
		 get { } //Length: 547
	}

	public Vector3 丁丙上七上丄七丙丟
	{
		 get { } //Length: 159
	}

	public bool 七丏七丘一万丕丑丑
	{
		 get { } //Length: 54
	}

	public override Vector4 丄业丕万上丙专丗丘
	{
		 get { } //Length: 401
	}

	public 丄丗丕一丘丟丌丝专 丆丗丄丗丝丌丞丅丌
	{
		 get { } //Length: 7
		 set { } //Length: 73
	}

	public override Texture 丆东专丁丅丈丛丐专
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public override Shader 万专丝丌丙东丅专丌
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	[Obsolete("There is no relative scale anymore. Widgets now have width and height instead")]
	public Vector2 万且上丘丞丄东丈七
	{
		 get { } //Length: 69
	}

	public bool 丐丑丒下丁丞上上丑
	{
		 get { } //Length: 125
	}

	public Vector2 丐世丙丄与世丞丌业
	{
		 get { } //Length: 13
	}

	public override Material 丑业三丛丞丝丑丈三
	{
		 get { } //Length: 3
		 set { } //Length: 142
	}

	public int 丗丅不丝万丝丂丁上
	{
		 get { } //Length: 7
		 set { } //Length: 619
	}

	public int 丗与东七丂丂不世万
	{
		 get { } //Length: 7
		 set { } //Length: 309
	}

	public override int 丗丏丑东三丐丛丆丏
	{
		 get { } //Length: 6
	}

	public virtual float 丗丑丝丛不丄业丁万
	{
		 get { } //Length: 9
		 set { } //Length: 46
	}

	public Vector3 丗丘丂东丐丁东丟丆
	{
		 get { } //Length: 258
	}

	public 丟且七丄一丄丙丅丕 且丄丁丒七丛丞丌丄
	{
		 get { } //Length: 8
		 set { } //Length: 527
	}

	public bool 世一丙与不业丅丌丛
	{
		 get { } //Length: 273
	}

	public int 丘不丙专丅丛七七东
	{
		 get { } //Length: 202
	}

	public override Vector4 业万丗三三万丒不一
	{
		 get { } //Length: 66
		 set { } //Length: 3
	}

	public Vector4 东丝丄三丐一业丞丆
	{
		 get { } //Length: 14
		 set { } //Length: 181
	}

	public override Vector2 丝世丑专丂业与丆专
	{
		 get { } //Length: 88
	}

	public override Texture 丝丝丒且丈丙丛东丑
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public virtual Vector3[] 丞丏丐丘不丁丌丏丘
	{
		 get { } //Length: 294
	}

	public int 丟且丗与丙丛七丗万
	{
		 get { } //Length: 7
		 set { } //Length: 622
	}

	public UIWidget() { }

	protected virtual void Awake() { }

	public Bounds CalculateBounds(Transform 业丟世专下上业一丅) { }

	public Bounds CalculateBounds() { }

	public float CalculateCumulativeAlpha(int 丞丟丌三上三一丏且) { }

	public virtual float CalculateFinalAlpha(int 丞丟丌三上三一丏且) { }

	public void CheckLayer() { }

	public UIPanel CreatePanel() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int FullCompareFunc(UIWidget 丅丄丆且丑丕七丂丞, UIWidget 七丅与东与丌与丌丒) { }

	public virtual float get_alpha() { }

	public override Vector4 get_border() { }

	public Color get_color() { }

	public int get_depth() { }

	public override Vector4 get_drawingDimensions() { }

	public Vector4 get_drawRegion() { }

	public bool get_hasBoxCollider() { }

	public bool get_hasVertices() { }

	public int get_height() { }

	public bool get_isVisible() { }

	public Vector3 get_localCenter() { }

	public virtual Vector3[] get_localCorners() { }

	public override Vector2 get_localSize() { }

	public override Texture get_mainTexture() { }

	public override Material get_material() { }

	public override int get_minHeight() { }

	public override int get_minWidth() { }

	public 丟且七丄一丄丙丅丕 get_onRender() { }

	public 丄丗丕一丘丟丌丝专 get_pivot() { }

	public Vector2 get_pivotOffset() { }

	public 丄丗丕一丘丟丌丝专 get_rawPivot() { }

	public int get_raycastDepth() { }

	public Vector2 get_relativeSize() { }

	public override Shader get_shader() { }

	public override Texture get_textureAlpha() { }

	public int get_width() { }

	public Vector3 get_worldCenter() { }

	public virtual Vector3[] get_worldCorners() { }

	public virtual Vector3[] GetSides(Transform 下丕丙专丕丅且丅丝) { }

	public virtual void Invalidate(bool 丝与且万东丄丛丗专) { }

	public override void MakePixelPerfect() { }

	public override void MarkAsChanged() { }

	private void OnApplicationPause(bool 三丄丁丞丗丛上丁业) { }

	private void OnDestroy() { }

	protected virtual void OnDisable() { }

	public override void OnFill(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int PanelCompareFunc(UIWidget 丅丄丆且丑丕七丂丞, UIWidget 七丅与东与丌与丌丒) { }

	public virtual void ParentHasChanged() { }

	public void RemoveFromPanel() { }

	public void ResizeCollider() { }

	public virtual void set_alpha(float 丞丟丙丅下万丒丙七) { }

	public override void set_border(Vector4 丞丟丙丅下万丒丙七) { }

	public void set_color(Color value) { }

	public void set_depth(int 丞丟丙丅下万丒丙七) { }

	public void set_drawRegion(Vector4 丞丟丙丅下万丒丙七) { }

	public void set_height(int 丞丟丙丅下万丒丙七) { }

	public override void set_mainTexture(Texture 丞丟丙丅下万丒丙七) { }

	public override void set_material(Material 丞丟丙丅下万丒丙七) { }

	public void set_onRender(丟且七丄一丄丙丅丕 丞丟丙丅下万丒丙七) { }

	public void set_pivot(丄丗丕一丘丟丌丝专 丞丟丙丅下万丒丙七) { }

	public void set_rawPivot(丄丗丕一丘丟丌丝专 丞丟丙丅下万丒丙七) { }

	public override void set_shader(Shader 丞丟丙丅下万丒丙七) { }

	public override void set_textureAlpha(Texture 丞丟丙丅下万丒丙七) { }

	public void set_width(int 丞丟丙丅下万丒丙七) { }

	public void SetDimensions(int 丘丒业丂丙丆丒丂丝, int 专业一丐丈丂且丛丅) { }

	public void SetDirty() { }

	public virtual void SetRect(float 丛丟丆丅丆丞丟丗丁, float 世下业丈东丟万丝丂, float 丗丅不丝万丝丂丁上, float 丟且丗与丙丛七丗万) { }

	public bool UpdateGeometry(int 丐上与七不丑且下上) { }

	public bool UpdateTransform(int 丐上与七不丑且下上) { }

	public bool UpdateVisibility(bool 丝丌上不丕丅万丗丙, bool 万丏丁丈丘丝专丐专) { }

	public void WriteToBuffers(专丒三丂丘丞三三丂<Vector3> 丁丌不上丏丆东万东, 专丒三丂丘丞三三丂<Vector2> 丕丛丐丘业七专世三, 专丒三丂丘丞三三丂<Color32> 不丆上东丆东丘丆丒, 专丒三丂丘丞三三丂<Vector3> 上业丕丞世专三丌丌, 专丒三丂丘丞三三丂<Vector4> 丝丟丟下七丟三且丞) { }

	protected virtual void 丅丞丒万丛业丟专专() { }

	protected override void 下丐丐且丁七丐丂丗() { }

	protected virtual void 下东三丏与专万且丟() { }

	protected virtual void 丌丑丒丑丗丗万丘丏() { }

	protected void 丕丑世丙东与丝下丕(int 丞丟丌三上三一丏且) { }

	protected virtual void 世丆丑丛丗丒丅丁三() { }

}
