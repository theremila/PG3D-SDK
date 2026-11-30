namespace UsingTheirs.RemoteInspector;

public class ChangedComponent
{
	public int instanceId; //Field offset: 0x10
	public bool hasEnabled; //Field offset: 0x14
	public bool enabled; //Field offset: 0x15
	public ChangedField field; //Field offset: 0x18
	public ChangedProperty property; //Field offset: 0x20
	public ChangedArray arrayField; //Field offset: 0x28
	public ChangedArray arrayProperty; //Field offset: 0x30

	public ChangedComponent() { }

}
