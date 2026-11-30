//Type is in global namespace

public abstract class UIBasicSprite : UIWidget
{
	internal enum 丂三三丌下丆丏丘丞 : int
	{
		Horizontal = 0,
		Vertical = 1,
		Radial90 = 2,
		Radial180 = 3,
		Radial360 = 4,
	}

	internal enum 丌丛丁且丆丝丏丟下 : int
	{
		Nothing = 0,
		Horizontally = 1,
		Vertically = 2,
		Both = 3,
	}

	internal enum 丒丘不丝丄东丏丘丝 : int
	{
		Invisible = 0,
		Sliced = 1,
		Tiled = 2,
	}

	internal enum 丒丛丗不丛丞万与业 : int
	{
		Simple = 0,
		Sliced = 1,
		Tiled = 2,
		Filled = 3,
		Advanced = 4,
	}

	protected static Vector2[] 丙丈世丂专丛丌丁万; //Field offset: 0x0
	protected static Vector2[] 世下且下且丝丗丗不; //Field offset: 0x8
	[HideInInspector]
	[SerializeField]
	protected 丒丛丗不丛丞万与业 mType; //Field offset: 0x180
	[HideInInspector]
	[SerializeField]
	protected 丂三三丌下丆丏丘丞 mFillDirection; //Field offset: 0x184
	[HideInInspector]
	[Range(0, 1)]
	[SerializeField]
	protected float mFillAmount; //Field offset: 0x188
	[HideInInspector]
	[SerializeField]
	protected bool mInvert; //Field offset: 0x18C
	[HideInInspector]
	[SerializeField]
	protected 丌丛丁且丆丝丏丟下 mFlip; //Field offset: 0x190
	private Rect 丙下丗丗且专丈丂下; //Field offset: 0x194
	private Rect 东丝不与丐且丆丙下; //Field offset: 0x1A4
	public 丒丘不丝丄东丏丘丝 centerType; //Field offset: 0x1B4
	public 丒丘不丝丄东丏丘丝 leftType; //Field offset: 0x1B8
	public 丒丘不丝丄东丏丘丝 rightType; //Field offset: 0x1BC
	public 丒丘不丝丄东丏丘丝 bottomType; //Field offset: 0x1C0
	public 丒丘不丝丄东丏丘丝 topType; //Field offset: 0x1C4

	public 丌丛丁且丆丝丏丟下 丁丞丈丝丙丅不丛万
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public bool 三万上专丛上丞丝世
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public 丂三三丌下丆丏丘丞 下丄丝丕万丐丑丌丞
	{
		 get { } //Length: 7
		 set { } //Length: 19
	}

	public float 丌丆丛与丙丕丑三且
	{
		 get { } //Length: 9
		 set { } //Length: 57
	}

	public bool 不三下丑专丅丗业丟
	{
		 get { } //Length: 97
	}

	public override float 与且与丟丘丄丙与世
	{
		 get { } //Length: 9
	}

	private Vector4 丏丈七七万丈丟丈丑
	{
		private get { } //Length: 442
	}

	public virtual int 丏世丒丝万丙且上一
	{
		 get { } //Length: 207
	}

	public override 丒丛丗不丛丞万与业 专万丁丌且丌万丟丘
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	private Color32 世丂专丗丐丂丒东三
	{
		private get { } //Length: 532
	}

	public virtual int 业万丐万丕丘丗丟且
	{
		 get { } //Length: 211
	}

	public override bool 业丈与丅专不与下丝
	{
		 get { } //Length: 3
	}

	private static UIBasicSprite() { }

	protected UIBasicSprite() { }

	public float get_fillAmount() { }

	public 丂三三丌下丆丏丘丞 get_fillDirection() { }

	public 丌丛丁且丆丝丏丟下 get_flip() { }

	public bool get_hasBorder() { }

	public bool get_invert() { }

	public virtual int get_minHeight() { }

	public virtual int get_minWidth() { }

	public override float get_pixelSize() { }

	public override bool get_premultipliedAlpha() { }

	public override 丒丛丗不丛丞万与业 get_type() { }

	public void set_fillAmount(float 丞丟丟上七丗不下丐) { }

	public void set_fillDirection(丂三三丌下丆丏丘丞 丞丟丟上七丗不下丐) { }

	public void set_flip(丌丛丁且丆丝丏丟下 丞丟丟上七丗不下丐) { }

	public void set_invert(bool 丞丟丟上七丗不下丐) { }

	public override void set_type(丒丛丗不丛丞万与业 丞丟丟上七丗不下丐) { }

	private void 丂丁上丝丂丌且世三(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	private Color32 丆东丝丑丕丗丝且丅() { }

	private void 三丅丑丟世一一丕上(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	private void 丌丏与丗丕万丝三东(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	private Vector4 丐一丙丁丌丘丗与丑() { }

	private void 丐三丟丛不丛丆不上(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	private void 丑万且丝丐业上丅丄(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	private static bool 丗丛万且下丞丘专丛(Vector2[] 丐七丙丈东丐丙丒丞, Vector2[] 丘丐东万专世丈丗丛, float 丑一业丈东七丈三不, bool 三万上专丛上丞丝世, int 丌丞丏不且丞丟不丁) { }

	private static void 丗丛万且下丞丘专丛(Vector2[] 丐七丙丈东丐丙丒丞, float 丟上丝丛不丁东专丑, float 丙东不丅世丄丁专三, bool 三万上专丛上丞丝世, int 丌丞丏不且丞丟不丁) { }

	protected void 业丁丞上丅丕专三丄(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁, Rect 丑丞丂世丒丁丄与丒, Rect 丟丙丄丗专丕上下丄) { }

	private static void 业丁丞上丅丕专三丄(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁, float 七丗与丐世丒七七丅, float 七一三丒专丆丒丝丟, float 万世世丏丈丏下丁与, float 丌专丛丝丗丕丗丁东, float 丂丙不丌专与丂且世, float 丕丛专丁且七丟丂丒, float 下三丏丐世丞世丑丂, float 丅下丁万丄丈七丄上, Color 一东上上丐与丘丐东) { }

}
