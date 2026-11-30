namespace MoonSharp.Interpreter.Interop.UserDataRegistries;

internal static class TypeDescriptorRegistry
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Type, <>f__AnonymousType0`2<Type, Attribute[]>> <>9__4_0; //Field offset: 0x8
		public static Func<<>f__AnonymousType0`2<Type, Attribute[]>, Boolean> <>9__4_1; //Field offset: 0x10
		public static Func<<>f__AnonymousType0`2<Type, Attribute[]>, <>f__AnonymousType1`2<Attribute[], Type>> <>9__4_2; //Field offset: 0x18
		public static Func<Type, <>f__AnonymousType0`2<Type, Attribute[]>> <>9__4_3; //Field offset: 0x20
		public static Func<<>f__AnonymousType0`2<Type, Attribute[]>, Boolean> <>9__4_4; //Field offset: 0x28
		public static Func<<>f__AnonymousType0`2<Type, Attribute[]>, <>f__AnonymousType1`2<Attribute[], Type>> <>9__4_5; //Field offset: 0x30
		public static Func<Type, Boolean> <>9__11_0; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal <>f__AnonymousType0<Type, Attribute[]> <RegisterAssembly>b__4_0(Type t) { }

		internal bool <RegisterAssembly>b__4_1(<>f__AnonymousType0<Type, Attribute[]> <>h__TransparentIdentifier0) { }

		internal <>f__AnonymousType1<Attribute[], Type> <RegisterAssembly>b__4_2(<>f__AnonymousType0<Type, Attribute[]> <>h__TransparentIdentifier0) { }

		internal <>f__AnonymousType0<Type, Attribute[]> <RegisterAssembly>b__4_3(Type t) { }

		internal bool <RegisterAssembly>b__4_4(<>f__AnonymousType0<Type, Attribute[]> <>h__TransparentIdentifier0) { }

		internal <>f__AnonymousType1<Attribute[], Type> <RegisterAssembly>b__4_5(<>f__AnonymousType0<Type, Attribute[]> <>h__TransparentIdentifier0) { }

		internal bool <RegisterType_Impl>b__11_0(Type ii) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public StandardUserDataDescriptor udd; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal void <RegisterType_Impl>b__1(object o) { }

	}

	private static object s_Lock; //Field offset: 0x0
	private static Dictionary<Type, IUserDataDescriptor> s_TypeRegistry; //Field offset: 0x8
	private static Dictionary<Type, IUserDataDescriptor> s_TypeRegistryHistory; //Field offset: 0x10
	private static InteropAccessMode s_DefaultAccessMode; //Field offset: 0x18
	[CompilerGenerated]
	private static IRegistrationPolicy <RegistrationPolicy>k__BackingField; //Field offset: 0x20

	internal static InteropAccessMode DefaultAccessMode
	{
		internal get { } //Length: 78
		internal set { } //Length: 160
	}

	public static IEnumerable<KeyValuePair`2<Type, IUserDataDescriptor>> RegisteredTypes
	{
		 get { } //Length: 239
	}

	public static IEnumerable<KeyValuePair`2<Type, IUserDataDescriptor>> RegisteredTypesHistory
	{
		 get { } //Length: 239
	}

	internal static IRegistrationPolicy RegistrationPolicy
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		internal set { } //Length: 110
	}

	private static TypeDescriptorRegistry() { }

	private static bool FrameworkIsAssignableFrom(Type type) { }

	internal static InteropAccessMode get_DefaultAccessMode() { }

	public static IEnumerable<KeyValuePair`2<Type, IUserDataDescriptor>> get_RegisteredTypes() { }

	public static IEnumerable<KeyValuePair`2<Type, IUserDataDescriptor>> get_RegisteredTypesHistory() { }

	[CompilerGenerated]
	internal static IRegistrationPolicy get_RegistrationPolicy() { }

	internal static IUserDataDescriptor GetDescriptorForType(Type type, bool searchInterfaces) { }

	public static bool IsTypeBlacklisted(Type t) { }

	internal static bool IsTypeRegistered(Type type) { }

	private static IUserDataDescriptor PerformRegistration(Type type, IUserDataDescriptor newDescriptor, IUserDataDescriptor oldDescriptor) { }

	internal static void RegisterAssembly(Assembly asm = null, bool includeExtensionTypes = false) { }

	internal static IUserDataDescriptor RegisterProxyType_Impl(IProxyFactory proxyFactory, InteropAccessMode accessMode, string friendlyName) { }

	internal static IUserDataDescriptor RegisterType_Impl(Type type, InteropAccessMode accessMode, string friendlyName, IUserDataDescriptor descriptor) { }

	internal static InteropAccessMode ResolveDefaultAccessModeForType(InteropAccessMode accessMode, Type type) { }

	internal static void set_DefaultAccessMode(InteropAccessMode value) { }

	[CompilerGenerated]
	internal static void set_RegistrationPolicy(IRegistrationPolicy value) { }

	internal static void UnregisterType(Type t) { }

}
