namespace ZeroFormatter.Formatters;

internal class InterfaceDictionaryFormatter : Formatter<TTypeResolver, IDictionary`2<TKey, TValue>>
{
	private readonly Formatter<TTypeResolver, KeyValuePair`2<TKey, TValue>> formatter; //Field offset: 0x0

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	public InterfaceDictionaryFormatter`3() { }

	public virtual IDictionary<TKey, TValue> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, IDictionary<TKey, TValue> value) { }

}
