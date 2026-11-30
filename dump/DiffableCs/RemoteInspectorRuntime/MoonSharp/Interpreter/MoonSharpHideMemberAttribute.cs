namespace MoonSharp.Interpreter;

[AttributeUsage(12, Inherited = True, AllowMultiple = True)]
internal sealed class MoonSharpHideMemberAttribute : Attribute
{
	[CompilerGenerated]
	private string <MemberName>k__BackingField; //Field offset: 0x10

	public private string MemberName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MoonSharpHideMemberAttribute(string memberName) { }

	[CompilerGenerated]
	public string get_MemberName() { }

	[CompilerGenerated]
	private void set_MemberName(string value) { }

}
