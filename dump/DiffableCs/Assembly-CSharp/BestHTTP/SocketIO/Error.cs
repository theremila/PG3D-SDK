namespace BestHTTP.SocketIO;

public sealed class Error
{
	[CompilerGenerated]
	private SocketIOErrors <Code>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Message>k__BackingField; //Field offset: 0x18

	public private SocketIOErrors Code
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Error(SocketIOErrors code, string msg) { }

	[CompilerGenerated]
	public SocketIOErrors get_Code() { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	private void set_Code(SocketIOErrors value) { }

	[CompilerGenerated]
	private void set_Message(string value) { }

	public virtual string ToString() { }

}
