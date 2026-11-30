namespace MoonSharp.Interpreter.Interop;

internal interface IUserDataType
{

	public DynValue Index(Script script, DynValue index, bool isDirectIndexing) { }

	public DynValue MetaIndex(Script script, string metaname) { }

	public bool SetIndex(Script script, DynValue index, DynValue value, bool isDirectIndexing) { }

}
