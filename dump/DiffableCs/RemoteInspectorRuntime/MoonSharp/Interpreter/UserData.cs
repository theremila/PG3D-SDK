namespace MoonSharp.Interpreter;

internal class UserData : RefIdObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<Type, IUserDataDescriptor>, Type> <>9__44_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Type <GetRegisteredTypes>b__44_0(KeyValuePair<Type, IUserDataDescriptor> p) { }

	}

	[CompilerGenerated]
	private DynValue <UserValue>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private object <Object>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private IUserDataDescriptor <Descriptor>k__BackingField; //Field offset: 0x28

	public static InteropAccessMode DefaultAccessMode
	{
		 get { } //Length: 137
		 set { } //Length: 71
	}

	public private IUserDataDescriptor Descriptor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private object Object
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public static IRegistrationPolicy RegistrationPolicy
	{
		 get { } //Length: 138
		 set { } //Length: 156
	}

	public DynValue UserValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static UserData() { }

	private UserData() { }

	public static DynValue Create(object o) { }

	public static DynValue Create(object o, IUserDataDescriptor descr) { }

	public static DynValue CreateStatic(IUserDataDescriptor descr) { }

	public static DynValue CreateStatic(Type t) { }

	public static DynValue CreateStatic() { }

	public static InteropAccessMode get_DefaultAccessMode() { }

	[CompilerGenerated]
	public IUserDataDescriptor get_Descriptor() { }

	[CompilerGenerated]
	public object get_Object() { }

	public static IRegistrationPolicy get_RegistrationPolicy() { }

	[CompilerGenerated]
	public DynValue get_UserValue() { }

	public static Table GetDescriptionOfRegisteredTypes(bool useHistoricalData = false) { }

	public static IUserDataDescriptor GetDescriptorForObject(object o) { }

	public static IUserDataDescriptor GetDescriptorForType(bool searchInterfaces) { }

	public static IUserDataDescriptor GetDescriptorForType(Type type, bool searchInterfaces) { }

	public static List<IOverloadableMemberDescriptor> GetExtensionMethodsByNameAndType(string name, Type extendedType) { }

	public static int GetExtensionMethodsChangeVersion() { }

	public static IEnumerable<Type> GetRegisteredTypes(bool useHistoricalData = false) { }

	public static bool IsTypeRegistered(Type t) { }

	public static bool IsTypeRegistered() { }

	public static void RegisterAssembly(Assembly asm = null, bool includeExtensionTypes = false) { }

	public static void RegisterExtensionType(Type type, InteropAccessMode mode = 7) { }

	public static IUserDataDescriptor RegisterProxyType(IProxyFactory proxyFactory, InteropAccessMode accessMode = 7, string friendlyName = null) { }

	public static IUserDataDescriptor RegisterProxyType(Func<TTarget, TProxy> wrapDelegate, InteropAccessMode accessMode = 7, string friendlyName = null) { }

	public static IUserDataDescriptor RegisterType(IUserDataDescriptor customDescriptor) { }

	public static IUserDataDescriptor RegisterType(Type type, IUserDataDescriptor customDescriptor) { }

	public static IUserDataDescriptor RegisterType(IUserDataDescriptor customDescriptor) { }

	public static IUserDataDescriptor RegisterType(Type type, InteropAccessMode accessMode = 7, string friendlyName = null) { }

	public static IUserDataDescriptor RegisterType(InteropAccessMode accessMode = 7, string friendlyName = null) { }

	public static void set_DefaultAccessMode(InteropAccessMode value) { }

	[CompilerGenerated]
	private void set_Descriptor(IUserDataDescriptor value) { }

	[CompilerGenerated]
	private void set_Object(object value) { }

	public static void set_RegistrationPolicy(IRegistrationPolicy value) { }

	[CompilerGenerated]
	public void set_UserValue(DynValue value) { }

	public static void UnregisterType(Type t) { }

	public static void UnregisterType() { }

}
