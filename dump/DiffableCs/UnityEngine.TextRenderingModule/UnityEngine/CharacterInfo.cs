namespace UnityEngine;

[UsedByNativeCode]
public struct CharacterInfo
{
	public int index; //Field offset: 0x0
	[Obsolete("CharacterInfo.uv is deprecated. Use uvBottomLeft, uvBottomRight, uvTopRight or uvTopLeft instead.")]
	public Rect uv; //Field offset: 0x4
	[Obsolete("CharacterInfo.vert is deprecated. Use minX, maxX, minY, maxY instead.")]
	public Rect vert; //Field offset: 0x14
	[NativeName("advance")]
	[Obsolete("CharacterInfo.width is deprecated. Use advance instead.")]
	public float width; //Field offset: 0x24
	public int size; //Field offset: 0x28
	public FontStyle style; //Field offset: 0x2C
	[Obsolete("CharacterInfo.flipped is deprecated. Use uvBottomLeft, uvBottomRight, uvTopRight or uvTopLeft instead, which will be correct regardless of orientation.")]
	public bool flipped; //Field offset: 0x30

	public int advance
	{
		 get { } //Length: 154
	}

	public int maxX
	{
		 get { } //Length: 78
	}

	public int maxY
	{
		 get { } //Length: 69
	}

	public int minX
	{
		 get { } //Length: 69
	}

	public int minY
	{
		 get { } //Length: 78
	}

	public Vector2 uvBottomLeft
	{
		 get { } //Length: 82
	}

	internal Vector2 uvBottomLeftUnFlipped
	{
		internal get { } //Length: 82
	}

	public Vector2 uvBottomRight
	{
		 get { } //Length: 171
	}

	internal Vector2 uvBottomRightUnFlipped
	{
		internal get { } //Length: 87
	}

	public Vector2 uvTopLeft
	{
		 get { } //Length: 171
	}

	internal Vector2 uvTopLeftUnFlipped
	{
		internal get { } //Length: 87
	}

	public Vector2 uvTopRight
	{
		 get { } //Length: 92
	}

	internal Vector2 uvTopRightUnFlipped
	{
		internal get { } //Length: 92
	}

	public int get_advance() { }

	public int get_maxX() { }

	public int get_maxY() { }

	public int get_minX() { }

	public int get_minY() { }

	public Vector2 get_uvBottomLeft() { }

	internal Vector2 get_uvBottomLeftUnFlipped() { }

	public Vector2 get_uvBottomRight() { }

	internal Vector2 get_uvBottomRightUnFlipped() { }

	public Vector2 get_uvTopLeft() { }

	internal Vector2 get_uvTopLeftUnFlipped() { }

	public Vector2 get_uvTopRight() { }

	internal Vector2 get_uvTopRightUnFlipped() { }

}
