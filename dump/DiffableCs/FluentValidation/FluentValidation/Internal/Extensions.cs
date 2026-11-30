namespace FluentValidation.Internal;

[Extension]
public static class Extensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Func<T, TProperty> func; //Field offset: 0x0

		public <>c__DisplayClass9_0`2() { }

		internal object <CoerceToNonGeneric>b__0(object x) { }

	}


	[Extension]
	public static Func<Object, Object> CoerceToNonGeneric(Func<T, TProperty> func) { }

	[Extension]
	internal static void ForEach(IEnumerable<T> source, Action<T> action) { }

	[Extension]
	public static MemberInfo GetMember(Expression<Func`2<T, TProperty>> expression) { }

	[Extension]
	internal static T GetOrAdd(IDictionary<String, Object> dict, string key, Func<T> value) { }

	[Extension]
	internal static void Guard(object obj, string message, string paramName) { }

	[Extension]
	internal static void Guard(string str, string message, string paramName) { }

	[Extension]
	public static bool IsAsync(IValidationContext ctx) { }

	private static Expression RemoveUnary(Expression toUnwrap) { }

	[Extension]
	public static string SplitPascalCase(string input) { }

}
