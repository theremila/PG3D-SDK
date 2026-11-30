namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class NullableArrayChangeTypeFormatter : Formatter<TTypeResolver, Nullable`1<ArrayChangeType>>
{

	public NullableArrayChangeTypeFormatter`1() { }

	public virtual Nullable<ArrayChangeType> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<ArrayChangeType> value) { }

}
