namespace ZeroFormatter.Formatters;

internal class DateTimeFormatter : Formatter<TTypeResolver, DateTime>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public DateTimeFormatter`1() { }

	public virtual DateTime Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, DateTime value) { }

}
