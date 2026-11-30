namespace MoonSharp.Interpreter.Debugging;

internal class SourceRef
{
	[CompilerGenerated]
	private bool <IsClrLocation>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <SourceIdx>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <FromChar>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <ToChar>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <FromLine>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <ToLine>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private bool <IsStepStop>k__BackingField; //Field offset: 0x28
	public bool Breakpoint; //Field offset: 0x29
	[CompilerGenerated]
	private bool <CannotBreakpoint>k__BackingField; //Field offset: 0x2A

	public private bool CannotBreakpoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int FromChar
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int FromLine
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsClrLocation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsStepStop
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int SourceIdx
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int ToChar
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int ToLine
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SourceRef(int sourceIdx, int from, int to, int fromline, int toline, bool isStepStop) { }

	public SourceRef(SourceRef src, bool isStepStop) { }

	public string FormatLocation(Script script, bool forceClassicFormat = false) { }

	[CompilerGenerated]
	public bool get_CannotBreakpoint() { }

	[CompilerGenerated]
	public int get_FromChar() { }

	[CompilerGenerated]
	public int get_FromLine() { }

	[CompilerGenerated]
	public bool get_IsClrLocation() { }

	[CompilerGenerated]
	public bool get_IsStepStop() { }

	[CompilerGenerated]
	public int get_SourceIdx() { }

	[CompilerGenerated]
	public int get_ToChar() { }

	[CompilerGenerated]
	public int get_ToLine() { }

	internal static SourceRef GetClrLocation() { }

	internal int GetLocationDistance(int sourceIdx, int line, int col) { }

	public bool IncludesLocation(int sourceIdx, int line, int col) { }

	[CompilerGenerated]
	private void set_CannotBreakpoint(bool value) { }

	[CompilerGenerated]
	private void set_FromChar(int value) { }

	[CompilerGenerated]
	private void set_FromLine(int value) { }

	[CompilerGenerated]
	private void set_IsClrLocation(bool value) { }

	[CompilerGenerated]
	private void set_IsStepStop(bool value) { }

	[CompilerGenerated]
	private void set_SourceIdx(int value) { }

	[CompilerGenerated]
	private void set_ToChar(int value) { }

	[CompilerGenerated]
	private void set_ToLine(int value) { }

	public SourceRef SetNoBreakPoint() { }

	public virtual string ToString() { }

}
