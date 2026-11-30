namespace UsingTheirs.RemoteInspector;

public class ChangedGameObject
{
	public int instanceId; //Field offset: 0x10
	public bool active; //Field offset: 0x14
	public ChangedComponent component; //Field offset: 0x18

	public ChangedGameObject() { }

}
