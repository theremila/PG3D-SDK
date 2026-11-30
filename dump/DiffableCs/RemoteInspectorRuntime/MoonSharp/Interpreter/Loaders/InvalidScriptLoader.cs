namespace MoonSharp.Interpreter.Loaders;

internal class InvalidScriptLoader : IScriptLoader
{
	private string m_Error; //Field offset: 0x10

	internal InvalidScriptLoader(string frameworkname) { }

	public override object LoadFile(string file, Table globalContext) { }

	public override string ResolveFileName(string filename, Table globalContext) { }

	public override string ResolveModuleName(string modname, Table globalContext) { }

}
