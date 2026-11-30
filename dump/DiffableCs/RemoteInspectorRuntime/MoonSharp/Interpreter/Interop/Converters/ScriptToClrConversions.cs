namespace MoonSharp.Interpreter.Interop.Converters;

internal static class ScriptToClrConversions
{
	internal const int WEIGHT_MAX_VALUE; //Field offset: 0x0
	internal const int WEIGHT_BYREF_BONUSMALUS; //Field offset: 0x0
	internal const int WEIGHT_EXTRA_PARAMS_MALUS; //Field offset: 0x0
	internal const int WEIGHT_NO_EXTRA_PARAMS_BONUS; //Field offset: 0x0
	internal const int WEIGHT_NO_MATCH; //Field offset: 0x0
	internal const int WEIGHT_NUMBER_DOWNCAST; //Field offset: 0x0
	internal const int WEIGHT_TABLE_CONVERSION; //Field offset: 0x0
	internal const int WEIGHT_USERDATA_TO_STRING; //Field offset: 0x0
	internal const int WEIGHT_NUMBER_TO_ENUM; //Field offset: 0x0
	internal const int WEIGHT_NUMBER_TO_STRING; //Field offset: 0x0
	internal const int WEIGHT_BOOL_TO_STRING; //Field offset: 0x0
	internal const int WEIGHT_NIL_WITH_DEFAULT; //Field offset: 0x0
	internal const int WEIGHT_VOID_WITHOUT_DEFAULT; //Field offset: 0x0
	internal const int WEIGHT_VOID_WITH_DEFAULT; //Field offset: 0x0
	internal const int WEIGHT_NIL_TO_REFTYPE; //Field offset: 0x0
	internal const int WEIGHT_NIL_TO_NULLABLE; //Field offset: 0x0
	internal const int WEIGHT_STRING_TO_CHAR; //Field offset: 0x0
	internal const int WEIGHT_STRING_TO_STRINGBUILDER; //Field offset: 0x0
	internal const int WEIGHT_EXACT_MATCH; //Field offset: 0x0
	internal const int WEIGHT_CUSTOM_CONVERTER_MATCH; //Field offset: 0x0
	internal const int WEIGHT_VARARGS_MALUS; //Field offset: 0x0
	internal const int WEIGHT_VARARGS_EMPTY; //Field offset: 0x0

	internal static object DynValueToObject(DynValue value) { }

	internal static object DynValueToObjectOfType(DynValue value, Type desiredType, object defaultValue, bool isOptional) { }

	internal static int DynValueToObjectOfTypeWeight(DynValue value, Type desiredType, bool isOptional) { }

	private static int GetNumericTypeWeight(Type desiredType) { }

}
