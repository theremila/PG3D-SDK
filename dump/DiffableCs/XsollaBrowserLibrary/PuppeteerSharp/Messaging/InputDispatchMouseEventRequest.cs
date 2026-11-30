namespace PuppeteerSharp.Messaging;

internal class InputDispatchMouseEventRequest
{
	[CompilerGenerated]
	private MouseEventType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private MouseButton <Button>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private decimal <X>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private decimal <Y>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Modifiers>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <ClickCount>k__BackingField; //Field offset: 0x3C

	public MouseButton Button
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int ClickCount
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Modifiers
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public MouseEventType Type
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public decimal X
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public decimal Y
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public InputDispatchMouseEventRequest() { }

	[CompilerGenerated]
	public void set_Button(MouseButton value) { }

	[CompilerGenerated]
	public void set_ClickCount(int value) { }

	[CompilerGenerated]
	public void set_Modifiers(int value) { }

	[CompilerGenerated]
	public void set_Type(MouseEventType value) { }

	[CompilerGenerated]
	public void set_X(decimal value) { }

	[CompilerGenerated]
	public void set_Y(decimal value) { }

}
