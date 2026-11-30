namespace ZeroFormatter.Formatters;

internal class NullableTimeSpanFormatter : Formatter<TTypeResolver, Nullable`1<TimeSpan>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableTimeSpanFormatter`1() { }

	public virtual Nullable<TimeSpan> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<TimeSpan> value) { }

}
