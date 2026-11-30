namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer : IEqualityComparer<KeyTuple`1<T1>>
{

	[Preserve]
	public KeyTupleEqualityComparer`1() { }

	public override bool Equals(KeyTuple<T1> x, KeyTuple<T1> y) { }

	public override int GetHashCode(KeyTuple<T1> obj) { }

}
