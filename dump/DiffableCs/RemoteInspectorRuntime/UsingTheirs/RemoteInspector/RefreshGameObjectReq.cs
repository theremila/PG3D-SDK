namespace UsingTheirs.RemoteInspector;

public class RefreshGameObjectReq
{
	public int instanceId; //Field offset: 0x10
	public bool includeComponents; //Field offset: 0x14
	public bool includeChildren; //Field offset: 0x15

	public RefreshGameObjectReq() { }

}
