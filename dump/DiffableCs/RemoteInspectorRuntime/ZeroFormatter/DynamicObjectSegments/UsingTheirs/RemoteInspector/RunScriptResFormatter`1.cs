namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RunScriptResFormatter : Formatter<TTypeResolver, RunScriptRes>
{

	public RunScriptResFormatter`1() { }

	public virtual RunScriptRes Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RunScriptRes value) { }

}
