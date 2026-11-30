namespace MoonSharp.Interpreter;

[AttributeUsage(12, Inherited = False, AllowMultiple = False)]
internal sealed class MoonSharpUserDataAttribute : Attribute
{
	[CompilerGenerated]
	private InteropAccessMode <AccessMode>k__BackingField; //Field offset: 0x10

	public InteropAccessMode AccessMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public MoonSharpUserDataAttribute() { }

	[CompilerGenerated]
	public InteropAccessMode get_AccessMode() { }

	[CompilerGenerated]
	public void set_AccessMode(InteropAccessMode value) { }

}
