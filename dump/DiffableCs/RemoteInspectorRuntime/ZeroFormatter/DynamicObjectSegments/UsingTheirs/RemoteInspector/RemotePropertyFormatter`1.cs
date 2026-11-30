namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemotePropertyFormatter : Formatter<TTypeResolver, RemoteProperty>
{

	public RemotePropertyFormatter`1() { }

	public virtual RemoteProperty Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RemoteProperty value) { }

}
