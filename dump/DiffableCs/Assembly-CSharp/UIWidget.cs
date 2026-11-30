//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Widget")]
[ExecuteInEditMode]
public class UIWidget : UIRect
{
	internal sealed class 丄丙世丗丅上丌丑业 : MulticastDelegate
	{

		public 丄丙世丗丅上丌丑业(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(Vector3 丘丒一东与世不丌与, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override bool EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override bool Invoke(Vector3 丘丒一东与世不丌与) { }

	}

	internal sealed class 丈丟丑业丁丗丏不丟 : MulticastDelegate
	{

		public 丈丟丑业丁丗丏不丟(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(UIWidget 东丟丏业丅且丞一一, int 丛丛丘东一一丕丆丈, 丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(UIWidget 东丟丏业丅且丞一一, int 丛丛丘东一一丕丆丈, 丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	}

	internal enum 三与丂丟业丒七上丞 : int
	{
		Free = 0,
		BasedOnWidth = 1,
		BasedOnHeight = 2,
	}

	internal enum 与与丗丟下丌丟丙丛 : int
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

	internal sealed class 丛业丟丂丕丄世丑丆 : MulticastDelegate
	{

		public 丛业丟丂丕丄世丑丆(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	[SerializeField]
	private bool _isMinimapLabel; //Field offset: 0x98
	[HideInInspector]
	[SerializeField]
	protected Color mColor; //Field offset: 0x9C
	[HideInInspector]
	[SerializeField]
	protected 与与丗丟下丌丟丙丛 mPivot; //Field offset: 0xAC
	[HideInInspector]
	[SerializeField]
	protected int mWidth; //Field offset: 0xB0
	[HideInInspector]
	[SerializeField]
	protected int mHeight; //Field offset: 0xB4
	[HideInInspector]
	[SerializeField]
	protected int mDepth; //Field offset: 0xB8
	public 丛业丟丂丕丄世丑丆 onChange; //Field offset: 0xC0
	public 丏丏七丘与丑丕丐东 mOnRender; //Field offset: 0xC8
	public bool autoResizeBoxCollider; //Field offset: 0xD0
	public bool hideIfOffScreen; //Field offset: 0xD1
	public 三与丂丟业丒七上丞 keepAspectRatio; //Field offset: 0xD4
	public float aspectRatio; //Field offset: 0xD8
	public UIPanel panel; //Field offset: 0xE0
	public 万专丄丄丈丄且丐东 geometry; //Field offset: 0xE8
	public bool fillGeometry; //Field offset: 0xF0
	protected bool 七丈丄丌丒丁丁丈一; //Field offset: 0xF1
	protected Vector4 世下与丐东丐丆不下; //Field offset: 0xF4
	private Matrix4x4 不业丆上丌一丘且丛; //Field offset: 0x104
	private bool 丝丅丆上且丞丏世丞; //Field offset: 0x144
	private bool 且上丈丒丙丏且丂丝; //Field offset: 0x145
	private bool 丌一丝丄与丁丑丕与; //Field offset: 0x146
	private float 丅丒丐丑丕丏丛丕丟; //Field offset: 0x148
	private bool 不丆丅世且与七丝丏; //Field offset: 0x14C
	public UIDrawCall drawCall; //Field offset: 0x150
	protected Vector3[] 丅业东世丞丒下上不; //Field offset: 0x158
	private int 丁七丙丈丐丄丗丁丑; //Field offset: 0x160
	private int 下丏专与丞三丛丆与; //Field offset: 0x164
	private Vector3 七丂万三丞上丑丕下; //Field offset: 0x168
	private Vector3 丌不丟丈且丞下丑丒; //Field offset: 0x174

	public Color color
	{
		 get { } //Length: 14
		 set { } //Length: 170
	}

	public 与与丗丟下丌丟丙丛 一丅丅丂不三下丈丝
	{
		 get { } //Length: 7
		 set { } //Length: 73
	}

	public override Vector2 丁丌下丂专丕丈丈丐
	{
		 get { } //Length: 88
	}

	public int 丂丈丛世丒丟丐一不
	{
		 get { } //Length: 7
		 set { } //Length: 622
	}

	public int 丄世一丏世与丟丝丑
	{
		 get { } //Length: 7
		 set { } //Length: 309
	}

	[Obsolete("There is no relative scale anymore. Widgets now have width and height instead")]
	public Vector2 丅与丝且丗且万下一
	{
		 get { } //Length: 69
	}

	public bool 下丗丗丒丘世丘丛丞
	{
		 get { } //Length: 125
	}

	public override Texture 与丙上丁丁下丕丞丈
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public Vector2 与丞三丈丞上不丗丒
	{
		 get { } //Length: 13
	}

	public override int 丏世丒丝万丙且上一
	{
		 get { } //Length: 6
	}

	public override Material 丒丐丘丞七丅丁丙丛
	{
		 get { } //Length: 3
		 set { } //Length: 142
	}

	public override Vector4 丒且万下且丏三丆丅
	{
		 get { } //Length: 401
	}

	public Vector3 丗丂丑丕丒丄下丏丞
	{
		 get { } //Length: 159
	}

	public 与与丗丟下丌丟丙丛 且万丏丂丆丘东丈丆
	{
		 get { } //Length: 7
		 set { } //Length: 491
	}

	public virtual Vector3[] 且下丈不丘世丄专东
	{
		 get { } //Length: 547
	}

	public Vector4 且下业一下丏丟丏丙
	{
		 get { } //Length: 14
		 set { } //Length: 181
	}

	public int 且丕上东丈业丙丟业
	{
		 get { } //Length: 202
	}

	public override Vector4 丕丒不七丛丆丛丆三
	{
		 get { } //Length: 66
		 set { } //Length: 3
	}

	public bool 丘丑丅世丛丒丂丈下
	{
		 get { } //Length: 273
	}

	public int 丘丒下丛丒丂丅丄丐
	{
		 get { } //Length: 7
		 set { } //Length: 739
	}

	public override int 业万丐万丕丘丗丟且
	{
		 get { } //Length: 6
	}

	public virtual Vector3[] 业上丒且且专丟丏下
	{
		 get { } //Length: 294
	}

	public override Shader 丛三丂一丄丕丙三丙
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public override Texture 丛丐丝丁丏丆且丌不
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public virtual float 丝上丏一与丘丅丞丈
	{
		 get { } //Length: 9
		 set { } //Length: 46
	}

	public Vector3 丝丐三丅丕与丆丁与
	{
		 get { } //Length: 258
	}

	public bool 丞丗丐丒下七丙上业
	{
		 get { } //Length: 54
	}

	public 丏丏七丘与丑丕丐东 丟丝三丙下且丅下不
	{
		 get { } //Length: 8
		 set { } //Length: 527
	}

	public UIWidget() { }

	protected virtual void Awake() { }

	public Bounds CalculateBounds(Transform 一丏丆丙专世三丈且) { }

	public Bounds CalculateBounds() { }

	public float CalculateCumulativeAlpha(int 东且丟业上不丕且上) { }

	public virtual float CalculateFinalAlpha(int 东且丟业上不丕且上) { }

	public void CheckLayer() { }

	public UIPanel CreatePanel() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int FullCompareFunc(UIWidget 万丟一专一下与下下, UIWidget 业万丑东不丗丆下七) { }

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

	public 丏丏七丘与丑丕丐东 get_onRender() { }

	public 与与丗丟下丌丟丙丛 get_pivot() { }

	public Vector2 get_pivotOffset() { }

	public 与与丗丟下丌丟丙丛 get_rawPivot() { }

	public int get_raycastDepth() { }

	public Vector2 get_relativeSize() { }

	public override Shader get_shader() { }

	public override Texture get_textureAlpha() { }

	public int get_width() { }

	public Vector3 get_worldCenter() { }

	public virtual Vector3[] get_worldCorners() { }

	public virtual Vector3[] GetSides(Transform 万业丆万世七丅一一) { }

	public virtual void Invalidate(bool 业丈三三丁丄三世丞) { }

	public override void MakePixelPerfect() { }

	public override void MarkAsChanged() { }

	private void OnApplicationPause(bool 丈丆丄丛上且丌丁丞) { }

	private void OnDestroy() { }

	protected virtual void OnDisable() { }

	public override void OnFill(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int PanelCompareFunc(UIWidget 万丟一专一下与下下, UIWidget 业万丑东不丗丆下七) { }

	public virtual void ParentHasChanged() { }

	public void RemoveFromPanel() { }

	public void ResizeCollider() { }

	public virtual void set_alpha(float 丞丟丟上七丗不下丐) { }

	public override void set_border(Vector4 丞丟丟上七丗不下丐) { }

	public void set_color(Color value) { }

	public void set_depth(int 丞丟丟上七丗不下丐) { }

	public void set_drawRegion(Vector4 丞丟丟上七丗不下丐) { }

	public void set_height(int 丞丟丟上七丗不下丐) { }

	public override void set_mainTexture(Texture 丞丟丟上七丗不下丐) { }

	public override void set_material(Material 丞丟丟上七丗不下丐) { }

	public void set_onRender(丏丏七丘与丑丕丐东 丞丟丟上七丗不下丐) { }

	public void set_pivot(与与丗丟下丌丟丙丛 丞丟丟上七丗不下丐) { }

	public void set_rawPivot(与与丗丟下丌丟丙丛 丞丟丟上七丗不下丐) { }

	public override void set_shader(Shader 丞丟丟上七丗不下丐) { }

	public override void set_textureAlpha(Texture 丞丟丟上七丗不下丐) { }

	public void set_width(int 丞丟丟上七丗不下丐) { }

	public void SetDimensions(int 三丝丏万丒丆丙丟丙, int 丞丟丂世丑业丝丅上) { }

	public void SetDirty() { }

	public virtual void SetRect(float 丈丞丗丞丞丂世丆丒, float 丅三丟丌不丙丙丆世, float 丘丒下丛丒丂丅丄丐, float 丂丈丛世丒丟丐一不) { }

	public bool UpdateGeometry(int 丅丗世下业七丅丕丒) { }

	public bool UpdateTransform(int 丅丗世下业七丅丕丒) { }

	public bool UpdateVisibility(bool 且专丅下且丟丒下丄, bool 丐丐丞丌丗丏丘与上) { }

	public void WriteToBuffers(丞丛与丝丒丆上丘不<Vector3> 一丞下三丏丅下丑丘, 丞丛与丝丒丆上丘不<Vector2> 丅丑不丈丈世丕丟东, 丞丛与丝丒丆上丘不<Color32> 且丗丌东丕东丏三丙, 丞丛与丝丒丆上丘不<Vector3> 世与丘丛丛丐万丑与, 丞丛与丝丒丆上丘不<Vector4> 丑世万丝与上七丗丗) { }

	protected virtual void 丌丅丆丘万丈七丞三() { }

	protected virtual void 与且下丐丏且丗丛一() { }

	protected virtual void 世丛七丙世专丅丝一() { }

	protected override void 东丗与东丝丄丐业专() { }

	protected void 东且丑丘丅下丄且丅(int 东且丟业上不丕且上) { }

	protected virtual void 丝丂一世丛三丘丏万() { }

}
