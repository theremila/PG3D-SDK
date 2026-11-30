namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RefreshGameObjectResFormatter : Formatter<TTypeResolver, RefreshGameObjectRes>
{

	public RefreshGameObjectResFormatter`1() { }

	public virtual RefreshGameObjectRes Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RefreshGameObjectRes value) { }

}
