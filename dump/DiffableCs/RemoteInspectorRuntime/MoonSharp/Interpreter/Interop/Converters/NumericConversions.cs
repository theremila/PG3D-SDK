namespace MoonSharp.Interpreter.Interop.Converters;

internal static class NumericConversions
{
	internal static readonly HashSet<Type> NumericTypes; //Field offset: 0x0
	internal static readonly Type[] NumericTypesOrdered; //Field offset: 0x8

	private static NumericConversions() { }

	internal static object DoubleToType(Type type, double d) { }

	internal static double TypeToDouble(Type type, object d) { }

}
