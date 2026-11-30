namespace UsingTheirs.RemoteInspector;

public class ContextMenuGameObjectReq
{
	internal enum Action : int
	{
		None = 0,
		Duplicate = 1,
		Delete = 2,
	}

	public int instanceId; //Field offset: 0x10
	public Action action; //Field offset: 0x14

	public ContextMenuGameObjectReq() { }

}
