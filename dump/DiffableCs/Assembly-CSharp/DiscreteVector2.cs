//Type is in global namespace

internal struct DiscreteVector2
{
	[JsonProperty("x")]
	[SerializeField]
	private int _x; //Field offset: 0x0
	[JsonProperty("y")]
	[SerializeField]
	private int _y; //Field offset: 0x4

	internal HexCoords HexCoords
	{
		internal get { } //Length: 101
	}

	internal HexPosition HexPosition
	{
		internal get { } //Length: 161
	}

	internal int X
	{
		internal get { } //Length: 3
	}

	internal int Y
	{
		internal get { } //Length: 4
	}

	internal DiscreteVector2(int 丈丞丗丞丞丂世丆丒, int 丅三丟丌不丙丙丆世) { }

	internal DiscreteVector2(Vector3 一丞丘丆业东丌不丕) { }

	internal DiscreteVector2(Vector2 丈丅丁丁丗一丂且丁) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	internal HexCoords get_HexCoords() { }

	internal HexPosition get_HexPosition() { }

	internal int get_X() { }

	internal int get_Y() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	public static bool 专丛丌专丁丙丟世丙(DiscreteVector2 丅不不丑丘万丄丙三, DiscreteVector2 丑且丝丂丏业丄丞一) { }

	public bool 丗丏丁丕一且专专丙(DiscreteVector2 东丙丘丘万七且专丗) { }

	public static DiscreteVector2 世丅丘下上丘丞世万(DiscreteVector2 丐丅丄丘东业丂丅丘, DiscreteVector2 与丄丐一丄丙丄丄丛) { }

	public static bool 丙七东业丕一丙世世(DiscreteVector2 丅不不丑丘万丄丙三, DiscreteVector2 丑且丝丂丏业丄丞一) { }

	internal Vector2 业丙丛丏万丞丗丌下() { }

}
