namespace ZeroFormatter.Comparers;

internal class NullableEqualityComparer : IEqualityComparer<Nullable`1<T>>
{
	private readonly IEqualityComparer<T> innerComparer; //Field offset: 0x0

	public NullableEqualityComparer`1() { }

	public override bool Equals(Nullable<T> x, Nullable<T> y) { }

	public override int GetHashCode(Nullable<T> obj) { }

}
