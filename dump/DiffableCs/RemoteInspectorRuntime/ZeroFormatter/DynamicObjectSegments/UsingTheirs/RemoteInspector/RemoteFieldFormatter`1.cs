namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteFieldFormatter : Formatter<TTypeResolver, RemoteField>
{

	public RemoteFieldFormatter`1() { }

	public virtual RemoteField Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RemoteField value) { }

}
