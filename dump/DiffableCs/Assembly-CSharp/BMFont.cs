//Type is in global namespace

public class BMFont
{
	[HideInInspector]
	[SerializeField]
	private int mSize; //Field offset: 0x10
	[HideInInspector]
	[SerializeField]
	private int mBase; //Field offset: 0x14
	[HideInInspector]
	[SerializeField]
	private int mWidth; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	private int mHeight; //Field offset: 0x1C
	[HideInInspector]
	[SerializeField]
	private string mSpriteName; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private List<BMGlyph> mSaved; //Field offset: 0x28
	private Dictionary<Int32, BMGlyph> mDict; //Field offset: 0x30

	public int baseOffset
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int charSize
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int glyphCount
	{
		 get { } //Length: 102
	}

	public List<BMGlyph> glyphs
	{
		 get { } //Length: 5
	}

	public bool isValid
	{
		 get { } //Length: 64
	}

	public string spriteName
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int texHeight
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int texWidth
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public BMFont() { }

	public int get_baseOffset() { }

	public int get_charSize() { }

	public int get_glyphCount() { }

	public List<BMGlyph> get_glyphs() { }

	public bool get_isValid() { }

	public string get_spriteName() { }

	public int get_texHeight() { }

	public int get_texWidth() { }

	public void set_baseOffset(int 丞丟丙丅下万丒丙七) { }

	public void set_charSize(int 丞丟丙丅下万丒丙七) { }

	public void set_spriteName(string 丞丟丙丅下万丒丙七) { }

	public void set_texHeight(int 丞丟丙丅下万丒丙七) { }

	public void set_texWidth(int 丞丟丙丅下万丒丙七) { }

	public BMGlyph 上丅丐丆丝丛一万丒(int 东三丑丗丟丟丑丘与, bool 丄丟丑丐东不丈丝上) { }

	public BMGlyph 上丅丐丆丝丛一万丒(int 东三丑丗丟丟丑丘与) { }

	public void 专丞丁东与专不丄丏() { }

	public void 东丒丞丁丘丈且丒丏(int 上丙不三丆不丆七丅, int 丁不丁万丄丗下丝世, int 上丆上与丟丛丒不丐, int 丁丄丑丐丕东三丛丙) { }

}
