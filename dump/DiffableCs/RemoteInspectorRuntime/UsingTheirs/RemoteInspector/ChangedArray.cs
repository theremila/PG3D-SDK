namespace UsingTheirs.RemoteInspector;

public class ChangedArray
{
	public ArrayChangeType type; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public int length; //Field offset: 0x20
	public int index; //Field offset: 0x24
	public string value; //Field offset: 0x28

	public ChangedArray() { }

}
