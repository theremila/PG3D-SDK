namespace MoonSharp.Interpreter.Diagnostics;

internal class PerformanceResult
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <Counter>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Instances>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <Global>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private PerformanceCounterType <Type>k__BackingField; //Field offset: 0x28

	public internal long Counter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public internal bool Global
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal int Instances
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal PerformanceCounterType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public PerformanceResult() { }

	[CompilerGenerated]
	public long get_Counter() { }

	[CompilerGenerated]
	public bool get_Global() { }

	[CompilerGenerated]
	public int get_Instances() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public PerformanceCounterType get_Type() { }

	public static string PerformanceCounterTypeToString(PerformanceCounterType Type) { }

	[CompilerGenerated]
	internal void set_Counter(long value) { }

	[CompilerGenerated]
	internal void set_Global(bool value) { }

	[CompilerGenerated]
	internal void set_Instances(int value) { }

	[CompilerGenerated]
	internal void set_Name(string value) { }

	[CompilerGenerated]
	internal void set_Type(PerformanceCounterType value) { }

	public virtual string ToString() { }

}
