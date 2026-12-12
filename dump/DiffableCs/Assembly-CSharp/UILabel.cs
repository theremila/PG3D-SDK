//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Label")]
[ExecuteInEditMode]
public class UILabel : UIWidget
{
	internal enum 丂丈丛丅丙丛丏丅三 : int
	{
		Never = 0,
		OnDesktop = 1,
		Always = 2,
	}

	internal enum 万丌丙丆下世七丆丟 : int
	{
		None = 0,
		Shadow = 1,
		Outline = 2,
		Outline8 = 3,
	}

	internal enum 与专丈一业丙丆专东 : int
	{
		ShrinkContent = 0,
		ClampContent = 1,
		ResizeFreely = 2,
		ResizeHeight = 3,
	}

	private static 专丒三丂丘丞三三丂<UILabel> 业丕丄丈丐上三丏丆; //Field offset: 0x0
	private static Dictionary<Font, Int32> 丌丂丑丘世三丕丌万; //Field offset: 0x8
	private static List<UIDrawCall> 三丏丘专专丑丐下丟; //Field offset: 0x10
	private static bool 丂丙丏且上下业上丕; //Field offset: 0x18
	private static 专丒三丂丘丞三三丂<Vector3> 下丙丅丕丐一专丂丒; //Field offset: 0x20
	private static 专丒三丂丘丞三三丂<Int32> 丂丒丞丂万业丕东丙; //Field offset: 0x28
	private static 专丒三丂丘丞三三丂<Vector3> 丕丞丐与东丏丏丁下; //Field offset: 0x30
	private static 专丒三丂丘丞三三丂<Vector2> 万丄三专七丆丑丒丈; //Field offset: 0x38
	private static 专丒三丂丘丞三三丂<Color32> 丞丝丈上丗丏专丘丄; //Field offset: 0x40
	public 丂丈丛丅丙丛丏丅三 keepCrispWhenShrunk; //Field offset: 0x180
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
	private 丒七丝世丁丑丑丅专 mAlignment; //Field offset: 0x1C0
	[HideInInspector]
	[SerializeField]
	private bool mEncoding; //Field offset: 0x1C4
	[HideInInspector]
	[SerializeField]
	private int mMaxLineCount; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private 万丌丙丆下世七丆丟 mEffectStyle; //Field offset: 0x1CC
	[HideInInspector]
	[SerializeField]
	private Color mEffectColor; //Field offset: 0x1D0
	[HideInInspector]
	[SerializeField]
	private 上东一专丛三与一不 mSymbols; //Field offset: 0x1E0
	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance; //Field offset: 0x1E4
	[HideInInspector]
	[SerializeField]
	private 与专丈一业丙丆专东 mOverflow; //Field offset: 0x1EC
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
	private Font 七丄丘不丛丏丈丟丏; //Field offset: 0x248
	private float 丌丆万世丏丐丂世丙; //Field offset: 0x250
	private bool 丝七丌三丒万东上专; //Field offset: 0x254
	private string 三丐丐世丝丕丒万丗; //Field offset: 0x258
	private bool 且万丆丐业丅丝七万; //Field offset: 0x260
	private Vector2 上丟丁丑丁丗且丆下; //Field offset: 0x264
	private float 一丒丛丛万与东且丒; //Field offset: 0x26C
	private int 丏上丞丕丗且丅世不; //Field offset: 0x270
	private int 万业丅丝丗世万丒丗; //Field offset: 0x274
	private int 七业丅丁丞东丄丁丕; //Field offset: 0x278
	[SerializeField]
	private List<UILabel> copyTo; //Field offset: 0x280
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0x288

	public string 丁丅丈丞丗不丘上一
	{
		 get { } //Length: 116
	}

	[Obsolete("Use 'width' instead")]
	public int 丁万丘七丄且世不丅
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public virtual Vector3[] 丁丗一丗业丅且专丟
	{
		 get { } //Length: 46
	}

	public UIFont 丁丝丘丗三丅世丂一
	{
		 get { } //Length: 8
		 set { } //Length: 190
	}

