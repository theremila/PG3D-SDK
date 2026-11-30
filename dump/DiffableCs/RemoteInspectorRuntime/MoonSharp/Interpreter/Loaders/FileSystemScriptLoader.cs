namespace MoonSharp.Interpreter.Loaders;

internal class FileSystemScriptLoader : ScriptLoaderBase
{

	public FileSystemScriptLoader() { }

	public virtual object LoadFile(string file, Table globalContext) { }

	public virtual bool ScriptFileExists(string name) { }

}
