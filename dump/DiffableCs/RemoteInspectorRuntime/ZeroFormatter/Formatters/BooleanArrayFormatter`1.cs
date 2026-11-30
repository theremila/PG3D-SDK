namespace ZeroFormatter.Formatters;

internal class BooleanArrayFormatter : Formatter<TTypeResolver, Boolean[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public BooleanArrayFormatter`1() { }

	public virtual Boolean[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Boolean[] value) { }

}