	public virtual bool 丂丌丂专东专业丞丝
	{
		 get { } //Length: 44
	}

	public bool 丂业丑丑丟丒丙一丅
	{
		 get { } //Length: 8
		 set { } //Length: 35
	}

	public float 丂丛丙丙东丞业丛丌
	{
		 get { } //Length: 9
		 set { } //Length: 78
	}

	public float 七丅丂丙三丁丗万丆
	{
		 get { } //Length: 9
		 set { } //Length: 78
	}

	public int 七下不上下七丟且丙
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public string 七丞丝三与丘丞丒下
	{
		 get { } //Length: 8
	}

	public 与专丈一业丙丆专东 丄丌丏丛与丅丆丈丞
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public virtual Vector4 丄业丕万上丙专丗丘
	{
		 get { } //Length: 77
	}

	public int 丄丛东下丕与丙专东
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public Font 丆丁丙丂业丅上万丐
	{
		 get { } //Length: 196
		 set { } //Length: 436
	}

	public bool 丆丕三丕丙丐丕一丝
	{
		 get { } //Length: 11
		 set { } //Length: 46
	}

	public object 万丛丕七丝业丝丁专
	{
		 get { } //Length: 20
		 set { } //Length: 649
	}

	public bool 丈丁专万七与丟丗丟
	{
		 get { } //Length: 8
		 set { } //Length: 35
	}

	public string 三丑丟丘东三七丐七
	{
		 get { } //Length: 8
	}

	private bool 三丗丟丐世丗下丆丆
	{
		private get { } //Length: 126
	}

	[Obsolete("Use 'height' instead")]
	public int 三丘专丟上丆下丅丅
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public Color 三丛丙丒万丁世丘丗
	{
		 get { } //Length: 14
		 set { } //Length: 152
	}

	public Color 上七丗丄丐上丆丙专
	{
		 get { } //Length: 14
		 set { } //Length: 152
	}

	public Vector2 下与丌丟丁七一与丌
	{
		 get { } //Length: 70
	}

	public 上东一专丛三与一不 下专世世下万丝丒业
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public int 与丗专丝东丙万世丁
	{
		 get { } //Length: 204
	}

	public 丒七丝世丁丑丑丅专 与丘丟丛丒丄丕丕丝
	{
		 get { } //Length: 7
		 set { } //Length: 33
	}

	public int 丐万丘业不一丏且上
	{
		 get { } //Length: 7
		 set { } //Length: 54
	}

	private bool 丑专东与丞一业丁丐
	{
		private get { } //Length: 8
		private set { } //Length: 23
	}

	public 万丌丙丆下世七丆丟 丑丙东上丛丛东丄业
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public virtual Material 丑业三丛丞丝丑丈三
	{
		 get { } //Length: 274
		 set { } //Length: 165
	}

	public bool 专丆万万下丅三丞丟
	{
		 get { } //Length: 8
		 set { } //Length: 26
	}

	public float 专不下丒三丘不丕丟
	{
		 get { } //Length: 30
	}

	public float 且丆专丕丕丟丑不丅
	{
		 get { } //Length: 30
	}

	[Obsolete("Use UILabel.bitmapFont instead")]
	public UIFont 且万七丅东万下丘世
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private bool 丕与丈一丘且丁丗丛
	{
		private get { } //Length: 150
	}

	public int 丕丗业与不丕丝丆且
	{
		 get { } //Length: 125
	}

	public string 丘业丑丕丕丅丙与不
	{
		 get { } //Length: 8
		 set { } //Length: 288
	}

	public int 丘丝万且世丅万与丒
	{
		 get { } //Length: 7
		 set { } //Length: 61
	}

	public FontStyle 丙丄与下丅一上三不
	{
		 get { } //Length: 7
		 set { } //Length: 33
	}

	[Obsolete("Use 'overflowMethod == UILabel.Overflow.ShrinkContent' instead")]
	public bool 丙业且万与丝丂不丐
	{
		 get { } //Length: 11
		 set { } //Length: 35
	}

	public Vector2 业丌下上丂丕世万世
	{
		 get { } //Length: 25
		 set { } //Length: 88
	}

