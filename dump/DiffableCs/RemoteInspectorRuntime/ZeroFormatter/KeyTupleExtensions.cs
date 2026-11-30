namespace ZeroFormatter;

[Extension]
internal static class KeyTupleExtensions
{

	[Extension]
	public static IEnumerable<TValue> Get(ILookup<KeyTuple`2<TKey1, TKey2>, TValue> lookup, TKey1 tKey1, TKey2 tKey2) { }

	[Extension]
	public static IEnumerable<TValue> Get(ILookup<KeyTuple`3<TKey1, TKey2, TKey3>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3) { }

	[Extension]
	public static IEnumerable<TValue> Get(ILookup<KeyTuple`4<TKey1, TKey2, TKey3, TKey4>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4) { }

	[Extension]
	public static IEnumerable<TValue> Get(ILookup<KeyTuple`5<TKey1, TKey2, TKey3, TKey4, TKey5>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5) { }

	[Extension]
	public static IEnumerable<TValue> Get(ILookup<KeyTuple`6<TKey1, TKey2, TKey3, TKey4, TKey5, TKey6>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TKey6 tKey6) { }

	[Extension]
	public static IEnumerable<TValue> Get(ILookup<KeyTuple`7<TKey1, TKey2, TKey3, TKey4, TKey5, TKey6, TKey7>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TKey6 tKey6, TKey7 tKey7) { }

	[Extension]
	public static TValue GetValueOrDefault(IDictionary<KeyTuple`2<TKey1, TKey2>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TValue defaultValue = null) { }

	[Extension]
	public static TValue GetValueOrDefault(IDictionary<KeyTuple`3<TKey1, TKey2, TKey3>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TValue defaultValue = null) { }

	[Extension]
	public static TValue GetValueOrDefault(IDictionary<KeyTuple`4<TKey1, TKey2, TKey3, TKey4>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TValue defaultValue = null) { }

	[Extension]
	public static TValue GetValueOrDefault(IDictionary<KeyTuple`5<TKey1, TKey2, TKey3, TKey4, TKey5>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TValue defaultValue = null) { }

	[Extension]
	public static TValue GetValueOrDefault(IDictionary<KeyTuple`6<TKey1, TKey2, TKey3, TKey4, TKey5, TKey6>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TKey6 tKey6, TValue defaultValue = null) { }

	[Extension]
	public static TValue GetValueOrDefault(IDictionary<KeyTuple`7<TKey1, TKey2, TKey3, TKey4, TKey5, TKey6, TKey7>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TKey6 tKey6, TKey7 tKey7, TValue defaultValue = null) { }

}
