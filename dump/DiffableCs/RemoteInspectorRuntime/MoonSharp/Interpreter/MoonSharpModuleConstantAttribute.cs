namespace MoonSharp.Interpreter;

[AttributeUsage(AttributeTargets::Field (256), Inherited = False, AllowMultiple = False)]
internal sealed class MoonSharpModuleConstantAttribute : Attribute
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MoonSharpModuleConstantAttribute() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

}
