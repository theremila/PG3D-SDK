namespace ZeroFormatter.Formatters;

internal class DateTimeOffsetFormatter : Formatter<TTypeResolver, DateTimeOffset>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public DateTimeOffsetFormatter`1() { }

	public virtual DateTimeOffset Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, DateTimeOffset value) { }

}
