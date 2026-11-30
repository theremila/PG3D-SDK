namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteComponentFormatter : Formatter<TTypeResolver, RemoteComponent>
{

	public RemoteComponentFormatter`1() { }

	public virtual RemoteComponent Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RemoteComponent value) { }

}
