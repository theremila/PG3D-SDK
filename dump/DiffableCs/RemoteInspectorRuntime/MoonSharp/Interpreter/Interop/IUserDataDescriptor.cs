namespace MoonSharp.Interpreter.Interop;

internal interface IUserDataDescriptor
{

	public string Name
	{
		 get { } //Length: 0
	}

	public Type Type
	{
		 get { } //Length: 0
	}

	public string AsString(object obj) { }

	public string get_Name() { }

	public Type get_Type() { }

	public DynValue Index(Script script, object obj, DynValue index, bool isDirectIndexing) { }

	public bool IsTypeCompatible(Type type, object obj) { }

	public DynValue MetaIndex(Script script, object obj, string metaname) { }

	public bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isDirectIndexing) { }

}
