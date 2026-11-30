namespace ZeroFormatter.Formatters;

internal class NullableDateTimeFormatter : Formatter<TTypeResolver, Nullable`1<DateTime>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableDateTimeFormatter`1() { }

	public virtual Nullable<DateTime> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<DateTime> value) { }

}
