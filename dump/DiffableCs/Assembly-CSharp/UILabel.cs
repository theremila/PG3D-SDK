//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Label")]
[ExecuteInEditMode]
public class UILabel : UIWidget
{
	internal enum 丈丁万下丙与业丞丞 : int
	{
		Never = 0,
		OnDesktop = 1,
		Always = 2,
	}

	internal enum 三丞丄下丒丑丌专一 : int
	{
		ShrinkContent = 0,
		ClampContent = 1,
		ResizeFreely = 2,
		ResizeHeight = 3,
	}

	internal enum 丒丙与东丞丄一且专 : int
	{
		None = 0,
		Shadow = 1,
		Outline = 2,
		Outline8 = 3,
	}

	private static 丞丛与丝丒丆上丘不<UILabel> 丑丑万丈丑万丏丒万; //Field offset: 0x0
	private static Dictionary<Font, Int32> 专丑丆丆上丙上丆丏; //Field offset: 0x8
	private static List<UIDrawCall> 丙上一且丑丅丂丆且; //Field offset: 0x10
	private static bool 丐丐丘丂上丟且丁丂; //Field offset: 0x18
	private static 丞丛与丝丒丆上丘不<Vector3> 世丌丑业专丈丅丏不; //Field offset: 0x20
	private static 丞丛与丝丒丆上丘不<Int32> 与丗与上丕丆丟上丟; //Field offset: 0x28
	private static 丞丛与丝丒丆上丘不<Vector3> 丂丄且丁丅七与丛丄; //Field offset: 0x30
	private static 丞丛与丝丒丆上丘不<Vector2> 丞丈丝丄万世上丅不; //Field offset: 0x38
	private static 丞丛与丝丒丆上丘不<Color32> 丏丝丝丐丆丗丕下专; //Field offset: 0x40
	public 丈丁万下丙与业丞丞 keepCrispWhenShrunk; //Field offset: 0x180
	[HideInInspector]
	[SerializeField]
	private Font mTrueTypeFont; //Field offset: 0x188
	[HideInInspector]
	[SerializeField]
	public bool nickNameValidator; //Field offset: 0x190
	[HideInInspector]
	[SerializeField]
	private UIFont mFont; //Field offset: 0x198
	[HideInInspector]
	[Multiline(6)]
	[SerializeField]
	private string mText; //Field offset: 0x1A0
	[HideInInspector]
	[SerializeField]
	private string mTextTerm; //Field offset: 0x1A8
	[HideInInspector]
	[SerializeField]
	private string mFontTerm; //Field offset: 0x1B0
	[HideInInspector]
	[SerializeField]
	private int mFontSize; //Field offset: 0x1B8
	[HideInInspector]
	[SerializeField]
	private FontStyle mFontStyle; //Field offset: 0x1BC
	[HideInInspector]
	[SerializeField]
	private 丅丆丝专丕丅丁丅七 mAlignment; //Field offset: 0x1C0
	[HideInInspector]
	[SerializeField]
	private bool mEncoding; //Field offset: 0x1C4
	[HideInInspector]
	[SerializeField]
	private int mMaxLineCount; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private 丒丙与东丞丄一且专 mEffectStyle; //Field offset: 0x1CC
	[HideInInspector]
	[SerializeField]
	private Color mEffectColor; //Field offset: 0x1D0
	[HideInInspector]
	[SerializeField]
	private 丁万丘丌世不世丙与 mSymbols; //Field offset: 0x1E0
	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance; //Field offset: 0x1E4
	[HideInInspector]
	[SerializeField]
	private 三丞丄下丒丑丌专一 mOverflow; //Field offset: 0x1EC
	[HideInInspector]
	[SerializeField]
	private Material mMaterial; //Field offset: 0x1F0
	[HideInInspector]
	[SerializeField]
	private bool mApplyGradient; //Field offset: 0x1F8
	[HideInInspector]
	[SerializeField]
	private Color mGradientTop; //Field offset: 0x1FC
	[HideInInspector]
	[SerializeField]
	private Color mGradientBottom; //Field offset: 0x20C
	[HideInInspector]
	[SerializeField]
	private int mSpacingX; //Field offset: 0x21C
	[HideInInspector]
	[SerializeField]
	private int mSpacingY; //Field offset: 0x220
	[HideInInspector]
	[SerializeField]
	private bool mUseFloatSpacing; //Field offset: 0x224
	[HideInInspector]
	[SerializeField]
	private float mFloatSpacingX; //Field offset: 0x228
	[HideInInspector]
	[SerializeField]
	private float mFloatSpacingY; //Field offset: 0x22C
	[HideInInspector]
	[SerializeField]
	private bool mOverflowEllipsis; //Field offset: 0x230
	[HideInInspector]
	[SerializeField]
	private bool neverActLikeOutline8; //Field offset: 0x231
	[HideInInspector]
	[SerializeField]
	private bool mShrinkToFit; //Field offset: 0x232
	[HideInInspector]
	[SerializeField]
	private int mMaxLineWidth; //Field offset: 0x234
	[HideInInspector]
	[SerializeField]
	private int mMaxLineHeight; //Field offset: 0x238
	[HideInInspector]
	[SerializeField]
	private float mLineWidth; //Field offset: 0x23C
	[HideInInspector]
	[SerializeField]
	private bool mMultiline; //Field offset: 0x240
	private Font 丅丕丐不丕七丛三丝; //Field offset: 0x248
	private float 下丂三与丅世丛一丏; //Field offset: 0x250
	private bool 丞上丒丟业世专丙业; //Field offset: 0x254
	private string 丕丐丑东丏与丈东三; //Field offset: 0x258
	private bool 丟丁且丁丂丟丙丘丒; //Field offset: 0x260
	private Vector2 下东丑丛丟丂与丛不; //Field offset: 0x264
	private float 世丁丁丗万丁丆丗丘; //Field offset: 0x26C
	private int 且丌丛且丛丛丙丂丞; //Field offset: 0x270
	private int 丗世丞丙丗专一丄丈; //Field offset: 0x274
	private int 丘万东万上丌丐丂丐; //Field offset: 0x278
	[SerializeField]
	private List<UILabel> copyTo; //Field offset: 0x280
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0x288

