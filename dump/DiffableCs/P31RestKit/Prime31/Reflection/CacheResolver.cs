namespace Prime31.Reflection;

public class CacheResolver
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public MethodInfo setMethodInfo; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <createSetHandler>b__0(object instance, object value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public FieldInfo fieldInfo; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal object <createGetHandler>b__0(object instance) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public FieldInfo fieldInfo; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal void <createSetHandler>b__0(object instance, object value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public MethodInfo getMethodInfo; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal object <createGetHandler>b__0(object instance) { }

	}

	private sealed class CtorDelegate : MulticastDelegate
	{

		public CtorDelegate(object object, IntPtr method) { }

		public override object Invoke() { }

	}

	internal sealed class MemberMap
	{
		public readonly MemberInfo MemberInfo; //Field offset: 0x10
		public readonly Type Type; //Field offset: 0x18
		public readonly GetHandler Getter; //Field offset: 0x20
		public readonly SetHandler Setter; //Field offset: 0x28

		public MemberMap(PropertyInfo propertyInfo) { }

		public MemberMap(FieldInfo fieldInfo) { }

	}

	private static readonly SafeDictionary<Type, CtorDelegate> constructorCache; //Field offset: 0x0
	private readonly MemberMapLoader _memberMapLoader; //Field offset: 0x10
	private readonly SafeDictionary<Type, SafeDictionary`2<String, MemberMap>> _memberMapsCache; //Field offset: 0x18

	private static CacheResolver() { }

	public CacheResolver(MemberMapLoader memberMapLoader) { }

	private static GetHandler createGetHandler(FieldInfo fieldInfo) { }

	private static GetHandler createGetHandler(PropertyInfo propertyInfo) { }

	private static SetHandler createSetHandler(FieldInfo fieldInfo) { }

	private static SetHandler createSetHandler(PropertyInfo propertyInfo) { }

	public SafeDictionary<String, MemberMap> loadMaps(Type type) { }

}
