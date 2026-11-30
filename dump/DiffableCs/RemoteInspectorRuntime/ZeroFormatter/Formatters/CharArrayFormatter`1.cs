namespace ZeroFormatter.Formatters;

internal class CharArrayFormatter : Formatter<TTypeResolver, Char[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public CharArrayFormatter`1() { }

	public virtual Char[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Char[] value) { }

}
