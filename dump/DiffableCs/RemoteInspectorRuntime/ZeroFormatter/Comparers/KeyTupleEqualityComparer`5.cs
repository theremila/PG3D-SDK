namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer : IEqualityComparer<KeyTuple`5<T1, T2, T3, T4, T5>>
{

	[Preserve]
	public KeyTupleEqualityComparer`5() { }

	public override bool Equals(KeyTuple<T1, T2, T3, T4, T5> x, KeyTuple<T1, T2, T3, T4, T5> y) { }

	public override int GetHashCode(KeyTuple<T1, T2, T3, T4, T5> obj) { }

}
