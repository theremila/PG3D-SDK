namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteGameObjectFormatter : Formatter<TTypeResolver, RemoteGameObject>
{

	public RemoteGameObjectFormatter`1() { }

	public virtual RemoteGameObject Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RemoteGameObject value) { }

}
