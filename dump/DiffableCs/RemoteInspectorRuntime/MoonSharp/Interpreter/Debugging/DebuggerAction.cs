namespace MoonSharp.Interpreter.Debugging;

internal class DebuggerAction
{
	internal enum ActionType : int
	{
		ByteCodeStepIn = 0,
		ByteCodeStepOver = 1,
		ByteCodeStepOut = 2,
		StepIn = 3,
		StepOver = 4,
		StepOut = 5,
		Run = 6,
		ToggleBreakpoint = 7,
		SetBreakpoint = 8,
		ClearBreakpoint = 9,
		ResetBreakpoints = 10,
		Refresh = 11,
		HardRefresh = 12,
		None = 13,
	}

	[CompilerGenerated]
	private ActionType <Action>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DateTime <TimeStampUTC>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <SourceID>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <SourceLine>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private int <SourceCol>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Int32[] <Lines>k__BackingField; //Field offset: 0x30

	public ActionType Action
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TimeSpan Age
	{
		 get { } //Length: 85
	}

	public Int32[] Lines
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int SourceCol
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int SourceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int SourceLine
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private DateTime TimeStampUTC
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public DebuggerAction() { }

	[CompilerGenerated]
	public ActionType get_Action() { }

	public TimeSpan get_Age() { }

	[CompilerGenerated]
	public Int32[] get_Lines() { }

	[CompilerGenerated]
	public int get_SourceCol() { }

	[CompilerGenerated]
	public int get_SourceID() { }

	[CompilerGenerated]
	public int get_SourceLine() { }

	[CompilerGenerated]
	public DateTime get_TimeStampUTC() { }

	[CompilerGenerated]
	public void set_Action(ActionType value) { }

	[CompilerGenerated]
	public void set_Lines(Int32[] value) { }

	[CompilerGenerated]
	public void set_SourceCol(int value) { }

	[CompilerGenerated]
	public void set_SourceID(int value) { }

	[CompilerGenerated]
	public void set_SourceLine(int value) { }

	[CompilerGenerated]
	private void set_TimeStampUTC(DateTime value) { }

	public virtual string ToString() { }

}
