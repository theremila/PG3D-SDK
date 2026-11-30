namespace MoonSharp.Interpreter.Execution.VM;

internal sealed class Processor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Processor, WatchItem> <>9__48_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal WatchItem <Debugger_RefreshThreads>b__48_0(Processor c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public ScriptExecutionContext context; //Field offset: 0x10
		public Processor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass50_0() { }

		internal WatchItem <Debugger_RefreshWatches>b__0(DynamicExpression w) { }

	}

	private class DebugContext
	{
		public bool DebuggerEnabled; //Field offset: 0x10
		public IDebugger DebuggerAttached; //Field offset: 0x18
		public ActionType DebuggerCurrentAction; //Field offset: 0x20
		public int DebuggerCurrentActionTarget; //Field offset: 0x24
		public SourceRef LastHlRef; //Field offset: 0x28
		public int ExStackDepthAtStep; //Field offset: 0x30
		public List<SourceRef> BreakPoints; //Field offset: 0x38
		public bool LineBasedBreakPoints; //Field offset: 0x40

		public DebugContext() { }

	}

	private const ulong DUMP_CHUNK_MAGIC; //Field offset: 0x0
	private const int DUMP_CHUNK_VERSION; //Field offset: 0x0
	private const int YIELD_SPECIAL_TRAP; //Field offset: 0x0
	[CompilerGenerated]
	private Coroutine <AssociatedCoroutine>k__BackingField; //Field offset: 0x10
	private ByteCode m_RootChunk; //Field offset: 0x18
	private FastStack<DynValue> m_ValueStack; //Field offset: 0x20
	private FastStack<CallStackItem> m_ExecutionStack; //Field offset: 0x28
	private List<Processor> m_CoroutinesStack; //Field offset: 0x30
	private Table m_GlobalTable; //Field offset: 0x38
	private Script m_Script; //Field offset: 0x40
	private Processor m_Parent; //Field offset: 0x48
	private CoroutineState m_State; //Field offset: 0x50
	private bool m_CanYield; //Field offset: 0x54
	private int m_SavedInstructionPtr; //Field offset: 0x58
	private DebugContext m_Debug; //Field offset: 0x60
	private int m_OwningThreadID; //Field offset: 0x68
	private int m_ExecutionNesting; //Field offset: 0x6C
	internal long AutoYieldCounter; //Field offset: 0x70

	public Coroutine AssociatedCoroutine
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal bool DebuggerEnabled
	{
		internal get { } //Length: 27
		internal set { } //Length: 26
	}

	public CoroutineState State
	{
		 get { } //Length: 4
	}

	private Processor(Processor parentProcessor) { }

	public Processor(Script script, Table globalContext, ByteCode byteCode) { }

	[CompilerGenerated]
	private DynValue <ExecClosure>b__68_0(SymbolRef s) { }

	private void AddSymbolToMap(Dictionary<SymbolRef, Int32> symbolMap, SymbolRef s) { }

	public void AssignGenericSymbol(SymbolRef symref, DynValue value) { }

	private void AssignLocal(SymbolRef symref, DynValue value) { }

	internal void AttachDebugger(IDebugger debugger) { }

	public DynValue Call(DynValue function, DynValue[] args) { }

	private void ClearBlockData(Instruction I) { }

	public DynValue Coroutine_Create(Closure closure) { }

	public DynValue Coroutine_Resume(DynValue[] args) { }

	private IList<DynValue> CreateArgsListForFunctionCall(int numargs, int offsFromTop) { }

	internal List<WatchItem> Debugger_GetCallStack(SourceRef startingRef) { }

	private List<WatchItem> Debugger_RefreshLocals(ScriptExecutionContext context) { }

	private List<WatchItem> Debugger_RefreshThreads(ScriptExecutionContext context) { }

	private List<WatchItem> Debugger_RefreshVStack() { }

	private WatchItem Debugger_RefreshWatch(ScriptExecutionContext context, DynamicExpression dynExpr) { }

	private List<WatchItem> Debugger_RefreshWatches(ScriptExecutionContext context, List<DynamicExpression> watchList) { }

	internal int Dump(Stream stream, int baseAddress, bool hasUpvalues) { }

	private void EnterProcessor() { }

	private int ExecAdd(Instruction i, int instructionPtr) { }

	private void ExecArgs(Instruction I) { }

	private void ExecBeginFn(Instruction i) { }

	private void ExecClosure(Instruction i) { }

	private void ExecCNot(Instruction i) { }

	private int ExecConcat(Instruction i, int instructionPtr) { }

	private int ExecDiv(Instruction i, int instructionPtr) { }

	private int ExecEq(Instruction i, int instructionPtr) { }

	private void ExecExpTuple(Instruction i) { }

	private void ExecIncr(Instruction i) { }

	private int ExecIndex(Instruction i, int instructionPtr) { }

	private int ExecIndexSet(Instruction i, int instructionPtr) { }

	private void ExecIterPrep(Instruction i) { }

	private void ExecIterUpd(Instruction i) { }

	private int ExecJFor(Instruction i, int instructionPtr) { }

	private int ExecLen(Instruction i, int instructionPtr) { }

	private int ExecLess(Instruction i, int instructionPtr) { }

	private int ExecLessEq(Instruction i, int instructionPtr) { }

	private void ExecMkTuple(Instruction i) { }

	private int ExecMod(Instruction i, int instructionPtr) { }

	private int ExecMul(Instruction i, int instructionPtr) { }

	private int ExecNeg(Instruction i, int instructionPtr) { }

	private void ExecNot(Instruction i) { }

	private int ExecPower(Instruction i, int instructionPtr) { }

	private int ExecRet(Instruction i) { }

	private int ExecShortCircuitingOperator(Instruction i, int instructionPtr) { }

	private void ExecStoreLcl(Instruction i) { }

	private void ExecStoreUpv(Instruction i) { }

	private int ExecSub(Instruction i, int instructionPtr) { }

	private void ExecSwap(Instruction i) { }

	private void ExecTblInitI(Instruction i) { }

	private void ExecTblInitN(Instruction i) { }

	private void ExecToNum(Instruction i) { }

	private void FillDebugData(InterpreterException ex, int ip) { }

	internal Instruction FindMeta(ref int baseAddress) { }

	public SymbolRef FindSymbolByName(string name) { }

	[CompilerGenerated]
	public Coroutine get_AssociatedCoroutine() { }

	internal bool get_DebuggerEnabled() { }

	public CoroutineState get_State() { }

	internal DynValue GetBinaryMetamethod(DynValue op1, DynValue op2, string eventName) { }

	internal SourceRef GetCoroutineSuspendedLocation() { }

	private SourceRef GetCurrentSourceRef(int instructionPtr) { }

	public DynValue GetGenericSymbol(SymbolRef symref) { }

	private DynValue GetGlobalSymbol(DynValue dynValue, string name) { }

	internal DynValue GetMetamethod(DynValue value, string metamethod) { }

	internal DynValue GetMetamethodRaw(DynValue value, string metamethod) { }

	internal Table GetMetatable(DynValue value) { }

	internal Script GetScript() { }

	private DynValue GetStoreValue(Instruction i) { }

	private int GetThreadId() { }

	private CallStackItem GetTopNonClrFunction() { }

	private DynValue GetUpvalueSymbol(SymbolRef s) { }

	private DynValue[] Internal_AdjustTuple(IList<DynValue> values) { }

	private int Internal_CheckForTailRequests(Instruction i, int instructionPtr) { }

	private int Internal_ExecCall(int argsCount, int instructionPtr, CallbackFunction handler = null, CallbackFunction continuation = null, bool thisCall = false, string debugText = null, DynValue unwindHandler = null) { }

	private int Internal_InvokeBinaryMetaMethod(DynValue l, DynValue r, string eventName, int instructionPtr, DynValue extraPush = null) { }

	private int Internal_InvokeUnaryMetaMethod(DynValue op1, string eventName, int instructionPtr) { }

	internal static bool IsDumpStream(Stream stream) { }

	private int JumpBool(Instruction i, bool expectedValueForJump, int instructionPtr) { }

	private void LeaveProcessor() { }

	private void ListenDebugger(Instruction instr, int instructionPtr) { }

	internal string PerformMessageDecorationBeforeUnwind(DynValue messageHandler, string decoratedMessage, SourceRef sourceRef) { }

	private int PerformTCO(int instructionPtr, int argsCount) { }

	private int PopExecStackAndCheckVStack(int vstackguard) { }

	private CallStackItem PopToBasePointer() { }

	private DynValue Processing_Loop(int instructionPtr) { }

	private int PushClrToScriptStackFrame(CallStackItemFlags flags, DynValue function, DynValue[] args) { }

	private void RefreshDebugger(bool hard, int instructionPtr) { }

	private void ResetBreakPoints(DebuggerAction action) { }

	internal HashSet<Int32> ResetBreakPoints(SourceCode src, HashSet<Int32> lines) { }

	[CompilerGenerated]
	public void set_AssociatedCoroutine(Coroutine value) { }

	internal void set_DebuggerEnabled(bool value) { }

	private void SetGlobalSymbol(DynValue dynValue, string name, DynValue value) { }

	private DynValue[] StackTopToArray(int items, bool pop) { }

	private DynValue[] StackTopToArrayReverse(int items, bool pop) { }

	private bool ToggleBreakPoint(DebuggerAction action, Nullable<Boolean> state) { }

	internal int Undump(Stream stream, int sourceID, Table envTable, out bool hasUpvalues) { }

}
