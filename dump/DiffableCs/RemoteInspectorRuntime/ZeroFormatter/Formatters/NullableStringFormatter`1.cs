namespace ZeroFormatter.Formatters;

internal class NullableStringFormatter : Formatter<TTypeResolver, String>
{
	private static readonly Encoding encoding; //Field offset: 0x0

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	private static NullableStringFormatter`1() { }

	public NullableStringFormatter`1() { }

	public virtual string Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, string value) { }

}
