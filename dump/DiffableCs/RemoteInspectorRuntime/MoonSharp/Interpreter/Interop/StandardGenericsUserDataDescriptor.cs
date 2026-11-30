namespace MoonSharp.Interpreter.Interop;

internal class StandardGenericsUserDataDescriptor : IUserDataDescriptor, IGeneratorUserDataDescriptor
{
	[CompilerGenerated]
	private InteropAccessMode <AccessMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Type <Type>k__BackingField; //Field offset: 0x20

	public private InteropAccessMode AccessMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StandardGenericsUserDataDescriptor(Type type, InteropAccessMode accessMode) { }

	public override string AsString(object obj) { }

	public override IUserDataDescriptor Generate(Type type) { }

	[CompilerGenerated]
	public InteropAccessMode get_AccessMode() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override Type get_Type() { }

	public override DynValue Index(Script script, object obj, DynValue index, bool isDirectIndexing) { }

	public override bool IsTypeCompatible(Type type, object obj) { }

	public override DynValue MetaIndex(Script script, object obj, string metaname) { }

	[CompilerGenerated]
	private void set_AccessMode(InteropAccessMode value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_Type(Type value) { }

	public override bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isDirectIndexing) { }

}
