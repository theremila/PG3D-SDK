namespace ZeroFormatter.Formatters;

internal class NullableDecimalFormatter : Formatter<TTypeResolver, Nullable`1<Decimal>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableDecimalFormatter`1() { }

	public virtual Nullable<Decimal> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Decimal> value) { }

}
