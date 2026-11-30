namespace MoonSharp.Interpreter;

[AttributeUsage(AttributeTargets::Method (64), Inherited = True, AllowMultiple = True)]
internal sealed class MoonSharpUserDataMetamethodAttribute : Attribute
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MoonSharpUserDataMetamethodAttribute(string name) { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	private void set_Name(string value) { }

}
