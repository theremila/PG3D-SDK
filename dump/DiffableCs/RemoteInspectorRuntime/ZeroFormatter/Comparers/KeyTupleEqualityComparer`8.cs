namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer : IEqualityComparer<KeyTuple`8<T1, T2, T3, T4, T5, T6, T7, TRest>>
{

	[Preserve]
	public KeyTupleEqualityComparer`8() { }

	public override bool Equals(KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> x, KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> y) { }

	public override int GetHashCode(KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> obj) { }

}
