//Type is in global namespace

public class BMSymbol
{
	public string sequence; //Field offset: 0x10
	public string spriteName; //Field offset: 0x18
	private UISpriteData mSprite; //Field offset: 0x20
	private bool mIsValid; //Field offset: 0x28
	private int mLength; //Field offset: 0x2C
	private int mOffsetX; //Field offset: 0x30
	private int mOffsetY; //Field offset: 0x34
	private int mWidth; //Field offset: 0x38
	private int mHeight; //Field offset: 0x3C
	private int mAdvance; //Field offset: 0x40
	private Rect mUV; //Field offset: 0x44

	public int advance
	{
		 get { } //Length: 4
	}

	public int height
	{
		 get { } //Length: 4
	}

	public int length
	{
		 get { } //Length: 38
	}

	public int offsetX
	{
		 get { } //Length: 4
	}

	public int offsetY
	{
		 get { } //Length: 4
	}

	public Rect uvRect
	{
		 get { } //Length: 11
	}

	public int width
	{
		 get { } //Length: 4
	}

	public BMSymbol() { }

	public int get_advance() { }

	public int get_height() { }

	public int get_length() { }

	public int get_offsetX() { }

	public int get_offsetY() { }

	public Rect get_uvRect() { }

	public int get_width() { }

	public void 下丐上丝世下三丅丄() { }

	public bool 丕丏丅丈三丗丞丝专(UIAtlas 丅且不丗一丗丆丈丞) { }

}
