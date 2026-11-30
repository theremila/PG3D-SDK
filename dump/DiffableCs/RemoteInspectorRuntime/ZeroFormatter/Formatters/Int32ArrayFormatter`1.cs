namespace ZeroFormatter.Formatters;

internal class Int32ArrayFormatter : Formatter<TTypeResolver, Int32[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public Int32ArrayFormatter`1() { }

	public virtual Int32[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Int32[] value) { }

}
