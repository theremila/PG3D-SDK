namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer : IEqualityComparer<KeyTuple`4<T1, T2, T3, T4>>
{

	[Preserve]
	public KeyTupleEqualityComparer`4() { }

	public override bool Equals(KeyTuple<T1, T2, T3, T4> x, KeyTuple<T1, T2, T3, T4> y) { }

	public override int GetHashCode(KeyTuple<T1, T2, T3, T4> obj) { }

}
