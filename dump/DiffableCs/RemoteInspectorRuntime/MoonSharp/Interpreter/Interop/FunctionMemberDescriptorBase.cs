namespace MoonSharp.Interpreter.Interop;

internal abstract class FunctionMemberDescriptorBase : IOverloadableMemberDescriptor, IMemberDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ParameterDescriptor, String> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <Initialize>b__28_0(ParameterDescriptor pi) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public Script script; //Field offset: 0x10
		public object obj; //Field offset: 0x18
		public FunctionMemberDescriptorBase <>4__this; //Field offset: 0x20

		public <>c__DisplayClass29_0() { }

		internal DynValue <GetCallback>b__0(ScriptExecutionContext c, CallbackArguments a) { }

	}

	[CompilerGenerated]
	private bool <IsStatic>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <SortDiscriminant>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ParameterDescriptor[] <Parameters>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Type <ExtensionMethodType>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Type <VarArgsArrayType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Type <VarArgsElementType>k__BackingField; //Field offset: 0x40

	public private override Type ExtensionMethodType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override bool IsStatic
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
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

	public private override string SortDiscriminant
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override Type VarArgsArrayType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override Type VarArgsElementType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected FunctionMemberDescriptorBase() { }

	protected override Object[] BuildArgumentList(Script script, object obj, ScriptExecutionContext context, CallbackArguments args, out List<Int32>& outParams) { }

	protected static DynValue BuildReturnValue(Script script, List<Int32> outParams, Object[] pars, object retv) { }

	public static DynValue CreateCallbackDynValue(Script script, MethodInfo mi, object obj = null) { }

	public abstract DynValue Execute(Script script, object obj, ScriptExecutionContext context, CallbackArguments args) { }

	[CompilerGenerated]
	public override Type get_ExtensionMethodType() { }

	[CompilerGenerated]
	public override bool get_IsStatic() { }

	public override MemberDescriptorAccess get_MemberAccess() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override ParameterDescriptor[] get_Parameters() { }

	[CompilerGenerated]
	public override string get_SortDiscriminant() { }

	[CompilerGenerated]
	public override Type get_VarArgsArrayType() { }

	[CompilerGenerated]
	public override Type get_VarArgsElementType() { }

	public Func<ScriptExecutionContext, CallbackArguments, DynValue> GetCallback(Script script, object obj = null) { }

	public DynValue GetCallbackAsDynValue(Script script, object obj = null) { }

	public CallbackFunction GetCallbackFunction(Script script, object obj = null) { }

	public override DynValue GetValue(Script script, object obj) { }

	protected void Initialize(string funcName, bool isStatic, ParameterDescriptor[] parameters, bool isExtensionMethod) { }

	[CompilerGenerated]
	private void set_ExtensionMethodType(Type value) { }

	[CompilerGenerated]
	private void set_IsStatic(bool value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_Parameters(ParameterDescriptor[] value) { }

	[CompilerGenerated]
	private void set_SortDiscriminant(string value) { }

	[CompilerGenerated]
	private void set_VarArgsArrayType(Type value) { }

	[CompilerGenerated]
	private void set_VarArgsElementType(Type value) { }

	public override void SetValue(Script script, object obj, DynValue v) { }

}
