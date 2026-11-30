namespace MoonSharp.Interpreter;

[AttributeUsage(AttributeTargets::Property (128), Inherited = True, AllowMultiple = True)]
internal sealed class MoonSharpPropertyAttribute : Attribute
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

	public MoonSharpPropertyAttribute() { }

	public MoonSharpPropertyAttribute(string name) { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	private void set_Name(string value) { }

}
