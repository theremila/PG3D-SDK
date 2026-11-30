namespace ZeroFormatter.Formatters;

internal class CollectionFormatter : Formatter<TTypeResolver, TCollection>
{
	private readonly Formatter<TTypeResolver, TElement> formatter; //Field offset: 0x0
	private readonly Nullable<Int32> formatterLength; //Field offset: 0x0
	private readonly bool isList; //Field offset: 0x0

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	public CollectionFormatter`3() { }

	public virtual TCollection Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, TCollection value) { }

}
