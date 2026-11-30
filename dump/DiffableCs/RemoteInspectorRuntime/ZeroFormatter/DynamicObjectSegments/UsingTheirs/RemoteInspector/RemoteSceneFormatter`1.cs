namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteSceneFormatter : Formatter<TTypeResolver, RemoteScene>
{

	public RemoteSceneFormatter`1() { }

	public virtual RemoteScene Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RemoteScene value) { }

}
