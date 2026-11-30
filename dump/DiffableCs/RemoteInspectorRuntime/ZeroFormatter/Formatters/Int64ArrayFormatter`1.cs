namespace ZeroFormatter.Formatters;

internal class Int64ArrayFormatter : Formatter<TTypeResolver, Int64[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public Int64ArrayFormatter`1() { }

	public virtual Int64[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Int64[] value) { }

}
