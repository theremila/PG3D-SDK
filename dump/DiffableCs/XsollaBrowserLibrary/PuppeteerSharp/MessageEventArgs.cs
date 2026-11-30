namespace PuppeteerSharp;

internal class MessageEventArgs
{
	[CompilerGenerated]
	private string <MessageID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private JToken <MessageData>k__BackingField; //Field offset: 0x18

	public internal JToken MessageData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal string MessageID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public MessageEventArgs() { }

	[CompilerGenerated]
	public JToken get_MessageData() { }

	[CompilerGenerated]
	public string get_MessageID() { }

	[CompilerGenerated]
	internal void set_MessageData(JToken value) { }

	[CompilerGenerated]
	internal void set_MessageID(string value) { }

}
