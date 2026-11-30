namespace MoonSharp.Interpreter;

internal class RefIdObject
{
	private static int s_RefIDCounter; //Field offset: 0x0
	private int m_RefID; //Field offset: 0x10

	public int ReferenceID
	{
		 get { } //Length: 4
	}

	private static RefIdObject() { }

	public RefIdObject() { }

	public string FormatTypeString(string typeString) { }

	public int get_ReferenceID() { }

}
