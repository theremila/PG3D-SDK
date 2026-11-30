namespace HuaweiMobileServices.Utils;

[Extension]
internal static class AndroidJavaClassExtensions
{

	[Extension]
	public static void CallOnMainThread(AndroidJavaProxy proxy, Action action) { }

	[Extension]
	public static string CallStaticAsString(AndroidJavaClass javaClass, string methodName, Object[] args) { }

	[Extension]
	public static T CallStaticAsWrapper(AndroidJavaClass javaClass, string methodName, Object[] args) { }

	[Extension]
	public static T[] GetAsArray(AndroidJavaClass javaClass, string fieldName) { }

	[Extension]
	public static T[] GetStaticAsArray(AndroidJavaClass javaClass, string fieldName) { }

	[Extension]
	public static T GetStaticAsWrapper(AndroidJavaClass javaClass, string fieldName) { }

}
