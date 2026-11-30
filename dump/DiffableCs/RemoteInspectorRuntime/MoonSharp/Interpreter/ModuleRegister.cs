namespace MoonSharp.Interpreter;

[Extension]
internal static class ModuleRegister
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MethodInfo, Boolean> <>9__2_0; //Field offset: 0x8
		public static Func<FieldInfo, Boolean> <>9__2_1; //Field offset: 0x10
		public static Func<FieldInfo, Boolean> <>9__2_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <RegisterModuleType>b__2_0(MethodInfo __mi) { }

		internal bool <RegisterModuleType>b__2_1(FieldInfo _mi) { }

		internal bool <RegisterModuleType>b__2_2(FieldInfo _mi) { }

	}


	private static Table CreateModuleNamespace(Table gtable, Type t) { }

	[Extension]
	public static Table RegisterConstants(Table table) { }

	[Extension]
	public static Table RegisterCoreModules(Table table, CoreModules modules) { }

	[Extension]
	public static Table RegisterModuleType(Table gtable, Type t) { }

	[Extension]
	public static Table RegisterModuleType(Table table) { }

	private static void RegisterScriptField(FieldInfo fi, object o, Table table, Type t, string name) { }

	private static void RegisterScriptFieldAsConst(FieldInfo fi, object o, Table table, Type t, string name) { }

}
