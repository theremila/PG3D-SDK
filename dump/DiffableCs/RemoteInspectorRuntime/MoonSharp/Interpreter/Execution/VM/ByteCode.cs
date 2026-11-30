namespace MoonSharp.Interpreter.Execution.VM;

internal class ByteCode : RefIdObject
{
	private class SourceCodeStackGuard : IDisposable
	{
		private ByteCode m_Bc; //Field offset: 0x10

		public SourceCodeStackGuard(SourceRef sref, ByteCode bc) { }

		public override void Dispose() { }

	}

	public List<Instruction> Code; //Field offset: 0x18
	[CompilerGenerated]
	private Script <Script>k__BackingField; //Field offset: 0x20
	private List<SourceRef> m_SourceRefStack; //Field offset: 0x28
	private SourceRef m_CurrentSourceRef; //Field offset: 0x30
	internal LoopTracker LoopTracker; //Field offset: 0x38

	public private Script Script
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ByteCode(Script script) { }

	private Instruction AppendInstruction(Instruction c) { }

	public void Dump(string file) { }

	public Instruction Emit_Args(SymbolRef[] symbols) { }

	public Instruction Emit_BeginFn(RuntimeScopeFrame stackFrame) { }

	public void Emit_Call(int argCount, string debugName) { }

	public Instruction Emit_Clean(RuntimeScopeBlock runtimeScopeBlock) { }

	public Instruction Emit_Closure(SymbolRef[] symbols, int jmpnum) { }

	public Instruction Emit_Copy(int numval) { }

	[Conditional("EMIT_DEBUG_OPS")]
	public void Emit_Debug(string str) { }

	public Instruction Emit_Enter(RuntimeScopeBlock runtimeScopeBlock) { }

	public Instruction Emit_Exit(RuntimeScopeBlock runtimeScopeBlock) { }

	public Instruction Emit_ExpTuple(int stackOffset) { }

	public Instruction Emit_Incr(int i) { }

	public Instruction Emit_Index(DynValue index = null, bool isNameIndex = false, bool isExpList = false) { }

	public Instruction Emit_IndexSet(int stackofs, int tupleidx, DynValue index = null, bool isNameIndex = false, bool isExpList = false) { }

	public Instruction Emit_Invalid(string type) { }

	public Instruction Emit_IterPrep() { }

	public Instruction Emit_IterUpd() { }

	public Instruction Emit_Jump(OpCode jumpOpCode, int idx, int optPar = 0) { }

	public Instruction Emit_Leave(RuntimeScopeBlock runtimeScopeBlock) { }

	public Instruction Emit_Literal(DynValue value) { }

	public int Emit_Load(SymbolRef sym) { }

	public Instruction Emit_Meta(string funcName, OpCodeMetadataType metaType, DynValue value = null) { }

	public Instruction Emit_MkTuple(int cnt) { }

	public Instruction Emit_NewTable(bool shared) { }

	public Instruction Emit_Nop(string comment) { }

	public Instruction Emit_Operator(OpCode opcode) { }

	public Instruction Emit_Pop(int num = 1) { }

	public Instruction Emit_Ret(int retvals) { }

	public Instruction Emit_Scalar() { }

	public int Emit_Store(SymbolRef sym, int stackofs, int tupleidx) { }

	public Instruction Emit_Swap(int p1, int p2) { }

	public Instruction Emit_TblInitI(bool lastpos) { }

	public Instruction Emit_TblInitN() { }

	public void Emit_ThisCall(int argCount, string debugName) { }

	public Instruction Emit_ToNum(int stage = 0) { }

	public IDisposable EnterSource(SourceRef sref) { }

	[CompilerGenerated]
	public Script get_Script() { }

	public int GetJumpPointForLastInstruction() { }

	public int GetJumpPointForNextInstruction() { }

	public Instruction GetLastInstruction() { }

	public void PopSourceRef() { }

	public void PushSourceRef(SourceRef sref) { }

	[CompilerGenerated]
	private void set_Script(Script value) { }

}
