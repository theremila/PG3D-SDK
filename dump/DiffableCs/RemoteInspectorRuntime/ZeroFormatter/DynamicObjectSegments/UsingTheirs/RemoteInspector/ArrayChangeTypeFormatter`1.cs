namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class ArrayChangeTypeFormatter : Formatter<TTypeResolver, ArrayChangeType>
{

	public ArrayChangeTypeFormatter`1() { }

	public virtual ArrayChangeType Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, ArrayChangeType value) { }

}
