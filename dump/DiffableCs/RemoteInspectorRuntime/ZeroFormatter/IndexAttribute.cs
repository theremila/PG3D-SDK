namespace ZeroFormatter;

[AttributeUsage(384, AllowMultiple = False, Inherited = True)]
internal class IndexAttribute : Attribute
{
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x10

	public private int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IndexAttribute(int index) { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	private void set_Index(int value) { }

}
