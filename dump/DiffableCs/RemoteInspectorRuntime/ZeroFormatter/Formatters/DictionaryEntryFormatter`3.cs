namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class DictionaryEntryFormatter : Formatter<TTypeResolver, DictionaryEntry`3<TTypeResolver, TKey, TValue>>
{

	[Preserve]
	public DictionaryEntryFormatter`3() { }

	public virtual DictionaryEntry<TTypeResolver, TKey, TValue> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, DictionaryEntry<TTypeResolver, TKey, TValue> value) { }

}
