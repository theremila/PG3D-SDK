namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class LazyDictionaryFormatter : Formatter<TTypeResolver, ILazyDictionary`2<TKey, TValue>>
{

	[Preserve]
	public LazyDictionaryFormatter`3() { }

	public virtual ILazyDictionary<TKey, TValue> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, ILazyDictionary<TKey, TValue> value) { }

}
