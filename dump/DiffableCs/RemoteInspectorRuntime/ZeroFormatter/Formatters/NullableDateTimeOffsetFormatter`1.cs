namespace ZeroFormatter.Formatters;

internal class NullableDateTimeOffsetFormatter : Formatter<TTypeResolver, Nullable`1<DateTimeOffset>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableDateTimeOffsetFormatter`1() { }

	public virtual Nullable<DateTimeOffset> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<DateTimeOffset> value) { }

}
