namespace ExitGames.Client.Photon.Chat;

public class ChatChannel
{
	public readonly string Name; //Field offset: 0x10
	public readonly List<String> Senders; //Field offset: 0x18
	public readonly List<Object> Messages; //Field offset: 0x20
	public int MessageLimit; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsPrivate>k__BackingField; //Field offset: 0x2C

	public private bool IsPrivate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int MessageCount
	{
		 get { } //Length: 60
	}

	public ChatChannel(string name) { }

	public void Add(string sender, object message) { }

	public void Add(String[] senders, Object[] messages) { }

	public void ClearMessages() { }

	[CompilerGenerated]
	public bool get_IsPrivate() { }

	public int get_MessageCount() { }

	[CompilerGenerated]
	protected private void set_IsPrivate(bool value) { }

	public string ToStringMessages() { }

	public void TruncateMessages() { }

}
