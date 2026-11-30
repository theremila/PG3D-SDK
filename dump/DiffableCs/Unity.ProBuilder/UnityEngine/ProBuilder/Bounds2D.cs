namespace UnityEngine.ProBuilder;

internal sealed class Bounds2D
{
	public Vector2 center; //Field offset: 0x10
	[SerializeField]
	private Vector2 m_Size; //Field offset: 0x18
	[SerializeField]
	private Vector2 m_Extents; //Field offset: 0x20

	public Vector2 size
	{
		 get { } //Length: 19
	}

	public Bounds2D(IList<Vector2> points) { }

	public Bounds2D(IList<Vector2> points, IList<Int32> indexes) { }

	public static Vector2 Center(IList<Vector2> points) { }

	public static Vector2 Center(IList<Vector2> points, IList<Int32> indexes) { }

	public Vector2 get_size() { }

	public void SetWithPoints(IList<Vector2> points) { }

	public void SetWithPoints(IList<Vector2> points, IList<Int32> indexes) { }

	public virtual string ToString() { }

}
