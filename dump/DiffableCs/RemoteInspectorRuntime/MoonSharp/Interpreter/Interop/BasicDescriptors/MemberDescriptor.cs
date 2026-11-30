namespace MoonSharp.Interpreter.Interop.BasicDescriptors;

[Extension]
internal static class MemberDescriptor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public IMemberDescriptor desc; //Field offset: 0x10
		public Script script; //Field offset: 0x18
		public object obj; //Field offset: 0x20

		public <>c__DisplayClass4_0() { }

		internal DynValue <GetGetterCallbackAsDynValue>b__0(ScriptExecutionContext p1, CallbackArguments p2) { }

	}


	[Extension]
	public static bool CanExecute(IMemberDescriptor desc) { }

	[Extension]
	public static bool CanRead(IMemberDescriptor desc) { }

	[Extension]
	public static bool CanWrite(IMemberDescriptor desc) { }

	[Extension]
	public static void CheckAccess(IMemberDescriptor desc, MemberDescriptorAccess access, object obj) { }

	[Extension]
	public static DynValue GetGetterCallbackAsDynValue(IMemberDescriptor desc, Script script, object obj) { }

	[Extension]
	public static bool HasAllFlags(MemberDescriptorAccess access, MemberDescriptorAccess flag) { }

	[Extension]
	public static IMemberDescriptor WithAccessOrNull(IMemberDescriptor desc, MemberDescriptorAccess access) { }

}
