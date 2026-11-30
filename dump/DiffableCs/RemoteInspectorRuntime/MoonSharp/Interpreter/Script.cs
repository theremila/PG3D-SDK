namespace MoonSharp.Interpreter;

internal class Script : IScriptPrivateResource
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Instruction, String> <>9__30_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__8_0(string s) { }

		internal string <.cctor>b__8_1(string s) { }

		internal string <SignalByteCodeChange>b__30_0(Instruction s) { }

	}

	public const string VERSION; //Field offset: 0x0
	public const string LUA_VERSION; //Field offset: 0x0
	[CompilerGenerated]
	private static ScriptOptions <DefaultOptions>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static ScriptGlobalOptions <GlobalOptions>k__BackingField; //Field offset: 0x8
	private Processor m_MainProcessor; //Field offset: 0x10
	private ByteCode m_ByteCode; //Field offset: 0x18
	private List<SourceCode> m_Sources; //Field offset: 0x20
	private Table m_GlobalTable; //Field offset: 0x28
	private IDebugger m_Debugger; //Field offset: 0x30
	private Table[] m_TypeMetatables; //Field offset: 0x38
	[CompilerGenerated]
	private ScriptOptions <Options>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private PerformanceStatistics <PerformanceStats>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Table <Registry>k__BackingField; //Field offset: 0x50

	public bool DebuggerEnabled
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public private static ScriptOptions DefaultOptions
	{
		[CompilerGenerated]
		 get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 105
	}

	public private static ScriptGlobalOptions GlobalOptions
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	public Table Globals
	{
		 get { } //Length: 5
	}

	private override Script MoonSharp.Interpreter.IScriptPrivateResource.OwnerScript
	{
		private get { } //Length: 4
	}

	public private ScriptOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PerformanceStatistics PerformanceStats
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Table Registry
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int SourceCodeCount
	{
		 get { } //Length: 60
	}

	private static Script() { }

	public Script() { }

	public Script(CoreModules coreModules) { }

	public void AttachDebugger(IDebugger debugger) { }

	public DynValue Call(object function) { }

	public DynValue Call(DynValue function, DynValue[] args) { }

	public DynValue Call(DynValue function) { }

	public DynValue Call(object function, Object[] args) { }

	public DynValue Call(DynValue function, Object[] args) { }

	public DynamicExpression CreateConstantDynamicExpression(string code, DynValue constant) { }

	public DynValue CreateCoroutine(object function) { }

	public DynValue CreateCoroutine(DynValue function) { }

	internal ScriptExecutionContext CreateDynamicExecutionContext(CallbackFunction func = null) { }

	public DynamicExpression CreateDynamicExpression(string code) { }

	public DynValue DoFile(string filename, Table globalContext = null, string codeFriendlyName = null) { }

	public DynValue DoStream(Stream stream, Table globalContext = null, string codeFriendlyName = null) { }

	public DynValue DoString(string code, Table globalContext = null, string codeFriendlyName = null) { }

	public void Dump(DynValue function, Stream stream) { }

	public bool get_DebuggerEnabled() { }

	[CompilerGenerated]
	public static ScriptOptions get_DefaultOptions() { }

	[CompilerGenerated]
	public static ScriptGlobalOptions get_GlobalOptions() { }

	public Table get_Globals() { }

	[CompilerGenerated]
	public ScriptOptions get_Options() { }

	[CompilerGenerated]
	public PerformanceStatistics get_PerformanceStats() { }

	[CompilerGenerated]
	public Table get_Registry() { }

	public int get_SourceCodeCount() { }

	public static string GetBanner(string subproduct = null) { }

	public SourceCode GetSourceCode(int sourceCodeID) { }

	public Table GetTypeMetatable(DataType type) { }

	public DynValue LoadFile(string filename, Table globalContext = null, string friendlyFilename = null) { }

	public DynValue LoadFunction(string code, Table globalTable = null, string funcFriendlyName = null) { }

	public DynValue LoadStream(Stream stream, Table globalTable = null, string codeFriendlyName = null) { }

	public DynValue LoadString(string code, Table globalTable = null, string codeFriendlyName = null) { }

	private DynValue MakeClosure(int address, Table envTable = null) { }

	private override Script MoonSharp.Interpreter.IScriptPrivateResource.get_OwnerScript() { }

	public DynValue RequireModule(string modname, Table globalContext = null) { }

	public static DynValue RunFile(string filename) { }

	public static DynValue RunString(string code) { }

	public void set_DebuggerEnabled(bool value) { }

	[CompilerGenerated]
	private static void set_DefaultOptions(ScriptOptions value) { }

	[CompilerGenerated]
	private static void set_GlobalOptions(ScriptGlobalOptions value) { }

	[CompilerGenerated]
	private void set_Options(ScriptOptions value) { }

	[CompilerGenerated]
	private void set_PerformanceStats(PerformanceStatistics value) { }

	[CompilerGenerated]
	private void set_Registry(Table value) { }

	public void SetTypeMetatable(DataType type, Table metatable) { }

	private void SignalByteCodeChange() { }

	private void SignalSourceCodeChange(SourceCode source) { }

	public static void WarmUp() { }

}
