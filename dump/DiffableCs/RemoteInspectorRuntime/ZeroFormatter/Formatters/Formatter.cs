namespace ZeroFormatter.Formatters;

internal static class Formatter
{
	private static List<Func`2<Type, Object>> formatterResolver; //Field offset: 0x0
	private static List<Action`2<Type, DynamicUnionResolver>> unionResolver; //Field offset: 0x8

	private static Formatter() { }

	public static void AppendDynamicUnionResolver(Action<Type, DynamicUnionResolver> unionResolver) { }

	public static void AppendFormatterResolver(Func<Type, Object> formatterResolver) { }

	internal static object GetBuiltinFormatter(Type t, TTypeResolver resolver) { }

	public static void RegisterArray() { }

	public static void RegisterCollection() { }

	public static void RegisterDictionary() { }

	public static void RegisterEnumerable() { }

	public static void RegisterInterfaceCollection() { }

	public static void RegisterKeyTuple() { }

	public static void RegisterKeyTuple() { }

	public static void RegisterKeyTuple() { }

	public static void RegisterKeyTuple() { }

	public static void RegisterKeyTuple() { }

	public static void RegisterKeyTuple() { }

	public static void RegisterKeyTuple() { }

	public static void RegisterKeyTuple() { }

	public static void RegisterKeyValuePair() { }

	public static void RegisterLazyDictionary() { }

	public static void RegisterLazyLookup() { }

	public static void RegisterList() { }

	public static void RegisterLookup() { }

	public static void RegisterReadOnlyCollection() { }

	internal static object ResolveFormatter(Type t) { }

}
