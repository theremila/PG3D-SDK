namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer : IEqualityComparer<KeyTuple`2<T1, T2>>
{

	[Preserve]
	public KeyTupleEqualityComparer`2() { }

	public override bool Equals(KeyTuple<T1, T2> x, KeyTuple<T1, T2> y) { }

	public override int GetHashCode(KeyTuple<T1, T2> obj) { }

}
