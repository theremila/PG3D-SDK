namespace ZeroFormatter.Formatters;

internal class DictionaryFormatter : Formatter<TTypeResolver, Dictionary`2<TKey, TValue>>
{
	private readonly Formatter<TTypeResolver, KeyValuePair`2<TKey, TValue>> formatter; //Field offset: 0x0

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	public DictionaryFormatter`3() { }

	public virtual Dictionary<TKey, TValue> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Dictionary<TKey, TValue> value) { }

}
