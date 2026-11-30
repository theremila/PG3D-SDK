namespace ZeroFormatter.Formatters;

internal class UInt16ArrayFormatter : Formatter<TTypeResolver, UInt16[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public UInt16ArrayFormatter`1() { }

	public virtual UInt16[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, UInt16[] value) { }

}
