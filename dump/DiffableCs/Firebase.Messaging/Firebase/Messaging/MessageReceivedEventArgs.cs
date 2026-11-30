namespace Firebase.Messaging;

public sealed class MessageReceivedEventArgs : EventArgs
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private FirebaseMessage <Message>k__BackingField; //Field offset: 0x10

	public FirebaseMessage Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MessageReceivedEventArgs(FirebaseMessage msg) { }

	[CompilerGenerated]
	public FirebaseMessage get_Message() { }

	[CompilerGenerated]
	public void set_Message(FirebaseMessage value) { }

}
