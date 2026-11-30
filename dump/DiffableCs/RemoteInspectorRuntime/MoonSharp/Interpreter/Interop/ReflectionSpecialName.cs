namespace MoonSharp.Interpreter.Interop;

internal struct ReflectionSpecialName
{
	[CompilerGenerated]
	private ReflectionSpecialNameType <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <Argument>k__BackingField; //Field offset: 0x8

	public private string Argument
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReflectionSpecialNameType Type
	{
		[CompilerGenerated]
		 get { } //Length: 3
		[CompilerGenerated]
		private set { } //Length: 3
	}

	public ReflectionSpecialName(ReflectionSpecialNameType type, string argument = null) { }

	public ReflectionSpecialName(string name) { }

	[CompilerGenerated]
	public string get_Argument() { }

	[CompilerGenerated]
	public ReflectionSpecialNameType get_Type() { }

	[CompilerGenerated]
	private void set_Argument(string value) { }

	[CompilerGenerated]
	private void set_Type(ReflectionSpecialNameType value) { }

}
