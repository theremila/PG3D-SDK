namespace ZeroFormatter.Formatters;

internal class NullableSingleFormatter : Formatter<TTypeResolver, Nullable`1<Single>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableSingleFormatter`1() { }

	public virtual Nullable<Single> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Single> value) { }

}
