namespace MoonSharp.Interpreter.Interop;

internal class CompositeUserDataDescriptor : IUserDataDescriptor
{
	private List<IUserDataDescriptor> m_Descriptors; //Field offset: 0x10
	private Type m_Type; //Field offset: 0x18

	public IList<IUserDataDescriptor> Descriptors
	{
		 get { } //Length: 5
	}

	public override string Name
	{
		 get { } //Length: 93
	}

	public override Type Type
	{
		 get { } //Length: 5
	}

	public CompositeUserDataDescriptor(List<IUserDataDescriptor> descriptors, Type type) { }

	public override string AsString(object obj) { }

	public IList<IUserDataDescriptor> get_Descriptors() { }

	public override string get_Name() { }

	public override Type get_Type() { }

	public override DynValue Index(Script script, object obj, DynValue index, bool isNameIndex) { }

	public override bool IsTypeCompatible(Type type, object obj) { }

	public override DynValue MetaIndex(Script script, object obj, string metaname) { }

	public override bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isNameIndex) { }

}
