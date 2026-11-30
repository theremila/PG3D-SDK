namespace ZeroFormatter.Formatters;

internal class KeyValuePairFormatter : Formatter<TTypeResolver, KeyValuePair`2<TKey, TValue>>
{

	public KeyValuePairFormatter`3() { }

	public virtual KeyValuePair<TKey, TValue> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, KeyValuePair<TKey, TValue> value) { }

}
