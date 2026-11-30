namespace MoonSharp.Interpreter.Interop;

internal class MethodMemberDescriptor : FunctionMemberDescriptorBase, IOptimizableDescriptor, IWireableDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ParameterInfo, ParameterDescriptor> <>9__16_0; //Field offset: 0x8
		public static Func<ParameterDescriptor, Boolean> <>9__16_1; //Field offset: 0x10
		public static Func<ParameterInfo, Boolean> <>9__18_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal ParameterDescriptor <.ctor>b__16_0(ParameterInfo pi) { }

		internal bool <.ctor>b__16_1(ParameterDescriptor p) { }

		internal bool <CheckMethodIsCompatible>b__18_0(ParameterInfo p) { }

	}

	[CompilerGenerated]
	private MethodBase <MethodInfo>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private InteropAccessMode <AccessMode>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsConstructor>k__BackingField; //Field offset: 0x54
	private Func<Object, Object[], Object> m_OptimizedFunc; //Field offset: 0x58
	private Action<Object, Object[]> m_OptimizedAction; //Field offset: 0x60
	private bool m_IsAction; //Field offset: 0x68
	private bool m_IsArrayCtor; //Field offset: 0x69

	public private InteropAccessMode AccessMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsConstructor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private MethodBase MethodInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MethodMemberDescriptor(MethodBase methodBase, InteropAccessMode accessMode = 7) { }

	public static bool CheckMethodIsCompatible(MethodBase methodBase, bool throwException) { }

	public virtual DynValue Execute(Script script, object obj, ScriptExecutionContext context, CallbackArguments args) { }

	[CompilerGenerated]
	public InteropAccessMode get_AccessMode() { }

	[CompilerGenerated]
	public bool get_IsConstructor() { }

	[CompilerGenerated]
	public MethodBase get_MethodInfo() { }

	private override void MoonSharp.Interpreter.Interop.BasicDescriptors.IOptimizableDescriptor.Optimize() { }

	public override void PrepareForWiring(Table t) { }

	[CompilerGenerated]
	private void set_AccessMode(InteropAccessMode value) { }

	[CompilerGenerated]
	private void set_IsConstructor(bool value) { }

	[CompilerGenerated]
	private void set_MethodInfo(MethodBase value) { }

	public static MethodMemberDescriptor TryCreateIfVisible(MethodBase methodBase, InteropAccessMode accessMode, bool forceVisibility = false) { }

}
