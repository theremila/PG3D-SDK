namespace MoonSharp.Interpreter.Interop;

internal class PropertyMemberDescriptor : IMemberDescriptor, IOptimizableDescriptor, IWireableDescriptor
{
	[CompilerGenerated]
	private PropertyInfo <PropertyInfo>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private InteropAccessMode <AccessMode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsStatic>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	private MethodInfo m_Getter; //Field offset: 0x28
	private MethodInfo m_Setter; //Field offset: 0x30
	private Func<Object, Object> m_OptimizedGetter; //Field offset: 0x38
	private Action<Object, Object> m_OptimizedSetter; //Field offset: 0x40

	public private InteropAccessMode AccessMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool CanRead
	{
		 get { } //Length: 9
	}

	public bool CanWrite
	{
		 get { } //Length: 9
	}

	public private override bool IsStatic
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override MemberDescriptorAccess MemberAccess
	{
		 get { } //Length: 28
	}

	public private override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PropertyInfo PropertyInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PropertyMemberDescriptor(PropertyInfo pi, InteropAccessMode accessMode, MethodInfo getter, MethodInfo setter) { }

	public PropertyMemberDescriptor(PropertyInfo pi, InteropAccessMode accessMode) { }

	[CompilerGenerated]
	public InteropAccessMode get_AccessMode() { }

	public bool get_CanRead() { }

	public bool get_CanWrite() { }

	[CompilerGenerated]
	public override bool get_IsStatic() { }

	public override MemberDescriptorAccess get_MemberAccess() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public PropertyInfo get_PropertyInfo() { }

	public override DynValue GetValue(Script script, object obj) { }

	private override void MoonSharp.Interpreter.Interop.BasicDescriptors.IOptimizableDescriptor.Optimize() { }

	internal void OptimizeGetter() { }

	internal void OptimizeSetter() { }

	public override void PrepareForWiring(Table t) { }

	[CompilerGenerated]
	private void set_AccessMode(InteropAccessMode value) { }

	[CompilerGenerated]
	private void set_IsStatic(bool value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_PropertyInfo(PropertyInfo value) { }

	public override void SetValue(Script script, object obj, DynValue v) { }

	private static PropertyMemberDescriptor TryCreate(PropertyInfo pi, InteropAccessMode accessMode, MethodInfo getter, MethodInfo setter) { }

	public static PropertyMemberDescriptor TryCreateIfVisible(PropertyInfo pi, InteropAccessMode accessMode) { }

}
