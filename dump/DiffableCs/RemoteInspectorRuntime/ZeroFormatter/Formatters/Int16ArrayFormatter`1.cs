namespace ZeroFormatter.Formatters;

internal class Int16ArrayFormatter : Formatter<TTypeResolver, Int16[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public Int16ArrayFormatter`1() { }

	public virtual Int16[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Int16[] value) { }

}
