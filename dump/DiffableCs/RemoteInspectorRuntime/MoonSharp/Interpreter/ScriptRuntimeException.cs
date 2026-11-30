namespace MoonSharp.Interpreter;

internal class ScriptRuntimeException : InterpreterException
{

	public ScriptRuntimeException(Exception ex) { }

	public ScriptRuntimeException(ScriptRuntimeException ex) { }

	public ScriptRuntimeException(string message) { }

	public ScriptRuntimeException(string format, Object[] args) { }

	public static ScriptRuntimeException AccessInstanceMemberOnStatics(IMemberDescriptor desc) { }

	public static ScriptRuntimeException AccessInstanceMemberOnStatics(IUserDataDescriptor typeDescr, IMemberDescriptor desc) { }

	public static ScriptRuntimeException ArithmeticOnNonNumber(DynValue l, DynValue r = null) { }

	public static ScriptRuntimeException AttemptToCallNonFunc(DataType type, string debugText = null) { }

	public static ScriptRuntimeException BadArgument(int argNum, string funcName, string message) { }

	public static ScriptRuntimeException BadArgument(int argNum, string funcName, string expected, string got, bool allowNil) { }

	public static ScriptRuntimeException BadArgument(int argNum, string funcName, DataType expected, DataType got, bool allowNil) { }

	public static ScriptRuntimeException BadArgumentIndexOutOfRange(string funcName, int argNum) { }

	public static ScriptRuntimeException BadArgumentNoNegativeNumbers(int argNum, string funcName) { }

	public static ScriptRuntimeException BadArgumentNoValue(int argNum, string funcName, DataType expected) { }

	public static ScriptRuntimeException BadArgumentUserData(int argNum, string funcName, Type expected, object got, bool allowNil) { }

	public static ScriptRuntimeException BadArgumentValueExpected(int argNum, string funcName) { }

	public static ScriptRuntimeException CannotResumeNotSuspended(CoroutineState state) { }

	public static ScriptRuntimeException CannotYield() { }

	public static ScriptRuntimeException CannotYieldMain() { }

	public static ScriptRuntimeException CompareInvalidType(DynValue l, DynValue r) { }

	public static ScriptRuntimeException ConcatOnNonString(DynValue l, DynValue r) { }

	public static ScriptRuntimeException ConvertObjectFailed(object obj) { }

	public static ScriptRuntimeException ConvertObjectFailed(DataType t) { }

	public static ScriptRuntimeException ConvertObjectFailed(DataType t, Type t2) { }

	public static ScriptRuntimeException ConvertToNumberFailed(int stage) { }

	public static ScriptRuntimeException IndexType(DynValue obj) { }

	public static ScriptRuntimeException LenOnInvalidType(DynValue r) { }

	public static ScriptRuntimeException LoopInCall() { }

	public static ScriptRuntimeException LoopInIndex() { }

	public static ScriptRuntimeException LoopInNewIndex() { }

	public virtual void Rethrow() { }

	public static ScriptRuntimeException TableIndexIsNaN() { }

	public static ScriptRuntimeException TableIndexIsNil() { }

	public static ScriptRuntimeException UserDataArgumentTypeMismatch(DataType t, Type clrType) { }

	public static ScriptRuntimeException UserDataMissingField(string typename, string fieldname) { }

}