	public virtual Vector2 丁丌下丂专丕丈丈丐
	{
		 get { } //Length: 46
	}

	public string 丂丆丝丒丂丕丟专七
	{
		 get { } //Length: 116
	}

	public virtual bool 七一世丂丒上万丛万
	{
		 get { } //Length: 44
	}

	public int 七下丒丛丞丅与不一
	{
		 get { } //Length: 204
	}

	public Font 丄丏丏一丛丘上业上
	{
		 get { } //Length: 196
		 set { } //Length: 436
	}

	public int 丄丑丟丄丆下万丒七
	{
		 get { } //Length: 125
	}

	public int 万一丈丑丟业世丆丑
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public Vector2 万丄丝丗丑丘丑丒丞
	{
		 get { } //Length: 25
		 set { } //Length: 88
	}

	public int 万下丙丐三丑丟丐三
	{
		 get { } //Length: 7
		 set { } //Length: 61
	}

	private bool 丈三丝丁丄丁专不丈
	{
		private get { } //Length: 126
	}

	public 丁万丘丌世不世丙与 丈东三不上丄下丄丈
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public string 三上上丒东丘丝一丅
	{
		 get { } //Length: 8
		 set { } //Length: 288
	}

	public bool 上东专丏丏世丛不丁
	{
		 get { } //Length: 8
		 set { } //Length: 26
	}

	public float 上丞下三不丗不不下
	{
		 get { } //Length: 30
	}

	public object 下丁丗丑丂业丙丗丌
	{
		 get { } //Length: 20
		 set { } //Length: 649
	}

