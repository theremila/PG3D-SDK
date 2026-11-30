namespace MoonSharp.Interpreter.Interop.StandardDescriptors.HardwiredDescriptors;

internal abstract class HardwiredMemberDescriptor : IMemberDescriptor
{
	[CompilerGenerated]
	private Type <MemberType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsStatic>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private MemberDescriptorAccess <MemberAccess>k__BackingField; //Field offset: 0x28

	public private override bool IsStatic
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override MemberDescriptorAccess MemberAccess
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Type MemberType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected HardwiredMemberDescriptor(Type memberType, string name, bool isStatic, MemberDescriptorAccess access) { }

	[CompilerGenerated]
	public override bool get_IsStatic() { }

	[CompilerGenerated]
	public override MemberDescriptorAccess get_MemberAccess() { }

	[CompilerGenerated]
	public Type get_MemberType() { }

	[CompilerGenerated]
	public override string get_Name() { }

	public override DynValue GetValue(Script script, object obj) { }

	protected override object GetValueImpl(Script script, object obj) { }

	[CompilerGenerated]
	private void set_IsStatic(bool value) { }

	[CompilerGenerated]
	private void set_MemberAccess(MemberDescriptorAccess value) { }

	[CompilerGenerated]
	private void set_MemberType(Type value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	public override void SetValue(Script script, object obj, DynValue value) { }

	protected override void SetValueImpl(Script script, object obj, object value) { }

}
