//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Font")]
[ExecuteInEditMode]
public class UIFont : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private Material mMat; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private Rect mUVRect; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private BMFont mFont; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private UIAtlas mAtlas; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private UIFont mReplacement; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private List<BMSymbol> mSymbols; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private Font mDynamicFont; //Field offset: 0x58
	[HideInInspector]
	[SerializeField]
	private int mDynamicFontSize; //Field offset: 0x60
	[HideInInspector]
	[SerializeField]
	private FontStyle mDynamicFontStyle; //Field offset: 0x64
	private UISpriteData 丆丝丞丄专业且丄与; //Field offset: 0x68
	private int 丞万万丅丕与下与丁; //Field offset: 0x70
	private int 不丛丅业丕丘丏丙专; //Field offset: 0x74

	public UISpriteData 丁丛丅下七三丑丂丞
	{
		 get { } //Length: 587
	}

	public UIFont 七丈七万丐与世且丄
	{
		 get { } //Length: 5
		 set { } //Length: 443
	}

	[Obsolete("Use UIFont.defaultSize instead")]
	public int 丅丐万下丙丂丁丆业
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public UIAtlas 丅且不丗一丗丆丈丞
	{
		 get { } //Length: 129
		 set { } //Length: 322
	}

	public Texture2D 丅东不丄与丕丗一丌
	{
		 get { } //Length: 240
	}

	public bool 丈下丙丄丂下丝一且
	{
		 get { } //Length: 419
	}

	public List<BMSymbol> 上丆丝与业丅且且丏
	{
		 get { } //Length: 129
	}

	public bool 上丞丄专一丗业丝上
	{
		 get { } //Length: 162
	}

	public bool 丌七上七丟丂三丞丁
	{
		 get { } //Length: 406
	}

	public string 不丟丅上丒丄丛丐丆
	{
		 get { } //Length: 138
		 set { } //Length: 189
	}

	public int 丏丗丛丂丑丅七东丞
	{
		 get { } //Length: 167
		 set { } //Length: 128
	}

	public Material 丒丐丘丞七丅丁丙丛
	{
		 get { } //Length: 497
		 set { } //Length: 202
	}

	public BMFont 丗一丅丄丄丅与丄与
	{
		 get { } //Length: 129
		 set { } //Length: 141
	}

	public int 丗丏丞丆且专与丁丄
	{
		 get { } //Length: 155
		 set { } //Length: 139
	}

	public Font 世丒丏一不丅与不与
	{
		 get { } //Length: 129
		 set { } //Length: 254
	}

	public FontStyle 丙丞丑丐丞丙丙丏上
	{
		 get { } //Length: 128
		 set { } //Length: 143
	}

	[Obsolete("Use UIFont.premultipliedAlphaShader instead")]
	public bool 业丈与丅专不与下丝
	{
		 get { } //Length: 7
	}

	public Rect 东丐一丈丏丆一丄不
	{
		 get { } //Length: 244
		 set { } //Length: 365
	}

	public int 丝丅万丁丗下丅丆丞
	{
		 get { } //Length: 155
		 set { } //Length: 139
	}

	public bool 丝丗业丘丄丛丈万且
	{
		 get { } //Length: 127
	}

	public bool 丞下东丅上丁丟丞东
	{
		 get { } //Length: 168
	}

	private Texture 丞丕业世丕丞丂东丒
	{
		private get { } //Length: 179
	}

	public UIFont() { }

	public void AddSymbol(string 万丅业丛丑丏丄一不, string 不丟丅上丒丄丛丐丆) { }

	public static bool CheckIfRelated(UIFont 丛一丑三一下丌世与, UIFont 丆丅专一丑世丕丞丟) { }

	public UIAtlas get_atlas() { }

	public BMFont get_bmFont() { }

	public int get_defaultSize() { }

	public Font get_dynamicFont() { }

	public FontStyle get_dynamicFontStyle() { }

	public bool get_hasSymbols() { }

	public bool get_isDynamic() { }

	public bool get_isValid() { }

	public Material get_material() { }

	public bool get_packedFontShader() { }

	public bool get_premultipliedAlpha() { }

	public bool get_premultipliedAlphaShader() { }

	public UIFont get_replacement() { }

	public int get_size() { }

	public UISpriteData get_sprite() { }

	public string get_spriteName() { }

	public List<BMSymbol> get_symbols() { }

	public int get_texHeight() { }

	public Texture2D get_texture() { }

	public int get_texWidth() { }

	public Rect get_uvRect() { }

	public void MarkAsChanged() { }

	public BMSymbol MatchSymbol(string 三上上丒东丘丝一丅, int 丁下三世万东业丟丏, int 丗一丗丙丏业丏三丝) { }

	public void RemoveSymbol(string 万丅业丛丑丏丄一不) { }

	public void RenameSymbol(string 丝世丁丌丑丐丈丞下, string 下三丟世丛三丑下东) { }

	public void set_atlas(UIAtlas 丞丟丟上七丗不下丐) { }

	public void set_bmFont(BMFont 丞丟丟上七丗不下丐) { }

	public void set_defaultSize(int 丞丟丟上七丗不下丐) { }

	public void set_dynamicFont(Font 丞丟丟上七丗不下丐) { }

	public void set_dynamicFontStyle(FontStyle 丞丟丟上七丗不下丐) { }

	public void set_material(Material 丞丟丟上七丗不下丐) { }

	public void set_replacement(UIFont 丞丟丟上七丗不下丐) { }

	public void set_size(int 丞丟丟上七丗不下丐) { }

	public void set_spriteName(string 丞丟丟上七丗不下丐) { }

	public void set_texHeight(int 丞丟丟上七丗不下丐) { }

	public void set_texWidth(int 丞丟丟上七丗不下丐) { }

	public void set_uvRect(Rect 丞丟丟上七丗不下丐) { }

	public void UpdateUVRect() { }

	public bool UsesSprite(string 丆专丆七丛丁丆万丂) { }

	private Texture 七丏一丂且万世丅丕() { }

	private void 丈丒丗万丑与丅丆丏() { }

	private bool 丌万七丑与丞丘世下(UIFont 与万丅丏三丗丄专丙) { }

	private BMSymbol 不丟且万丘下丗上丗(string 万丅业丛丑丏丄一不, bool 专世丝七丂丆且丞丗) { }

}
