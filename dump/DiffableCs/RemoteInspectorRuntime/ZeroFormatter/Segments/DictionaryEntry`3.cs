namespace ZeroFormatter.Segments;

internal struct DictionaryEntry
{
	public readonly int HashCode; //Field offset: 0x0
	public readonly int Next; //Field offset: 0x0
	public readonly TKey Key; //Field offset: 0x0
	public readonly TValue Value; //Field offset: 0x0

	public DictionaryEntry`3(int hashCode, int next, TKey key, TValue value) { }

	public int Serialize(ref Byte[] bytes, int offset) { }

	public DictionaryEntry<TTypeResolver, TKey, TValue> WithNext(int next) { }

	public DictionaryEntry<TTypeResolver, TKey, TValue> WithValue(TValue value) { }

}
