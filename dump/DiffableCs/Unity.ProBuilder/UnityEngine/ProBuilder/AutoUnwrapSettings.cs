namespace UnityEngine.ProBuilder;

public struct AutoUnwrapSettings
{
	internal enum Anchor : int
	{
		UpperLeft = 0,
		UpperCenter = 1,
		UpperRight = 2,
		MiddleLeft = 3,
		MiddleCenter = 4,
		MiddleRight = 5,
		LowerLeft = 6,
		LowerCenter = 7,
		LowerRight = 8,
		None = 9,
	}

	internal enum Fill : int
	{
		Fit = 0,
		Tile = 1,
		Stretch = 2,
	}

	[FormerlySerializedAs("useWorldSpace")]
	[SerializeField]
	private bool m_UseWorldSpace; //Field offset: 0x0
	[FormerlySerializedAs("flipU")]
	[SerializeField]
	private bool m_FlipU; //Field offset: 0x1
	[FormerlySerializedAs("flipV")]
	[SerializeField]
	private bool m_FlipV; //Field offset: 0x2
	[FormerlySerializedAs("swapUV")]
	[SerializeField]
	private bool m_SwapUV; //Field offset: 0x3
	[FormerlySerializedAs("fill")]
	[SerializeField]
	private Fill m_Fill; //Field offset: 0x4
	[FormerlySerializedAs("scale")]
	[SerializeField]
	private Vector2 m_Scale; //Field offset: 0x8
	[FormerlySerializedAs("offset")]
	[SerializeField]
	private Vector2 m_Offset; //Field offset: 0x10
	[FormerlySerializedAs("rotation")]
	[SerializeField]
	private float m_Rotation; //Field offset: 0x18
	[FormerlySerializedAs("anchor")]
	[SerializeField]
	private Anchor m_Anchor; //Field offset: 0x1C

	public Anchor anchor
	{
		 get { } //Length: 4
	}

	public Fill fill
	{
		 get { } //Length: 4
	}

	public bool flipU
	{
		 get { } //Length: 5
	}

	public bool flipV
	{
		 get { } //Length: 5
	}

	public Vector2 offset
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public float rotation
	{
		 get { } //Length: 6
	}

	public Vector2 scale
	{
		 get { } //Length: 19
	}

	public bool swapUV
	{
		 get { } //Length: 5
	}

	public static AutoUnwrapSettings tile
	{
		 get { } //Length: 45
	}

	public bool useWorldSpace
	{
		 get { } //Length: 4
	}

	public AutoUnwrapSettings(AutoUnwrapSettings unwrapSettings) { }

	public Anchor get_anchor() { }

	public Fill get_fill() { }

	public bool get_flipU() { }

	public bool get_flipV() { }

	public Vector2 get_offset() { }

	public float get_rotation() { }

	public Vector2 get_scale() { }

	public bool get_swapUV() { }

	public static AutoUnwrapSettings get_tile() { }

	public bool get_useWorldSpace() { }

	public void Reset() { }

	public void set_offset(Vector2 value) { }

	public virtual string ToString() { }

}
