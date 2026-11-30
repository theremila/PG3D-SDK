namespace MoonSharp.Interpreter;

internal class ScriptExecutionContext : IScriptPrivateResource
{
	private Processor m_Processor; //Field offset: 0x10
	private CallbackFunction m_Callback; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsDynamicExecution>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private SourceRef <CallingLocation>k__BackingField; //Field offset: 0x28

	public object AdditionalData
	{
		 get { } //Length: 19
		 set { } //Length: 114
	}

	public private SourceRef CallingLocation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Table CurrentGlobalEnv
	{
		 get { } //Length: 269
	}

	public private bool IsDynamicExecution
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override Script OwnerScript
	{
		 get { } //Length: 27
	}

	internal ScriptExecutionContext(Processor p, CallbackFunction callBackFunction, SourceRef sourceRef, bool isDynamic = false) { }

	public DynValue Call(DynValue func, DynValue[] args) { }

	public DynValue EmulateClassicCall(CallbackArguments args, string functionName, Func<LuaState, Int32> callback) { }

	public DynValue EvaluateSymbol(SymbolRef symref) { }

	public DynValue EvaluateSymbolByName(string symbol) { }

	public SymbolRef FindSymbolByName(string symbol) { }

	public object get_AdditionalData() { }

	[CompilerGenerated]
	public SourceRef get_CallingLocation() { }

	public Table get_CurrentGlobalEnv() { }

	[CompilerGenerated]
	public bool get_IsDynamicExecution() { }

	public override Script get_OwnerScript() { }

	public DynValue GetBinaryMetamethod(DynValue op1, DynValue op2, string eventName) { }

	public Coroutine GetCallingCoroutine() { }

	public DynValue GetMetamethod(DynValue value, string metamethod) { }

	public DynValue GetMetamethodTailCall(DynValue value, string metamethod, DynValue[] args) { }

	public Table GetMetatable(DynValue value) { }

	public Script GetScript() { }

	public void PerformMessageDecorationBeforeUnwind(DynValue messageHandler, ScriptRuntimeException exception) { }

	public void set_AdditionalData(object value) { }

	[CompilerGenerated]
	private void set_CallingLocation(SourceRef value) { }

	[CompilerGenerated]
	private void set_IsDynamicExecution(bool value) { }

}
