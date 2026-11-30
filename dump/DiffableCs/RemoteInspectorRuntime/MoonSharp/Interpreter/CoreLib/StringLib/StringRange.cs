namespace MoonSharp.Interpreter.CoreLib.StringLib;

internal class StringRange
{
	[CompilerGenerated]
	private int <Start>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <End>k__BackingField; //Field offset: 0x14

	public int End
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Start
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public StringRange() { }

	public StringRange(int start, int end) { }

	public string ApplyToString(string value) { }

	public static StringRange FromLuaRange(DynValue start, DynValue end, Nullable<Int32> defaultEnd = null) { }

	[CompilerGenerated]
	public int get_End() { }

	[CompilerGenerated]
	public int get_Start() { }

	public int Length() { }

	[CompilerGenerated]
	public void set_End(int value) { }

	[CompilerGenerated]
	public void set_Start(int value) { }

}
