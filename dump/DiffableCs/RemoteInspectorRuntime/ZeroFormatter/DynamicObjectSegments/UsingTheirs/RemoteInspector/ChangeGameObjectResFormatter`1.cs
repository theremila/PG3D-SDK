namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class ChangeGameObjectResFormatter : Formatter<TTypeResolver, ChangeGameObjectRes>
{

	public ChangeGameObjectResFormatter`1() { }

	public virtual ChangeGameObjectRes Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, ChangeGameObjectRes value) { }

}