	public Vector2 下丘丛下下三丛与丘
	{
		 get { } //Length: 70
	}

	public int 不业一丁丝专丗丆丏
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public float 不丞丂丑丌下不上丒
	{
		 get { } //Length: 9
		 set { } //Length: 78
	}

	[Obsolete("Use UILabel.bitmapFont instead")]
	public UIFont 与万丅丏三丗丄专丙
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Color 与不丆丈丞丘丟世丙
	{
		 get { } //Length: 14
		 set { } //Length: 152
	}

	public Color 与东丏三上三专丈业
	{
		 get { } //Length: 14
		 set { } //Length: 152
	}

	public bool 丏与丌不丟丆丌丄丈
	{
		 get { } //Length: 11
		 set { } //Length: 46
	}

	public UIFont 丏丘业丁丘丈世一丝
	{
		 get { } //Length: 8
		 set { } //Length: 190
	}

	public 丒丙与东丞丄一且专 丏东丄丕丕丗上丝世
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public 三丞丄下丒丑丌专一 丏丝丈且三丐丕丘丝
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public bool 丑丑丌丞万不万三丑
	{
		 get { } //Length: 8
		 set { } //Length: 35
	}

	private bool 丒丅丁丁丘丄且与丂
	{
		private get { } //Length: 8
		private set { } //Length: 23
	}

	public string 丒丆丝东与不与且且
	{
		 get { } //Length: 8
	}

	public virtual Material 丒丐丘丞七丅丁丙丛
	{
		 get { } //Length: 274
		 set { } //Length: 165
	}

	public virtual Vector4 丒且万下且丏三丆丅
	{
		 get { } //Length: 77
	}

	public FontStyle 丗一丏东丙丕丆业丏
	{
		 get { } //Length: 7
		 set { } //Length: 33
	}

	[Obsolete("Use 'width' instead")]
	public int 丗丕一丑丁上且丄丄
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	[Obsolete("Use 'height' instead")]
	public int 且三丁丏丗世下专丁
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public float 且下一丗七丏万丁丟
	{
		 get { } //Length: 30
	}

	public virtual Vector3[] 且下丈不丘世丄专东
	{
		 get { } //Length: 46
	}

	public bool 且专丐丝丐七丗万不
	{
		 get { } //Length: 8
		 set { } //Length: 35
	}

	[Obsolete("Use 'overflowMethod == UILabel.Overflow.ShrinkContent' instead")]
	public bool 且丛丏丟丆且丛七一
	{
		 get { } //Length: 11
		 set { } //Length: 35
	}

	public string 丕丒丛丐万三万丈丙
	{
		 get { } //Length: 8
	}

	public 丅丆丝专丕丅丁丅七 丙丝不万下三丆丟丏
	{
		 get { } //Length: 7
		 set { } //Length: 33
	}

	public virtual Vector3[] 业上丒且且专丟丏下
	{
		 get { } //Length: 46
	}

	public bool 业不丐丂下丞不丘丝
	{
		 get { } //Length: 8
		 set { } //Length: 26
	}

	public int 丛丂丟丄丘丅上丙不
	{
		 get { } //Length: 7
		 set { } //Length: 54
	}

	private bool 丝丗业丘丄丛丈万且
	{
		private get { } //Length: 150
	}

	public float 丝丗丝一世三不丕一
	{
		 get { } //Length: 9
		 set { } //Length: 78
	}

	public virtual bool 丝丙万丟丛万与七世
	{
		 get { } //Length: 53
	}

	public Color 丞丝丕丏丆一丝丏不
	{
		 get { } //Length: 14
		 set { } //Length: 143
	}

	private static UILabel() { }

	public UILabel() { }

	public Vector2 ApplyOffset(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, int 丐丗万三丗上东丒丛) { }

	public void ApplyShadow(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁, int 丐丗万三丗上东丒丛, int 且丞丐丘世丄丕丅不, float 丈丞丗丞丞丂世丆丒, float 丅三丟丌不丙丙丆世) { }

