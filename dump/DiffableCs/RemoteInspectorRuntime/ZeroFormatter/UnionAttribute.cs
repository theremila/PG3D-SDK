namespace ZeroFormatter;

[AttributeUsage(1028, AllowMultiple = False, Inherited = False)]
internal class UnionAttribute : Attribute
{
	[CompilerGenerated]
	private Type[] <SubTypes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <FallbackType>k__BackingField; //Field offset: 0x18

	public private Type FallbackType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Type[] SubTypes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public UnionAttribute(Type[] subTypes) { }

	public UnionAttribute(Type[] subTypes, Type fallbackType) { }

	[CompilerGenerated]
	public Type get_FallbackType() { }

	[CompilerGenerated]
	public Type[] get_SubTypes() { }

	[CompilerGenerated]
	private void set_FallbackType(Type value) { }

	[CompilerGenerated]
	private void set_SubTypes(Type[] value) { }

}
