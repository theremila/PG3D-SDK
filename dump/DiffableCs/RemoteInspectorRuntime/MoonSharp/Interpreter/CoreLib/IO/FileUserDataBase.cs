namespace MoonSharp.Interpreter.CoreLib.IO;

internal abstract class FileUserDataBase : RefIdObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DynValue, DynValue> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal DynValue <lines>b__0_0(DynValue s) { }

	}


	protected FileUserDataBase() { }

	public DynValue close(ScriptExecutionContext executionContext, CallbackArguments args) { }

	protected abstract string Close() { }

	protected abstract bool Eof() { }

	public abstract bool flush() { }

	private bool IsNumericChar(char c, string numAsFar) { }

	protected private abstract bool isopen() { }

	public DynValue lines(ScriptExecutionContext executionContext, CallbackArguments args) { }

	protected abstract char Peek() { }

	public DynValue read(ScriptExecutionContext executionContext, CallbackArguments args) { }

	protected abstract string ReadBuffer(int p) { }

	protected abstract string ReadLine() { }

	private Nullable<Double> ReadNumber() { }

	protected abstract string ReadToEnd() { }

	public abstract long seek(string whence, long offset) { }

	public abstract bool setvbuf(string mode) { }

	public virtual string ToString() { }

	public DynValue write(ScriptExecutionContext executionContext, CallbackArguments args) { }

	protected abstract void Write(string value) { }

}
