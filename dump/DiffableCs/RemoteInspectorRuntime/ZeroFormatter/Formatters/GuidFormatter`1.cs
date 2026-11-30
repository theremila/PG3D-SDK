namespace ZeroFormatter.Formatters;

internal class GuidFormatter : Formatter<TTypeResolver, Guid>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public GuidFormatter`1() { }

	public virtual Guid Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Guid value) { }

}
