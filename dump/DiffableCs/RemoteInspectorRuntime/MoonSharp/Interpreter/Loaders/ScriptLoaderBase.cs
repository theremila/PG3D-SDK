namespace MoonSharp.Interpreter.Loaders;

internal abstract class ScriptLoaderBase : IScriptLoader
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, String> <>9__8_0; //Field offset: 0x8
		public static Func<String, Boolean> <>9__8_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <UnpackStringPaths>b__8_0(string s) { }

		internal bool <UnpackStringPaths>b__8_1(string s) { }

	}

	[CompilerGenerated]
	private String[] <ModulePaths>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IgnoreLuaPathGlobal>k__BackingField; //Field offset: 0x18

	public bool IgnoreLuaPathGlobal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public String[] ModulePaths
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected ScriptLoaderBase() { }

	[CompilerGenerated]
	public bool get_IgnoreLuaPathGlobal() { }

	[CompilerGenerated]
	public String[] get_ModulePaths() { }

	public static String[] GetDefaultEnvironmentPaths() { }

	public abstract object LoadFile(string file, Table globalContext) { }

	public override string ResolveFileName(string filename, Table globalContext) { }

	protected override string ResolveModuleName(string modname, String[] paths) { }

	public override string ResolveModuleName(string modname, Table globalContext) { }

	public abstract bool ScriptFileExists(string name) { }

	[CompilerGenerated]
	public void set_IgnoreLuaPathGlobal(bool value) { }

	[CompilerGenerated]
	public void set_ModulePaths(String[] value) { }

	public static String[] UnpackStringPaths(string str) { }

}
