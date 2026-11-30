namespace ExitGames.Client.Photon;

[DefaultMember("Item")]
public class EventData
{
	public byte Code; //Field offset: 0x10
	public Dictionary<Byte, Object> Parameters; //Field offset: 0x18

	public object Item
	{
		 get { } //Length: 104
	}

	public EventData() { }

	public object get_Item(byte key) { }

	public virtual string ToString() { }

	public string ToStringFull() { }

}
