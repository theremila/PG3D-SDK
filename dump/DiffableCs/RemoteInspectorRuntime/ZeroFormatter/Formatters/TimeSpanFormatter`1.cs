namespace ZeroFormatter.Formatters;

internal class TimeSpanFormatter : Formatter<TTypeResolver, TimeSpan>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public TimeSpanFormatter`1() { }

	public virtual TimeSpan Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, TimeSpan value) { }

}
