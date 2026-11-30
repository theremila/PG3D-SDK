namespace MoonSharp.Interpreter.REPL;

internal class ReplInterpreterScriptLoader : FileSystemScriptLoader
{

	public ReplInterpreterScriptLoader() { }

	public virtual string ResolveModuleName(string modname, Table globalContext) { }

}
