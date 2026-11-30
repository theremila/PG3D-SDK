namespace UnityEngine.ProBuilder;

public struct Edge : IEquatable<Edge>
{
	public static readonly Edge Empty; //Field offset: 0x0
	public int a; //Field offset: 0x0
	public int b; //Field offset: 0x4

	private static Edge() { }

	public Edge(int a, int b) { }

	public override bool Equals(Edge other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}
