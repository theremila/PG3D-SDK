namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteArrayPropertyFormatter : Formatter<TTypeResolver, RemoteArrayProperty>
{

	public RemoteArrayPropertyFormatter`1() { }

	public virtual RemoteArrayProperty Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RemoteArrayProperty value) { }

}
