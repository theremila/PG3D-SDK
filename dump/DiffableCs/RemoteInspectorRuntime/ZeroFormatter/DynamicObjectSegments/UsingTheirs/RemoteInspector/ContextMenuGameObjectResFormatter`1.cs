namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class ContextMenuGameObjectResFormatter : Formatter<TTypeResolver, ContextMenuGameObjectRes>
{

	public ContextMenuGameObjectResFormatter`1() { }

	public virtual ContextMenuGameObjectRes Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, ContextMenuGameObjectRes value) { }

}
