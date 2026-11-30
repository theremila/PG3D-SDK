namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteArrayFieldFormatter : Formatter<TTypeResolver, RemoteArrayField>
{

	public RemoteArrayFieldFormatter`1() { }

	public virtual RemoteArrayField Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RemoteArrayField value) { }

}
