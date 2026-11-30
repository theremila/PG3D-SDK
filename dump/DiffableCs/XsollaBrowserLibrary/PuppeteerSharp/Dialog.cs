namespace PuppeteerSharp;

internal class Dialog
{
	private readonly CDPSession _client; //Field offset: 0x10
	[CompilerGenerated]
	private DialogType <DialogType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <DefaultValue>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Message>k__BackingField; //Field offset: 0x28

	public string DefaultValue
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DialogType DialogType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Dialog(CDPSession client, DialogType type, string message, string defaultValue) { }

	public Task Accept(string promptText = "") { }

	public Task Dismiss() { }

	[CompilerGenerated]
	public DialogType get_DialogType() { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	public void set_DefaultValue(string value) { }

	[CompilerGenerated]
	public void set_DialogType(DialogType value) { }

	[CompilerGenerated]
	public void set_Message(string value) { }

}