	public void AssumeNaturalSize() { }

	public int CalculateOffsetToFit(string 三上上丒东丘丝一丅) { }

	public 丅丆丝专丕丅丁丅七 get_alignment() { }

	public object get_ambigiousFont() { }

	public bool get_applyGradient() { }

	public UIFont get_bitmapFont() { }

	public int get_defaultFontSize() { }

	public virtual Vector4 get_drawingDimensions() { }

	public Color get_effectColor() { }

	public Vector2 get_effectDistance() { }

	public float get_effectiveSpacingX() { }

	public float get_effectiveSpacingY() { }

	public 丒丙与东丞丄一且专 get_effectStyle() { }

	public int get_finalFontSize() { }

	public float get_floatSpacingX() { }

	public float get_floatSpacingY() { }

	public UIFont get_font() { }

	public int get_fontSize() { }

	public FontStyle get_fontStyle() { }

	public string get_FontTerm() { }

	public Color get_gradientBottom() { }

	public Color get_gradientTop() { }

	public virtual bool get_isAnchoredHorizontally() { }

	public virtual bool get_isAnchoredVertically() { }

	public int get_lineHeight() { }

	public int get_lineWidth() { }

	public virtual Vector3[] get_localCorners() { }

	public virtual Vector2 get_localSize() { }

	public virtual Material get_material() { }

	public int get_maxLineCount() { }

	public bool get_multiLine() { }

	public bool get_overflowEllipsis() { }

	public 三丞丄下丒丑丌专一 get_overflowMethod() { }

	public Vector2 get_printedSize() { }

	public string get_processedText() { }

	public bool get_shrinkToFit() { }

	public int get_spacingX() { }

	public int get_spacingY() { }

	public bool get_supportEncoding() { }

	public 丁万丘丌世不世丙与 get_symbolStyle() { }

	public string get_text() { }

	public string get_TextTerm() { }

	public Font get_trueTypeFont() { }

	public bool get_useFloatSpacing() { }

	public virtual Vector3[] get_worldCorners() { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector2 不上万丏丆万丙下一) { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector3 丘丒一东与世不丌与) { }

	public int GetCharacterIndex(int 丄丏东丞丙世东丐三, KeyCode 丞丝丒万丄上丒丅丑) { }

	public int GetCharacterIndexAtPosition(Vector2 不上万丏丆万丙下一, bool 丌丅丏三不万专丛丄) { }

	public int GetCharacterIndexAtPosition(Vector3 丘丒一东与世不丌与, bool 丌丅丏三不万专丛丄) { }

	public virtual Vector3[] GetSides(Transform 万业丆万世七丅一一) { }

	public string GetUrlAtCharacterIndex(int 丝丑丝不丕丐丆七一) { }

	public string GetUrlAtPosition(Vector2 不上万丏丆万丙下一) { }

	public string GetUrlAtPosition(Vector3 丘丒一东与世不丌与) { }

	public string GetWordAtCharacterIndex(int 丝丑丝不丕丐丆七一) { }

	public string GetWordAtPosition(Vector2 不上万丏丆万丙下一) { }

	public string GetWordAtPosition(Vector3 丘丒一东与世不丌与) { }

	public virtual void MakePixelPerfect() { }

