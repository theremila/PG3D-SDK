//Type is in global namespace

public abstract class UIBasicSprite : UIWidget
{
	internal enum 一万丅丞万丏丌且与 : int
	{
		Invisible = 0,
		Sliced = 1,
		Tiled = 2,
	}

	internal enum 丏丝丙不丄与下丞专 : int
	{
		Simple = 0,
		Sliced = 1,
		Tiled = 2,
		Filled = 3,
		Advanced = 4,
	}

	internal enum 丒上丈丝丄丈下丑丆 : int
	{
		Nothing = 0,
		Horizontally = 1,
		Vertically = 2,
		Both = 3,
	}

	internal enum 业丈下丂丂丈丟丈丛 : int
	{
		Horizontal = 0,
		Vertical = 1,
		Radial90 = 2,
		Radial180 = 3,
		Radial360 = 4,
	}

	protected static Vector2[] 丘丛东专丕丑七丂丁; //Field offset: 0x0
	protected static Vector2[] 上专丈丟丕上丗丘丞; //Field offset: 0x8
	[HideInInspector]
	[SerializeField]
	protected 丏丝丙不丄与下丞专 mType; //Field offset: 0x180
	[HideInInspector]
	[SerializeField]
	protected 业丈下丂丂丈丟丈丛 mFillDirection; //Field offset: 0x184
	[HideInInspector]
	[Range(0, 1)]
	[SerializeField]
	protected float mFillAmount; //Field offset: 0x188
	[HideInInspector]
	[SerializeField]
	protected bool mInvert; //Field offset: 0x18C
	[HideInInspector]
	[SerializeField]
	protected 丒上丈丝丄丈下丑丆 mFlip; //Field offset: 0x190
	private Rect 业丝丟丅上下丁丆丘; //Field offset: 0x194
	private Rect 一丑东专丂丄丟世丂; //Field offset: 0x1A4
	public 一万丅丞万丏丌且与 centerType; //Field offset: 0x1B4
	public 一万丅丞万丏丌且与 leftType; //Field offset: 0x1B8
	public 一万丅丞万丏丌且与 rightType; //Field offset: 0x1BC
	public 一万丅丞万丏丌且与 bottomType; //Field offset: 0x1C0
	public 一万丅丞万丏丌且与 topType; //Field offset: 0x1C4

	public override bool 一丏丞下丛丒丐一丅
	{
		 get { } //Length: 3
	}

	public virtual int 一丙不上三东业丗丙
	{
		 get { } //Length: 207
	}

	public override float 丅万丛丟专丕丘丐丐
	{
		 get { } //Length: 9
	}

	public bool 不业丄东东丄世七东
	{
		 get { } //Length: 97
	}

	public override 丏丝丙不丄与下丞专 丐丄丈业丆七丆不丕
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public bool 丑丁丞丄丙丄丞丒东
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	private Vector4 丑上上丞丂三丘丂丑
	{
		private get { } //Length: 442
	}

	public virtual int 丗丏丑东三丐丛丆丏
	{
		 get { } //Length: 211
	}

	public 丒上丈丝丄丈下丑丆 丕三业下丞三丄丟丑
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public 业丈下丂丂丈丟丈丛 世与丛丛丙丞上万丌
	{
		 get { } //Length: 7
		 set { } //Length: 19
	}

	public float 东三世世东不丄丝丄
	{
		 get { } //Length: 9
		 set { } //Length: 57
	}

	private Color32 丞丌上三万丒世丐万
	{
		private get { } //Length: 532
	}

	private static UIBasicSprite() { }

	protected UIBasicSprite() { }

	public float get_fillAmount() { }

	public 业丈下丂丂丈丟丈丛 get_fillDirection() { }

	public 丒上丈丝丄丈下丑丆 get_flip() { }

	public bool get_hasBorder() { }

	public bool get_invert() { }

	public virtual int get_minHeight() { }

	public virtual int get_minWidth() { }

	public override float get_pixelSize() { }

	public override bool get_premultipliedAlpha() { }

	public override 丏丝丙不丄与下丞专 get_type() { }

	public void set_fillAmount(float 丞丟丙丅下万丒丙七) { }

	public void set_fillDirection(业丈下丂丂丈丟丈丛 丞丟丙丅下万丒丙七) { }

	public void set_flip(丒上丈丝丄丈下丑丆 丞丟丙丅下万丒丙七) { }

	public void set_invert(bool 丞丟丙丅下万丒丙七) { }

	public override void set_type(丏丝丙不丄与下丞专 丞丟丙丅下万丒丙七) { }

	private static bool 上丗丒丄丁东丗三丛(Vector2[] 丝丑且丒丏七丛丅一, Vector2[] 丝专丅丟丞丘一丐与, float 丒与丕丆丝与下丘丂, bool 丑丁丞丄丙丄丞丒东, int 丄丟东三丕一丘丄丈) { }

	private static void 上丗丒丄丁东丗三丛(Vector2[] 丝丑且丒丏七丛丅一, float 世七一七丛丂七丌丑, float 丑丌一丝丙一丑丗丗, bool 丑丁丞丄丙丄丞丒东, int 丄丟东三丕一丘丄丈) { }

	private void 丌东且七丄业业丂丑(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	private Vector4 不丂一丝丂东丕丌丄() { }

	protected void 丐且世万丏世丘一丌(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐, Rect 丁三七世三一一不丟, Rect 万丒丐丛万丄丏丙丒) { }

	private static void 丐且世万丏世丘一丌(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐, float 下世丝丁且丟丕丁丑, float 丝业丘业丐世三万万, float 东且专东丟丙丘丅丝, float 丐丑丟丏且东与专东, float 丈丒丄与丞业丕丅丅, float 丕三七丕丅三丏丑丞, float 丙且与丅丌丟一一东, float 丂东丈上三与不万专, Color 丌丝丅丈丛丑下丕丐) { }

	private void 丕丒丌丟丈七世一与(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	private void 丕丕丈丐丄东业上下(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	private void 丛专丗且丐与丆丛东(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	private Color32 东业丐丂丒丞业不七() { }

	private void 丝丌丁世丛丂七丗丈(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

}