	public virtual bool 业丏不丕与丐丛丈丄
	{
		 get { } //Length: 53
	}

	public Color 东丂丄丟丈丒东丝一
	{
		 get { } //Length: 14
		 set { } //Length: 143
	}

	public virtual Vector2 丝世丑专丂业与丆专
	{
		 get { } //Length: 46
	}

	public virtual Vector3[] 丞丏丐丘不丁丌丏丘
	{
		 get { } //Length: 46
	}

	public bool 丟丆丈丐丏业七世丕
	{
		 get { } //Length: 8
		 set { } //Length: 26
	}

	private static UILabel() { }

	public UILabel() { }

	public Vector2 ApplyOffset(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, int 丝丈丒丑丕丕世三上) { }

	public void ApplyShadow(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐, int 丝丈丒丑丕丕世三上, int 丆丅专丕与万丐丅丝, float 丛丟丆丅丆丞丟丗丁, float 世下业丈东丟万丝丂) { }

	public void AssumeNaturalSize() { }

	public int CalculateOffsetToFit(string 丘业丑丕丕丅丙与不) { }

	public 丒七丝世丁丑丑丅专 get_alignment() { }

	public object get_ambigiousFont() { }

	public bool get_applyGradient() { }

	public UIFont get_bitmapFont() { }

	public int get_defaultFontSize() { }

	public virtual Vector4 get_drawingDimensions() { }

	public Color get_effectColor() { }

	public Vector2 get_effectDistance() { }

	public float get_effectiveSpacingX() { }

	public float get_effectiveSpacingY() { }

	public 万丌丙丆下世七丆丟 get_effectStyle() { }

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

	public 与专丈一业丙丆专东 get_overflowMethod() { }

	public Vector2 get_printedSize() { }

	public string get_processedText() { }

	public bool get_shrinkToFit() { }

	public int get_spacingX() { }

	public int get_spacingY() { }

	public bool get_supportEncoding() { }

	public 上东一专丛三与一不 get_symbolStyle() { }

	public string get_text() { }

	public string get_TextTerm() { }

	public Font get_trueTypeFont() { }

	public bool get_useFloatSpacing() { }

	public virtual Vector3[] get_worldCorners() { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector2 丑丏东丏丐丂与丁丆) { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector3 东丁不丄丆业丟丌丂) { }

	public int GetCharacterIndex(int 七三世丑东丗丞三丐, KeyCode 丁丑上丌下专丈一丆) { }

	public int GetCharacterIndexAtPosition(Vector2 丑丏东丏丐丂与丁丆, bool 丏丞下丅丗丄不世丂) { }

	public int GetCharacterIndexAtPosition(Vector3 东丁不丄丆业丟丌丂, bool 丏丞下丅丗丄不世丂) { }

	public virtual Vector3[] GetSides(Transform 下丕丙专丕丅且丅丝) { }

	public string GetUrlAtCharacterIndex(int 丗专与不万业丞七下) { }

	public string GetUrlAtPosition(Vector2 丑丏东丏丐丂与丁丆) { }

	public string GetUrlAtPosition(Vector3 东丁不丄丆业丟丌丂) { }

	public string GetWordAtCharacterIndex(int 丗专与不万业丞七下) { }

	public string GetWordAtPosition(Vector2 丑丏东丏丐丂与丁丆) { }

	public string GetWordAtPosition(Vector3 东丁不丄丆业丟丌丂) { }

	public virtual void MakePixelPerfect() { }