	public virtual void MarkAsChanged() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void OnFill(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	public void OnLocalize() { }

	public void PrintOverlay(int 丐丗万三丗上东丒丛, int 且丞丐丘世丄丕丅不, 万专丄丄丈丄且丐东 上丂丂丙丐丟东丂世, 万专丄丄丈丄且丐东 丒丗丛不丁丘专业丝, Color 丞丗世丞丐丝丞东丞, Color 丂丌业丙丕东丏七丂) { }

	public void ProcessText() { }

	public void set_alignment(丅丆丝专丕丅丁丅七 丞丟丟上七丗不下丐) { }

	public void set_ambigiousFont(object 丞丟丟上七丗不下丐) { }

	public void set_applyGradient(bool 丞丟丟上七丗不下丐) { }

	public void set_bitmapFont(UIFont 丞丟丟上七丗不下丐) { }

	public void set_effectColor(Color 丞丟丟上七丗不下丐) { }

	public void set_effectDistance(Vector2 丞丟丟上七丗不下丐) { }

	public void set_effectStyle(丒丙与东丞丄一且专 丞丟丟上七丗不下丐) { }

	public void set_floatSpacingX(float 丞丟丟上七丗不下丐) { }

	public void set_floatSpacingY(float 丞丟丟上七丗不下丐) { }

	public void set_font(UIFont 丞丟丟上七丗不下丐) { }

	public void set_fontSize(int 丞丟丟上七丗不下丐) { }

	public void set_fontStyle(FontStyle 丞丟丟上七丗不下丐) { }

	public void set_gradientBottom(Color 丞丟丟上七丗不下丐) { }

	public void set_gradientTop(Color 丞丟丟上七丗不下丐) { }

	public void set_lineHeight(int 丞丟丟上七丗不下丐) { }

	public void set_lineWidth(int 丞丟丟上七丗不下丐) { }

	public virtual void set_material(Material 丞丟丟上七丗不下丐) { }

	public void set_maxLineCount(int 丞丟丟上七丗不下丐) { }

	public void set_multiLine(bool 丞丟丟上七丗不下丐) { }

	public void set_overflowEllipsis(bool 丞丟丟上七丗不下丐) { }

	public void set_overflowMethod(三丞丄下丒丑丌专一 丞丟丟上七丗不下丐) { }

	public void set_shrinkToFit(bool 丞丟丟上七丗不下丐) { }

	public void set_spacingX(int 丞丟丟上七丗不下丐) { }

	public void set_spacingY(int 丞丟丟上七丗不下丐) { }

	public void set_supportEncoding(bool 丞丟丟上七丗不下丐) { }

	public void set_symbolStyle(丁万丘丌世不世丙与 丞丟丟上七丗不下丐) { }

	public void set_text(string 丞丟丟上七丗不下丐) { }

	public void set_trueTypeFont(Font 丞丟丟上七丗不下丐) { }

	public void set_useFloatSpacing(bool 丞丟丟上七丗不下丐) { }

	public void SetCurrentPercent() { }

	public void SetCurrentProgress() { }

	public void SetCurrentSelection() { }

	public void SetFontTerm(string 不专丛丑一丝业丌丟) { }

	public void SetTextTerm(string 专丐东三丕业丞下丒) { }

	public void UpdateNGUIText() { }

	public bool Wrap(string 三上上丒东丘丝一丅, out string 丟且三丗上丂丌下且, int 丂丈丛世丒丟丐一不) { }

	public bool Wrap(string 三上上丒东丘丝一丅, out string 丟且三丗上丂丌下且) { }

	private bool 一万丏下世七万丗业() { }

	private bool 一三七丌丄七东丙丁() { }

	private void 丄丌丈丗丄下丑丗丅(bool 丞丟丟上七丗不下丐) { }

	private bool 丈丐丘万丅丟且丘业() { }

	private void 不且世丅丆东且丕丂(bool 丛且丝一且丐丂丛丐, bool 丅丘丂下丅丞丙丌不) { }

	private void 与不下丈丘丑丛丕与() { }

	protected virtual void 与且下丐丏且丗丛一() { }

	protected void 丗三丟丂上丛专下下(Font 业丞与下丁丘丈下业) { }

	private static void 且丂丛与不与东丟丘(Font 与万丅丏三丗丄专丙) { }

	protected virtual void 世丛七丙世专丅丝一() { }

	protected virtual void 东丗与东丝丄丐业专() { }

	protected virtual void 丝丂一世丛三丘丏万() { }

	private void 丟一且丝丏丂丟一业(bool 丈丆丄丛上且丌丁丞) { }

}
