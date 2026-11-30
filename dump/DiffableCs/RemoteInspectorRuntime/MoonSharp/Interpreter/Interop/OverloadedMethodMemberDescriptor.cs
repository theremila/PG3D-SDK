namespace MoonSharp.Interpreter.Interop;

internal class OverloadedMethodMemberDescriptor : IOptimizableDescriptor, IMemberDescriptor, IWireableDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IOverloadableMemberDescriptor, Boolean> <>9__37_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <get_IsStatic>b__37_0(IOverloadableMemberDescriptor o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public Script script; //Field offset: 0x10
		public object obj; //Field offset: 0x18
		public OverloadedMethodMemberDescriptor <>4__this; //Field offset: 0x20

		public <>c__DisplayClass33_0() { }

		internal DynValue <GetCallback>b__0(ScriptExecutionContext context, CallbackArguments args) { }

	}

	private class OverloadableMemberDescriptorComparer : IComparer<IOverloadableMemberDescriptor>
	{

		public OverloadableMemberDescriptorComparer() { }

		public override int Compare(IOverloadableMemberDescriptor x, IOverloadableMemberDescriptor y) { }

	}

	private class OverloadCacheItem
	{
		public bool HasObject; //Field offset: 0x10
		public IOverloadableMemberDescriptor Method; //Field offset: 0x18
		public List<DataType> ArgsDataType; //Field offset: 0x20
		public List<Type> ArgsUserDataType; //Field offset: 0x28
		public int HitIndexAtLastHit; //Field offset: 0x30

		public OverloadCacheItem() { }

	}

	private const int CACHE_SIZE; //Field offset: 0x0
	private List<IOverloadableMemberDescriptor> m_Overloads; //Field offset: 0x10
	private List<IOverloadableMemberDescriptor> m_ExtOverloads; //Field offset: 0x18
	private bool m_Unsorted; //Field offset: 0x20
	private OverloadCacheItem[] m_Cache; //Field offset: 0x28
	private int m_CacheHits; //Field offset: 0x30
	private int m_ExtensionMethodVersion; //Field offset: 0x34
	[CompilerGenerated]
	private bool <IgnoreExtensionMethods>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Type <DeclaringType>k__BackingField; //Field offset: 0x48

	public private Type DeclaringType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IgnoreExtensionMethods
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool IsStatic
	{
		 get { } //Length: 273
	}

	public override MemberDescriptorAccess MemberAccess
	{
		 get { } //Length: 6
	}

	public private override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int OverloadCount
	{
		 get { } //Length: 60
	}

	public OverloadedMethodMemberDescriptor(string name, Type declaringType) { }

	public OverloadedMethodMemberDescriptor(string name, Type declaringType, IOverloadableMemberDescriptor descriptor) { }

	public OverloadedMethodMemberDescriptor(string name, Type declaringType, IEnumerable<IOverloadableMemberDescriptor> descriptors) { }

	public void AddOverload(IOverloadableMemberDescriptor overload) { }

	private void Cache(bool hasObject, CallbackArguments args, IOverloadableMemberDescriptor bestOverload) { }

	private int CalcScoreForOverload(ScriptExecutionContext context, CallbackArguments args, IOverloadableMemberDescriptor method, bool isExtMethod) { }

	private static int CalcScoreForSingleArgument(ParameterDescriptor desc, Type parameterType, DynValue arg, bool isOptional) { }

	private bool CheckMatch(bool hasObject, CallbackArguments args, OverloadCacheItem overloadCacheItem) { }

	[CompilerGenerated]
	public Type get_DeclaringType() { }

	[CompilerGenerated]
	public bool get_IgnoreExtensionMethods() { }

	public override bool get_IsStatic() { }

	public override MemberDescriptorAccess get_MemberAccess() { }

	[CompilerGenerated]
	public override string get_Name() { }

	public int get_OverloadCount() { }

	public Func<ScriptExecutionContext, CallbackArguments, DynValue> GetCallback(Script script, object obj) { }

	public CallbackFunction GetCallbackFunction(Script script, object obj = null) { }

	public override DynValue GetValue(Script script, object obj) { }

	private override void MoonSharp.Interpreter.Interop.BasicDescriptors.IOptimizableDescriptor.Optimize() { }

	private DynValue PerformOverloadedCall(Script script, object obj, ScriptExecutionContext context, CallbackArguments args) { }

	public override void PrepareForWiring(Table t) { }

	[CompilerGenerated]
	private void set_DeclaringType(Type value) { }

	[CompilerGenerated]
	public void set_IgnoreExtensionMethods(bool value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	internal void SetExtensionMethodsSnapshot(int version, List<IOverloadableMemberDescriptor> extMethods) { }

	public override void SetValue(Script script, object obj, DynValue value) { }

}
