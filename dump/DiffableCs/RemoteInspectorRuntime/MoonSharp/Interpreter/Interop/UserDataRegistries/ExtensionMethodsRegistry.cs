namespace MoonSharp.Interpreter.Interop.UserDataRegistries;

internal class ExtensionMethodsRegistry
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MethodInfo, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <RegisterExtensionType>b__5_0(MethodInfo _mi) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Type extendedType; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal bool <GetExtensionMethodsByNameAndType>b__0(IOverloadableMemberDescriptor d) { }

	}

	private class UnresolvedGenericMethod
	{
		public readonly MethodInfo Method; //Field offset: 0x10
		public readonly InteropAccessMode AccessMode; //Field offset: 0x18
		public readonly HashSet<Type> AlreadyAddedTypes; //Field offset: 0x20

		public UnresolvedGenericMethod(MethodInfo mi, InteropAccessMode mode) { }

	}

	private static object s_Lock; //Field offset: 0x0
	private static MultiDictionary<String, IOverloadableMemberDescriptor> s_Registry; //Field offset: 0x8
	private static MultiDictionary<String, UnresolvedGenericMethod> s_UnresolvedGenericsRegistry; //Field offset: 0x10
	private static int s_ExtensionMethodChangeVersion; //Field offset: 0x18

	private static ExtensionMethodsRegistry() { }

	public ExtensionMethodsRegistry() { }

	private static object FrameworkGetMethods() { }

	public static IEnumerable<IOverloadableMemberDescriptor> GetExtensionMethodsByName(string name) { }

	public static List<IOverloadableMemberDescriptor> GetExtensionMethodsByNameAndType(string name, Type extendedType) { }

	public static int GetExtensionMethodsChangeVersion() { }

	private static Type GetGenericMatch(Type extensionType, Type extendedType) { }

	private static MethodInfo InstantiateMethodInfo(MethodInfo mi, Type extensionType, Type genericType, Type extendedType) { }

	public static void RegisterExtensionType(Type type, InteropAccessMode mode = 7) { }

}