	public virtual void MarkAsChanged() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void OnFill(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	public void OnLocalize() { }

	public void PrintOverlay(int 丝丈丒丑丕丕世三上, int 丆丅专丕与万丐丅丝, 丂丗下丈丘下丒业丄 丈丞七丟丝上下七丅, 丂丗下丈丘下丒业丄 业丘三丕与丅丘丟东, Color 东丕丙丝丒丛世三丏, Color 下一万丕丐七丁丆与) { }

	public void ProcessText() { }

	public void set_alignment(丒七丝世丁丑丑丅专 丞丟丙丅下万丒丙七) { }

	public void set_ambigiousFont(object 丞丟丙丅下万丒丙七) { }

	public void set_applyGradient(bool 丞丟丙丅下万丒丙七) { }

	public void set_bitmapFont(UIFont 丞丟丙丅下万丒丙七) { }

	public void set_effectColor(Color 丞丟丙丅下万丒丙七) { }

	public void set_effectDistance(Vector2 丞丟丙丅下万丒丙七) { }

	public void set_effectStyle(万丌丙丆下世七丆丟 丞丟丙丅下万丒丙七) { }

	public void set_floatSpacingX(float 丞丟丙丅下万丒丙七) { }

	public void set_floatSpacingY(float 丞丟丙丅下万丒丙七) { }

	public void set_font(UIFont 丞丟丙丅下万丒丙七) { }

	public void set_fontSize(int 丞丟丙丅下万丒丙七) { }

	public void set_fontStyle(FontStyle 丞丟丙丅下万丒丙七) { }

	public void set_gradientBottom(Color 丞丟丙丅下万丒丙七) { }

	public void set_gradientTop(Color 丞丟丙丅下万丒丙七) { }

	public void set_lineHeight(int 丞丟丙丅下万丒丙七) { }

	public void set_lineWidth(int 丞丟丙丅下万丒丙七) { }

	public virtual void set_material(Material 丞丟丙丅下万丒丙七) { }

	public void set_maxLineCount(int 丞丟丙丅下万丒丙七) { }

	public void set_multiLine(bool 丞丟丙丅下万丒丙七) { }

	public void set_overflowEllipsis(bool 丞丟丙丅下万丒丙七) { }

	public void set_overflowMethod(与专丈一业丙丆专东 丞丟丙丅下万丒丙七) { }

	public void set_shrinkToFit(bool 丞丟丙丅下万丒丙七) { }

	public void set_spacingX(int 丞丟丙丅下万丒丙七) { }

	public void set_spacingY(int 丞丟丙丅下万丒丙七) { }

	public void set_supportEncoding(bool 丞丟丙丅下万丒丙七) { }

	public void set_symbolStyle(上东一专丛三与一不 丞丟丙丅下万丒丙七) { }

	public void set_text(string 丞丟丙丅下万丒丙七) { }

	public void set_trueTypeFont(Font 丞丟丙丅下万丒丙七) { }

	public void set_useFloatSpacing(bool 丞丟丙丅下万丒丙七) { }

	public void SetCurrentPercent() { }

	public void SetCurrentProgress() { }

	public void SetCurrentSelection() { }

	public void SetFontTerm(string 丛丟丕丗丟丛世上万) { }

	public void SetTextTerm(string 丂丛丆丅丌丛万丛与) { }

	public void UpdateNGUIText() { }

	public bool Wrap(string 丘业丑丕丕丅丙与不, out string 世丝且上丏丄丒丅世, int 丟且丗与丙丛七丗万) { }

	public bool Wrap(string 丘业丑丕丕丅丙与不, out string 世丝且上丏丄丒丅世) { }

	private bool 丅丁丈丌丞丂世丛丘() { }

	protected void 丅专业丙丗丘三丌不(Font 业与丞丅下丛丐丟丌) { }

	protected virtual void 丅丞丒万丛业丟专专() { }

	private void 上一丑丅业丂七上丞() { }

	protected virtual void 下丐丐且丁七丐丂丗() { }

	protected virtual void 下东三丏与专万且丟() { }

	protected virtual void 丌丑丒丑丗丗万丘丏() { }

	private void 不丒三丄东丝丌专丐(bool 三丄丁丞丗丛上丁业) { }

	private void 丐丞丛丁一丕丐丘与(bool 丞丟丙丅下万丒丙七) { }

	private bool 专丛丏专丕丕丕世丗() { }

	private bool 丕丝与与丞丆与丛丕() { }

	private static void 丘丐一不丒东下上丗(Font 且万七丅东万下丘世) { }

	private void 丟丕丈丏丏不与丅不(bool 丄专丒世丆丈丟丒丐, bool 一丙丛世东丙丑与七) { }

}
