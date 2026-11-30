namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class ContextMenuGameObjectReq_ActionFormatter : Formatter<TTypeResolver, Action>
{

	public ContextMenuGameObjectReq_ActionFormatter`1() { }

	public virtual Action Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Action value) { }

}
