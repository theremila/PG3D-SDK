namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class LazyLookupFormatter : Formatter<TTypeResolver, ILazyLookup`2<TKey, TValue>>
{

	[Preserve]
	public LazyLookupFormatter`3() { }

	public virtual ILazyLookup<TKey, TValue> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, ILazyLookup<TKey, TValue> value) { }

}
