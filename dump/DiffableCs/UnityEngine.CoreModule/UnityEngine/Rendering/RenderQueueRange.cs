namespace UnityEngine.Rendering;

public struct RenderQueueRange : IEquatable<RenderQueueRange>
{
	public static readonly int minimumBound; //Field offset: 0x0
	public static readonly int maximumBound; //Field offset: 0x4
	private int m_LowerBound; //Field offset: 0x0
	private int m_UpperBound; //Field offset: 0x4

	public static RenderQueueRange all
	{
		 get { } //Length: 22
	}

	public int lowerBound
	{
		 get { } //Length: 5
	}

	public int upperBound
	{
		 get { } //Length: 6
	}

	private static RenderQueueRange() { }

	public override bool Equals(RenderQueueRange other) { }

	public virtual bool Equals(object obj) { }

	public static RenderQueueRange get_all() { }

	public int get_lowerBound() { }

	public int get_upperBound() { }

	public virtual int GetHashCode() { }

}
