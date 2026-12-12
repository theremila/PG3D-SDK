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
	private UISpriteData 三丟丛丙丄专不三世; //Field offset: 0x68
	private int 丗丙不世东世万丈一; //Field offset: 0x70
	private int 丙丑世东丞一丐丕丈; //Field offset: 0x74

	[Obsolete("Use UIFont.premultipliedAlphaShader instead")]
	public bool 一丏丞下丛丒丐一丅
	{
		 get { } //Length: 7
	}

	public bool 一世七丛丐丈丝三丝
	{
		 get { } //Length: 406
	}

	public UIAtlas 七丏三上丛丗丒下丁
	{
		 get { } //Length: 129
		 set { } //Length: 322
	}

	public FontStyle 丆丞下丒丅丞丏七丝
	{
		 get { } //Length: 128
		 set { } //Length: 143
	}

	public Texture2D 丈丐丑业丘东丆不丒
	{
		 get { } //Length: 240
	}

	public bool 下丝与东业不不丈下
	{
		 get { } //Length: 162
	}

	public bool 丌丅丈丗丂丘丒七丂
	{
		 get { } //Length: 168
	}

	public UIFont 不专且丈业丗丛丙丈
	{
		 get { } //Length: 5
		 set { } //Length: 443
	}

	public BMFont 与丒丅丏丁丂世七丁
	{
		 get { } //Length: 129
		 set { } //Length: 141
	}

	public Material 丑业三丛丞丝丑丈三
	{
		 get { } //Length: 497
		 set { } //Length: 202
	}

	public UISpriteData 专下丌与丆丞丛世丗
	{
		 get { } //Length: 587
	}

	public bool 丗且丂丒丛世丄丙与
	{
		 get { } //Length: 419
	}

	public Font 丕丁且业丙丅丁与世
	{
		 get { } //Length: 129
		 set { } //Length: 254
	}

	public bool 丕与丈一丘且丁丗丛
	{
		 get { } //Length: 127
	}

	public string 丕东丟专且丁丒丁丑
	{
		 get { } //Length: 138
		 set { } //Length: 189
	}

	[Obsolete("Use UIFont.defaultSize instead")]
	public int 世丞丞一丒不业丁丟
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	private Texture 丘丂上万且世上丏丈
	{
		private get { } //Length: 179
	}

	public int 丘万丌丘世一丆丈与
	{
		 get { } //Length: 155
		 set { } //Length: 139
	}

	public List<BMSymbol> 丙丆丗丂七丁丟上丏
	{
		 get { } //Length: 129
	}

	public Rect 丝丄丌丞与丄且丅丆
	{
		 get { } //Length: 244
		 set { } //Length: 365
	}

	public int 丝不一一丝不丝万丟
	{
		 get { } //Length: 155
		 set { } //Length: 139
	}

	public int 丝东丞业丒与且丘丙
	{
		 get { } //Length: 167
		 set { } //Length: 128
	}

	public UIFont() { }

	public void AddSymbol(string 东与七丆七业专不丘, string 丕东丟专且丁丒丁丑) { }

	public static bool CheckIfRelated(UIFont 专丈且七世丐不三丕, UIFont 丂业上丁七丆丐七且) { }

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

	public BMSymbol MatchSymbol(string 丘业丑丕丕丅丙与不, int 万丏丐丒七丁丙丈丕, int 专丆上丕丛三上世与) { }

	public void RemoveSymbol(string 东与七丆七业专不丘) { }

	public void RenameSymbol(string 丟与专三下三世业丂, string 七业丛丛世上专丌七) { }

	public void set_atlas(UIAtlas 丞丟丙丅下万丒丙七) { }

	public void set_bmFont(BMFont 丞丟丙丅下万丒丙七) { }

	public void set_defaultSize(int 丞丟丙丅下万丒丙七) { }

	public void set_dynamicFont(Font 丞丟丙丅下万丒丙七) { }

	public void set_dynamicFontStyle(FontStyle 丞丟丙丅下万丒丙七) { }

	public void set_material(Material 丞丟丙丅下万丒丙七) { }

	public void set_replacement(UIFont 丞丟丙丅下万丒丙七) { }

	public void set_size(int 丞丟丙丅下万丒丙七) { }

	public void set_spriteName(string 丞丟丙丅下万丒丙七) { }

	public void set_texHeight(int 丞丟丙丅下万丒丙七) { }

	public void set_texWidth(int 丞丟丙丅下万丒丙七) { }

	public void set_uvRect(Rect 丞丟丙丅下万丒丙七) { }

	public void UpdateUVRect() { }

	public bool UsesSprite(string 且丗丑丁万不不丐上) { }

	private BMSymbol 丁丈丞且七丏丑丟丕(string 东与七丆七业专不丘, bool 丄丟丑丐东不丈丝上) { }

	private Texture 丏业上万与万丗业丙() { }

	private bool 丙东丝一三丗丟三东(UIFont 且万七丅东万下丘世) { }

	private void 东丒丞丁丘丈且丒丏() { }

}
