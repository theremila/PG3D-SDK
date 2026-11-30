namespace ZeroFormatter.Comparers;

internal class ErrorEqualityComparer : IEqualityComparer<T>, IErrorEqualityComparer
{
	private readonly Exception exception; //Field offset: 0x0

	public ErrorEqualityComparer`1() { }

	public override bool Equals(T x, T y) { }

	public override int GetHashCode(T obj) { }

}
