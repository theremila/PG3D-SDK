namespace MoonSharp.Interpreter.Interop.BasicDescriptors;

internal sealed class ParameterDescriptor : IWireableDescriptor
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <Type>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <HasDefaultValue>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private object <DefaultValue>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsOut>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsRef>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private bool <IsVarArgs>k__BackingField; //Field offset: 0x32
	private Type m_OriginalType; //Field offset: 0x38

	public private object DefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool HasBeenRestricted
	{
		 get { } //Length: 9
	}

	public private bool HasDefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsOut
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsRef
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsVarArgs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Type OriginalType
	{
		 get { } //Length: 14
	}

	public private Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ParameterDescriptor(ParameterInfo pi) { }

	public ParameterDescriptor(string name, Type type, bool hasDefaultValue, object defaultValue, bool isOut, bool isRef, bool isVarArgs, Type typeRestriction) { }

	public ParameterDescriptor(string name, Type type, bool hasDefaultValue = false, object defaultValue = null, bool isOut = false, bool isRef = false, bool isVarArgs = false) { }

	[CompilerGenerated]
	public object get_DefaultValue() { }

	public bool get_HasBeenRestricted() { }

	[CompilerGenerated]
	public bool get_HasDefaultValue() { }

	[CompilerGenerated]
	public bool get_IsOut() { }

	[CompilerGenerated]
	public bool get_IsRef() { }

	[CompilerGenerated]
	public bool get_IsVarArgs() { }

	[CompilerGenerated]
	public string get_Name() { }

	public Type get_OriginalType() { }

	[CompilerGenerated]
	public Type get_Type() { }

	public override void PrepareForWiring(Table table) { }

	public void RestrictType(Type type) { }

	[CompilerGenerated]
	private void set_DefaultValue(object value) { }

	[CompilerGenerated]
	private void set_HasDefaultValue(bool value) { }

	[CompilerGenerated]
	private void set_IsOut(bool value) { }

	[CompilerGenerated]
	private void set_IsRef(bool value) { }

	[CompilerGenerated]
	private void set_IsVarArgs(bool value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_Type(Type value) { }

	public virtual string ToString() { }

}
