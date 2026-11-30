namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer : IEqualityComparer<KeyTuple`3<T1, T2, T3>>
{

	[Preserve]
	public KeyTupleEqualityComparer`3() { }

	public override bool Equals(KeyTuple<T1, T2, T3> x, KeyTuple<T1, T2, T3> y) { }

	public override int GetHashCode(KeyTuple<T1, T2, T3> obj) { }

}
