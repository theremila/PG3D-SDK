namespace MoonSharp.Interpreter.Interop;

internal class ValueTypeDefaultCtorMemberDescriptor : IOverloadableMemberDescriptor, IMemberDescriptor, IWireableDescriptor
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <ValueTypeDefaultCtor>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ParameterDescriptor[] <Parameters>k__BackingField; //Field offset: 0x20

	public override Type ExtensionMethodType
	{
		 get { } //Length: 3
	}

	public override bool IsStatic
	{
		 get { } //Length: 3
	}

	public override MemberDescriptorAccess MemberAccess
	{
		 get { } //Length: 6
	}

	public private override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override ParameterDescriptor[] Parameters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string SortDiscriminant
	{
		 get { } //Length: 44
	}

	public private Type ValueTypeDefaultCtor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override Type VarArgsArrayType
	{
		 get { } //Length: 3
	}

	public override Type VarArgsElementType
	{
		 get { } //Length: 3
	}

	public ValueTypeDefaultCtorMemberDescriptor(Type valueType) { }

	public override DynValue Execute(Script script, object obj, ScriptExecutionContext context, CallbackArguments args) { }

	public override Type get_ExtensionMethodType() { }

	public override bool get_IsStatic() { }

	public override MemberDescriptorAccess get_MemberAccess() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override ParameterDescriptor[] get_Parameters() { }

	public override string get_SortDiscriminant() { }

	[CompilerGenerated]
	public Type get_ValueTypeDefaultCtor() { }

	public override Type get_VarArgsArrayType() { }

	public override Type get_VarArgsElementType() { }

	public override DynValue GetValue(Script script, object obj) { }

	public override void PrepareForWiring(Table t) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_Parameters(ParameterDescriptor[] value) { }

	[CompilerGenerated]
	private void set_ValueTypeDefaultCtor(Type value) { }

	public override void SetValue(Script script, object obj, DynValue value) { }

}
