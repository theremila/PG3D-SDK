namespace PuppeteerSharp.Messaging;

internal class InputDispatchKeyEventRequest
{
	[CompilerGenerated]
	private DispatchKeyEventType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Modifiers>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <WindowsVirtualKeyCode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Code>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Key>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Text>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <UnmodifiedText>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <AutoRepeat>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <Location>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private bool <IsKeypad>k__BackingField; //Field offset: 0x48

	public bool AutoRepeat
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Code
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsKeypad
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Key
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int Location
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Modifiers
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Text
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DispatchKeyEventType Type
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string UnmodifiedText
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int WindowsVirtualKeyCode
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public InputDispatchKeyEventRequest() { }

	[CompilerGenerated]
	public void set_AutoRepeat(bool value) { }

	[CompilerGenerated]
	public void set_Code(string value) { }

	[CompilerGenerated]
	public void set_IsKeypad(bool value) { }

	[CompilerGenerated]
	public void set_Key(string value) { }

	[CompilerGenerated]
	public void set_Location(int value) { }

	[CompilerGenerated]
	public void set_Modifiers(int value) { }

	[CompilerGenerated]
	public void set_Text(string value) { }

	[CompilerGenerated]
	public void set_Type(DispatchKeyEventType value) { }

	[CompilerGenerated]
	public void set_UnmodifiedText(string value) { }

	[CompilerGenerated]
	public void set_WindowsVirtualKeyCode(int value) { }

}
