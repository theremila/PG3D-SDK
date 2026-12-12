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

	internal DiscreteVector2(int 丛丟丆丅丆丞丟丗丁, int 世下业丈东丟万丝丂) { }

	internal DiscreteVector2(Vector3 丘丝一上丅世丙上丙) { }

	internal DiscreteVector2(Vector2 业丟丙丙万三丒专专) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	internal HexCoords get_HexCoords() { }

	internal HexPosition get_HexPosition() { }

	internal int get_X() { }

	internal int get_Y() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	public bool 丌丑丅丛丏丞三丄丌(DiscreteVector2 丙丁不下下丅东丄三) { }

	public static bool 且东专丈丐万上与丛(DiscreteVector2 三世专丝丁与专世一, DiscreteVector2 丞不丘丙下丕专丝丛) { }

	internal Vector2 丘丐丝丐丈丞万丟丁() { }

	public static DiscreteVector2 丙丞丒丝不七丅丒专(DiscreteVector2 上丐东下不丙下丝七, DiscreteVector2 丏世丒专丑丒丞丞下) { }

	public static bool 丝丛东丅业丁上丏三(DiscreteVector2 三世专丝丁与专世一, DiscreteVector2 丞不丘丙下丕专丝丛) { }

}
