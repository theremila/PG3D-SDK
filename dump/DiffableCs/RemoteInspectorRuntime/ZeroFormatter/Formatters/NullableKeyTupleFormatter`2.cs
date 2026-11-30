namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class NullableKeyTupleFormatter : Formatter<TTypeResolver, Nullable`1<KeyTuple`1<T1>>>
{
	private readonly Formatter<TTypeResolver, T1> formatter1; //Field offset: 0x0

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	[Preserve]
	public NullableKeyTupleFormatter`2() { }

	public virtual Nullable<KeyTuple`1<T1>> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<KeyTuple`1<T1>> value) { }

}
