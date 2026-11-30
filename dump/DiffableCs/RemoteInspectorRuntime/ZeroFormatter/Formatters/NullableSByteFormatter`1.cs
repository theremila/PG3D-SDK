namespace ZeroFormatter.Formatters;

internal class NullableSByteFormatter : Formatter<TTypeResolver, Nullable`1<SByte>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableSByteFormatter`1() { }

	public virtual Nullable<SByte> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<SByte> value) { }

}
