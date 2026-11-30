namespace MoonSharp.Interpreter.Interop.Converters;

internal static class TableConversions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DynValue, Object> <>9__3_0; //Field offset: 0x8
		public static Func<DynValue, Object> <>9__3_1; //Field offset: 0x10
		public static Func<DynValue, DynValue> <>9__3_2; //Field offset: 0x18
		public static Func<DynValue, DynValue> <>9__3_3; //Field offset: 0x20
		public static Func<DynValue, Object> <>9__3_4; //Field offset: 0x28
		public static Func<DynValue, DynValue> <>9__3_5; //Field offset: 0x30
		public static Func<DynValue, Object> <>9__3_6; //Field offset: 0x38
		public static Func<DynValue, DynValue> <>9__3_7; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal object <ConvertTableToType>b__3_0(DynValue v) { }

		internal object <ConvertTableToType>b__3_1(DynValue v) { }

		internal DynValue <ConvertTableToType>b__3_2(DynValue v) { }

		internal DynValue <ConvertTableToType>b__3_3(DynValue v) { }

		internal object <ConvertTableToType>b__3_4(DynValue v) { }

		internal DynValue <ConvertTableToType>b__3_5(DynValue v) { }

		internal object <ConvertTableToType>b__3_6(DynValue v) { }

		internal DynValue <ConvertTableToType>b__3_7(DynValue v) { }

	}


	internal static bool CanConvertTableToType(Table table, Type t) { }

	internal static Table ConvertIDictionaryToTable(Script script, IDictionary dict) { }

	internal static Table ConvertIListToTable(Script script, IList list) { }

	internal static object ConvertTableToArrayOfGenericType(Type arrayType, Type itemType, Table table) { }

	internal static object ConvertTableToDictionaryOfGenericType(Type dictionaryType, Type keyType, Type valueType, Table table) { }

	internal static object ConvertTableToListOfGenericType(Type listType, Type itemType, Table table) { }

	internal static object ConvertTableToType(Table table, Type t) { }

	internal static Dictionary<TK, TV> TableToDictionary(Table table, Func<DynValue, TK> keyconverter, Func<DynValue, TV> valconverter) { }

	internal static List<T> TableToList(Table table, Func<DynValue, T> converter) { }

}
