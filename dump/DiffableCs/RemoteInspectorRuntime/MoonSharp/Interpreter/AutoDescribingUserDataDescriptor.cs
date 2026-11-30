namespace MoonSharp.Interpreter;

internal class AutoDescribingUserDataDescriptor : IUserDataDescriptor
{
	private string m_FriendlyName; //Field offset: 0x10
	private Type m_Type; //Field offset: 0x18

	public override string Name
	{
		 get { } //Length: 5
	}

	public override Type Type
	{
		 get { } //Length: 5
	}

	public AutoDescribingUserDataDescriptor(Type type, string friendlyName) { }

	public override string AsString(object obj) { }

	public override string get_Name() { }

	public override Type get_Type() { }

	public override DynValue Index(Script script, object obj, DynValue index, bool isDirectIndexing) { }

	public override bool IsTypeCompatible(Type type, object obj) { }

	public override DynValue MetaIndex(Script script, object obj, string metaname) { }

	public override bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isDirectIndexing) { }

}
