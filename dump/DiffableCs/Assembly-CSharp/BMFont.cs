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

	public void set_baseOffset(int 丞丟丟上七丗不下丐) { }

	public void set_charSize(int 丞丟丟上七丗不下丐) { }

	public void set_spriteName(string 丞丟丟上七丗不下丐) { }

	public void set_texHeight(int 丞丟丟上七丗不下丐) { }

	public void set_texWidth(int 丞丟丟上七丗不下丐) { }

	public void 丈丒丗万丑与丅丆丏(int 且下丞丌丙丏丝世业, int 专丆丛丄丕丏与七丌, int 丐丈七东丙专丂丕丁, int 一下万且且七丏丑丐) { }

	public void 专丛与丝七东丛不一() { }

	public BMGlyph 且丙丝丅不世丛且丅(int 丏丛七专三丕丆世一, bool 专世丝七丂丆且丞丗) { }

	public BMGlyph 且丙丝丅不世丛且丅(int 丏丛七专三丕丆世一) { }

}
