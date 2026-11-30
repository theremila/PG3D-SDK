namespace HuaweiMobileServices.Utils;

[Extension]
internal static class EnumerableUtils
{

	[Extension]
	public static IList<U> Map(IList<T> list, Func<T, U> action) { }

	[Extension]
	public static ISet<U> Map(ISet<T> set, Func<T, U> action) { }

}
