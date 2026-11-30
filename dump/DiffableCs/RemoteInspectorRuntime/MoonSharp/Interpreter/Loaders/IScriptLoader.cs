namespace MoonSharp.Interpreter.Loaders;

internal interface IScriptLoader
{

	public object LoadFile(string file, Table globalContext) { }

	[Obsolete("This serves almost no purpose. Kept here just to preserve backward compatibility.")]
	public string ResolveFileName(string filename, Table globalContext) { }

	public string ResolveModuleName(string modname, Table globalContext) { }

}
